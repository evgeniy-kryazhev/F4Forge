#pragma once

#include "item_routes.h"

namespace f4forge::inventory {

// Engine operations behind the item health route. Each receives the original
// arguments so it can resolve the owner and item on the game thread.
struct ItemHealthBackend {
    std::function<InventoryStacks(const DataValue& arguments)> stacks;
    // Writes the health to the descriptor's stack; throws if the stack changed.
    std::function<void(const DataValue& arguments, const ItemInstance& instance, float health)> setHealth;
};

// Route (a descriptor is {formId, session, itemFormId, stackIndex, fingerprint}):
//   inventory.set_item_health {descriptor, health} -> true
class ItemHealthRoutes final {
public:
    ItemHealthRoutes(Channel& channel, ItemHealthBackend backend);

private:
    ItemHealthBackend backend_;
    forms::RouteSet routes_;
};

// Reads a required "health" fraction from 0 to 1.
float ReadHealth(const DataValue& arguments);

}
