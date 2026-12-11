#include "stacks.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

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
