#pragma once

#include "item_mods.h"

namespace f4forge::inventory {

// Engine operations behind the item modification routes. Each receives the
// original arguments so it can resolve the owner and item on the game thread.
struct ItemModBackend {
    std::function<InventoryStacks(const DataValue& arguments)> stacks;
    // Attaches or removes one modification on the descriptor's stack; returns the engine's success flag.
    std::function<bool(const DataValue& arguments, const ItemInstance& instance, const ModRequest& mod, bool attach)> modify;
    std::function<AttachFacts(const DataValue& arguments, const InventoryStack& stack, std::uint32_t modFormId)> attachFacts;
    // Re-equips a changed stack so an actor shows the new modifications.
    std::function<void(const DataValue& arguments, const InventoryStack& stack)> refreshEquipped;
};

// Routes (a descriptor is {formId, session, itemFormId, stackIndex, fingerprint}):
//   inventory.attach_item_mod     {descriptor, modFormId, modSession, attachIndex?} -> change
//   inventory.remove_item_mod     {descriptor, modFormId, modSession, attachIndex?} -> change
//   inventory.can_attach_item_mod {descriptor, modFormId, modSession} -> {canAttach, reason}
// A change is {success, stackIndex, fingerprint} of the resulting stack, read again
// after the write because stacks can split or merge; the stack fields may be null.
class ItemModRoutes final {
public:
    ItemModRoutes(Channel& channel, ItemModBackend backend);

private:
    DataValue Change(const DataValue& arguments, bool attach);

    ItemModBackend backend_;
    forms::RouteSet routes_;
};

}
