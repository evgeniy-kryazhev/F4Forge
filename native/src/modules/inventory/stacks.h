#pragma once

#include "item_routes.h"
#include "target.h"

// Engine reads of inventory stacks shared by the inventory routes.
namespace f4forge::inventory {

using Stack = RE::BGSInventoryItem::Stack;

inline StackState StateOf(const Stack& stack)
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

// BGSInventoryItem::GetStackByID does not check bounds; this returns null past the end.
inline Stack* StackAt(const RE::BGSInventoryItem& item, std::uint32_t stackIndex)
{
    auto* stack = item.stackData.get();
    for (std::uint32_t index = 0; stack != nullptr && index < stackIndex; ++index) {
        stack = stack->nextStack.get();
    }
    return stack;
}

inline DataValue StackDetails(RE::BGSInventoryItem item, std::uint32_t stackIndex)
{
    auto* stack = StackAt(item, stackIndex);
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

// Copies the inventory items under the list lock. Engine functions and the channel
// are only called after the lock is released, on the copies, which hold stack references.
inline std::vector<RE::BGSInventoryItem> CopyItems(RE::TESObjectREFR& owner)
{
    std::vector<RE::BGSInventoryItem> items;
    if (auto* list = owner.inventoryList) {
        const RE::BSAutoReadLock lock(list->rwLock);
        items.assign(list->data.begin(), list->data.end());
    }
    return items;
}

inline InventoryStacks ReadStacks(Channel& channel, const DataValue& arguments)
{
    const auto owner = ResolveOwner(channel, arguments);
    InventoryStacks stacks;
    for (const auto& item : CopyItems(*owner)) {
        if (item.object == nullptr) {
            continue;
        }
        std::uint32_t index = 0;
        for (auto* stack = item.stackData.get(); stack != nullptr; stack = stack->nextStack.get(), ++index) {
            stacks.push_back({item.object->GetFormID(), index, StateOf(*stack),
                [item, index] { return StackDetails(item, index); }});
        }
    }
    return stacks;
}

// The copied inventory item holding the given base object, if any.
inline std::optional<RE::BGSInventoryItem> FindItem(RE::TESObjectREFR& owner, const RE::TESBoundObject* object)
{
    for (const auto& item : CopyItems(owner)) {
        if (item.object == object) {
            return item;
        }
    }
    return std::nullopt;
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

}
