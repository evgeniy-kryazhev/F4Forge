#pragma once

#include "item_instance.h"
#include "../forms/routes.h"
#include <functional>

namespace f4forge::inventory {

// One copied stack of an owner's inventory. Details such as the display name are
// read lazily, so only stacks on the requested page call into the engine.
struct InventoryStack {
    std::uint32_t itemFormId = 0;
    std::uint32_t stackIndex = 0;
    StackState state;
    std::function<DataValue()> details;
};

using InventoryStacks = std::vector<InventoryStack>;

// Engine operations behind the item instance routes. Each receives the original
// arguments so it can resolve the owner ({formId, session}) on the game thread.
struct ItemInstanceBackend {
    std::function<InventoryStacks(const DataValue& arguments)> stacks;
    std::function<void(const DataValue& arguments, const ItemInstance& instance, std::int32_t count)> remove;
    std::function<void(const DataValue& arguments, const ItemInstance& instance, const std::string& name)> rename;
};

// Routes (an item descriptor is {formId, session, itemFormId, stackIndex, fingerprint}):
//   inventory.items         {formId, session, offset?, limit?} -> {items: [stack], nextOffset}
//   inventory.item          {descriptor} -> stack
//   inventory.remove_item   {descriptor, count} -> true
//   inventory.set_item_name {descriptor, name} -> true
class ItemInstanceRoutes final {
public:
    ItemInstanceRoutes(Channel& channel, ItemInstanceBackend backend);

private:
    ItemInstanceBackend backend_;
    forms::RouteSet routes_;
};

// The stack the descriptor names; throws if it moved, changed or no longer exists.
const InventoryStack& FindStack(const InventoryStacks& stacks, const ItemInstance& instance);

// The wire description of one stack.
DataValue StackValue(const InventoryStack& stack);

}
