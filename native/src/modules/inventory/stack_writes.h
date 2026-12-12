#pragma once

#include "stacks.h"

// Engine helpers that find live inventory items and write stack data through the
// engine's StackDataCompareFunctor and StackDataWriteFunctor interfaces.
namespace f4forge::inventory {

// The live inventory entry for an object, found under the list lock. The lock is
// released before the caller uses the entry: engine calls may raise inventory events,
// and their handlers read the list again. The entry stays valid during the call because
// the engine changes inventory lists on the game thread, which is running this route.
inline RE::BGSInventoryItem* LiveItem(RE::TESObjectREFR& owner, const RE::TESBoundObject* object)
{
    auto* list = owner.inventoryList;
    if (list == nullptr) {
        return nullptr;
    }
    const RE::BSAutoReadLock lock(list->rwLock);
    for (auto& item : list->data) {
        if (item.object == object) {
            return &item;
        }
    }
    return nullptr;
}

// Matches the descriptor's stack by position with the engine's stack ID rule, then
// re-checks its fingerprint inside the engine call.
class StackAtPosition final : public RE::BGSInventoryItem::CheckStackIDFunctor {
public:
    explicit StackAtPosition(const ItemInstance& instance)
        : CheckStackIDFunctor(instance.stackIndex), fingerprint_(instance.fingerprint)
    {
    }

    bool CompareData(const Stack& stack) override
    {
        if (!CheckStackIDFunctor::CompareData(stack)) {
            return false;
        }
        matched_ = Fingerprint(StateOf(stack)) == fingerprint_;
        return matched_;
    }

    // A stale descriptor must never fall back to another stack.
    bool UseDefaultStackIfNoMatch() const override { return false; }

    bool Matched() const noexcept { return matched_; }

private:
    std::uint64_t fingerprint_;
    bool matched_ = false;
};

// Matches the stack that owns a given extra data list. The match follows the stack
// even if the engine reorders stacks. CommonLib's CheckExtraDataFunctor::CompareData
// body is a placeholder that accepts every stack, so this override compares the list.
class StackWithExtraData final : public RE::BGSInventoryItem::CheckExtraDataFunctor {
public:
    explicit StackWithExtraData(const Stack& stack) : CheckExtraDataFunctor(&stack)
    {
    }

    bool CompareData(const Stack& stack) override
    {
        const bool match = stack.extra.get() == extra;
        matched_ = matched_ || match;
        return match;
    }

    bool UseDefaultStackIfNoMatch() const override { return false; }

    bool Matched() const noexcept { return matched_; }

private:
    bool matched_ = false;
};

// Base for writers passed to the engine. The engine calls WriteDataImpl from the first
// virtual table slot, as CommonLib declares it, so writers derive from the engine functor
// directly. A writer must not add a virtual destructor: it would take that slot.
class StackWriter : public RE::BGSInventoryItem::StackDataWriteFunctor {
public:
    RE::BGSInventoryItem::StackDataWriteFunctor& Engine() noexcept { return *this; }

protected:
    StackWriter() = default;
    StackWriter(const StackWriter&) = default;
    StackWriter& operator=(const StackWriter&) = default;
    ~StackWriter() = default;
};

}
