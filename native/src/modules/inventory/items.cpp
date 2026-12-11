#include "item_routes.h"
#include "target.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

using Stack = RE::BGSInventoryItem::Stack;

StackState StateOf(const Stack& stack)
{
    StackState state;
    state.count = stack.GetCount();
    state.equipped = stack.IsEquipped();
    const auto* extra = stack.extra.get();
    const auto* instance = extra != nullptr ? extra->GetByType<RE::BGSObjectInstanceExtra>() : nullptr;
    if (instance != nullptr && instance->values != nullptr) {
        for (const auto& mod : instance->GetIndexData()) {
            state.mods.push_back({mod.objectID, mod.index, mod.rank, mod.disabled != 0});
        }
    }
    return state;
}

const Stack* StackAt(const RE::BGSInventoryItem& item, std::uint32_t stackIndex)
{
    // BGSInventoryItem::GetStackByID does not check bounds.
    auto* stack = item.stackData.get();
    for (std::uint32_t index = 0; stack != nullptr && index < stackIndex; ++index) {
        stack = stack->nextStack.get();
    }
    return stack;
}

DataValue Details(RE::BGSInventoryItem item, std::uint32_t stackIndex)
{
    auto* stack = const_cast<Stack*>(StackAt(item, stackIndex));
    if (stack == nullptr) {
        return DataValue::object();
    }
    const auto* name = item.GetDisplayFullName(stackIndex);
    auto* extra = stack->extra.get();
    return {{"displayName", name != nullptr ? name : ""},
        {"questItem", item.IsQuestObject(stackIndex)},
        {"value", item.GetInventoryValue(stackIndex, false)},
        {"weight", RE::TESWeightForm::GetFormWeight(item.object, item.GetInstanceData(stackIndex))},
        {"healthPercent", extra != nullptr ? DataValue(extra->GetHealthPerc()) : DataValue(nullptr)}};
}

// Copies the inventory under its lock. Engine functions and the channel are only
// called after the lock is released, on the copies, which hold stack references.
InventoryStacks ReadStacks(Channel& channel, const DataValue& arguments)
{
    const auto owner = ResolveOwner(channel, arguments);
    std::vector<RE::BGSInventoryItem> items;
    if (auto* list = owner->inventoryList) {
        const RE::BSAutoReadLock lock(list->rwLock);
        items.assign(list->data.begin(), list->data.end());
    }
    InventoryStacks stacks;
    for (const auto& item : items) {
        if (item.object == nullptr) {
            continue;
        }
        std::uint32_t index = 0;
        for (auto* stack = item.stackData.get(); stack != nullptr; stack = stack->nextStack.get(), ++index) {
            stacks.push_back({item.object->GetFormID(), index, StateOf(*stack),
                [item, index] { return Details(item, index); }});
        }
    }
    return stacks;
}

// Matches exactly one stack: the one at the descriptor's index, re-checking its
// fingerprint inside the engine call. The engine visits stacks in order.
class MatchStack final : public RE::BGSInventoryItem::StackDataCompareFunctor {
public:
    explicit MatchStack(const ItemInstance& instance) : instance_(instance)
    {
    }

    bool CompareData(const Stack& stack) override
    {
        const bool match = next_ == instance_.stackIndex && Fingerprint(StateOf(stack)) == instance_.fingerprint;
        ++next_;
        matched_ = matched_ || match;
        return match;
    }

    bool Matched() const noexcept { return matched_; }

private:
    ItemInstance instance_;
    std::uint32_t next_ = 0;
    bool matched_ = false;
};

// The engine's StackDataWriteFunctor has an undeclared virtual at slot 0 and
// WriteDataImpl at slot 1. CommonLib declares only WriteDataImpl, so a direct
// subclass would place it at slot 0. This class reproduces the engine layout.
class SetDisplayName final {
public:
    explicit SetDisplayName(std::string name) : name_(std::move(name))
    {
    }

    virtual ~SetDisplayName() = default;

    virtual void WriteDataImpl(RE::TESBoundObject&, Stack& stack)
    {
        if (auto* extra = stack.extra.get()) {
            extra->SetOverrideName(name_.c_str());
            written_ = true;
        }
    }

    RE::BGSInventoryItem::StackDataWriteFunctor& Engine() noexcept
    {
        return *reinterpret_cast<RE::BGSInventoryItem::StackDataWriteFunctor*>(this);
    }

    bool Written() const noexcept { return written_; }

    // Engine fields: split the renamed stack from the rest of its items.
    bool shouldSplitStacks = true;
    bool transferEquippedToSplitStack = false;

private:
    std::string name_;
    bool written_ = false;
};

static_assert(offsetof(SetDisplayName, shouldSplitStacks) == offsetof(RE::BGSInventoryItem::StackDataWriteFunctor, shouldSplitStacks));
static_assert(offsetof(SetDisplayName, transferEquippedToSplitStack)
    == offsetof(RE::BGSInventoryItem::StackDataWriteFunctor, transferEquippedToSplitStack));

ItemInstanceBackend Engine(Channel& channel)
{
    ItemInstanceBackend backend;
    backend.stacks = [&channel](const DataValue& arguments) { return ReadStacks(channel, arguments); };
    backend.remove = [&channel](const DataValue& arguments, const ItemInstance& instance, std::int32_t count) {
        const auto target = ResolveTarget(channel, arguments);
        RE::TESObjectREFR::RemoveItemData data(target.item, count);
        data.stackData.push_back(instance.stackIndex);
        target.owner->RemoveItem(data);
    };
    backend.rename = [&channel](const DataValue& arguments, const ItemInstance& instance, const std::string& name) {
        const auto target = ResolveTarget(channel, arguments);
        MatchStack match(instance);
        SetDisplayName write(name);
        target.owner->FindAndWriteStackDataForInventoryItem(target.item, match, write.Engine());
        if (!match.Matched()) {
            throw std::runtime_error("The inventory item changed. Read the inventory again.");
        }
        if (!write.Written()) {
            throw std::runtime_error("The inventory item has no extra data to hold a display name.");
        }
    };
    return backend;
}

std::unique_ptr<ItemInstanceRoutes> routes;
const ComponentRegistration component({"inventory.items",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<ItemInstanceRoutes>(channel, Engine(channel));
    },
    [] {
        routes.reset();
    }});

}
}
