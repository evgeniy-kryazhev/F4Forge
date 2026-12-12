#pragma once

#include "../forms/routes.h"
#include <cstdint>
#include <functional>

namespace f4forge::inventory {

// Totals over every stack of one base item in an inventory.
struct ItemTotals {
    std::uint32_t count = 0;
    std::uint32_t stackCount = 0;
    float totalWeight = 0.0f;
    std::uint32_t questItemCount = 0;
};

// Engine operations behind the inventory owner routes. Each receives the original
// arguments so it can resolve the owner ({formId, session}) on the game thread.
struct OwnerBackend {
    // Totals of the item named by itemFormId; all zero when the inventory has none.
    std::function<ItemTotals(const DataValue& arguments)> totals;
    std::function<std::int64_t(const DataValue& arguments)> gold;
    // Merges the stacks of the item named by itemFormId; false when the inventory has none.
    std::function<bool(const DataValue& arguments)> mergeStacks;
    std::function<void(const DataValue& arguments, bool leveledOnly)> reset;
};

// Routes:
//   inventory.item_totals  {formId, session, itemFormId} -> {count, stackCount, totalWeight, questItemCount}
//   inventory.gold_amount  {formId, session} -> integer
//   inventory.merge_stacks {formId, session, itemFormId} -> bool
//   inventory.reset        {formId, session, leveledOnly?} -> true
class OwnerRoutes final {
public:
    OwnerRoutes(Channel& channel, OwnerBackend backend);

private:
    OwnerBackend backend_;
    forms::RouteSet routes_;
};

// Reads the optional "leveledOnly" flag; defaults to false.
bool ReadLeveledOnly(const DataValue& arguments);

}
