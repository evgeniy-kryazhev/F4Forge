#pragma once

#include "item_routes.h"
#include <optional>

namespace f4forge::inventory {

// Where a base item sits in an owner's inventory list and how many copies it holds.
struct ListEntry {
    // Position in the list; empty when the list does not hold the item.
    std::optional<std::uint32_t> index;
    // Count kept by the inventory list.
    std::uint32_t listCount = 0;
    // Count reported by the owner reference.
    std::uint32_t objectCount = 0;
};

// Engine operations behind the inventory list routes. Each receives the original
// arguments so it can resolve the owner ({formId, session}) and item on the game thread.
// The mutating operations change the list directly and raise no container events.
struct ListBackend {
    std::function<ListEntry(const DataValue& arguments)> entry;
    // Every stack of the owner's inventory.
    std::function<InventoryStacks(const DataValue& arguments)> stacks;
    // The stacks of the item named by itemFormId, visited stack by stack under the list lock.
    std::function<InventoryStacks(const DataValue& arguments)> itemStacks;
    std::function<void(const DataValue& arguments, std::int32_t count)> add;
    // Removes items from the first stack of the item.
    std::function<void(const DataValue& arguments, std::int32_t count)> remove;
    std::function<void(const DataValue& arguments, const ItemInstance& instance, std::int32_t count)> removeFromStack;
    std::function<void(const DataValue& arguments)> clear;
    std::function<void(const DataValue& arguments, std::uint32_t sourceFormId)> fill;
    // Creates the list if the owner has none; false when it already had one.
    std::function<bool(const DataValue& arguments)> create;
    // Destroys the list; false when the owner had none.
    std::function<bool(const DataValue& arguments)> destroy;
    // Sets the health of every stack of the item; returns the number of stacks written.
    std::function<std::uint32_t(const DataValue& arguments, float health)> setAllHealth;
};

// Routes (a descriptor is {formId, session, itemFormId, stackIndex, fingerprint}):
//   inventory.list_entry           {formId, session, itemFormId} -> {index, listCount, objectCount}
//   inventory.item_stacks          {formId, session, itemFormId} -> [stack]
//   inventory.list_add_item        {formId, session, itemFormId, count} -> true
//   inventory.list_remove_item     {formId, session, itemFormId, count} -> true
//   inventory.list_remove_stack    {descriptor, count} -> true
//   inventory.list_clear           {formId, session} -> true
//   inventory.list_fill            {formId, session, sourceFormId} -> true
//   inventory.list_create          {formId, session} -> bool
//   inventory.list_destroy         {formId, session} -> bool
//   inventory.set_all_item_health  {formId, session, itemFormId, health} -> stacks written
// Removal never touches an equipped stack, so actors keep a consistent equipped state.
class ListRoutes final {
public:
    ListRoutes(Channel& channel, ListBackend backend);

private:
    ListBackend backend_;
    forms::RouteSet routes_;
};

}
