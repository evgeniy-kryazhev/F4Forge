#pragma once

#include "../inventory/item_routes.h"

namespace f4forge::actors {

using inventory::InventoryStacks;
using inventory::ItemInstance;

// Engine operations behind the equipment routes. Each receives the original
// arguments so it can resolve the actor ({formId, session}) on the game thread.
struct EquipmentBackend {
    // Throws when the owner is not a live actor.
    std::function<void(const DataValue& arguments)> requireActor;
    std::function<InventoryStacks(const DataValue& arguments)> stacks;
    std::function<bool(const DataValue& arguments, const ItemInstance& instance, std::uint32_t count, bool playSounds)> equip;
    std::function<bool(const DataValue& arguments, const ItemInstance& instance, bool playSounds)> unequip;
    // Returns the dropped reference's form ID, or 0 when the engine created none.
    std::function<std::uint32_t(const DataValue& arguments, const ItemInstance& instance, std::int32_t count)> drop;
    std::function<void(const DataValue& arguments, bool reloadAll)> reset3D;
};

// Routes (a descriptor is {formId, session, itemFormId, stackIndex, fingerprint}):
//   actors.equip_item   {descriptor, count?, playSounds?} -> bool
//   actors.unequip_item {descriptor, playSounds?} -> bool
//   actors.drop_item    {descriptor, count} -> dropped reference form ID or null
//   actors.reset_3d     {formId, session, reloadAll?} -> true
class EquipmentRoutes final {
public:
    EquipmentRoutes(Channel& channel, EquipmentBackend backend);

private:
    // Requires an actor and returns the descriptor's current stack state.
    inventory::StackState Target(const DataValue& arguments, const ItemInstance& instance);

    EquipmentBackend backend_;
    forms::RouteSet routes_;
};

// Reads an optional boolean argument.
bool ReadFlag(const DataValue& arguments, const char* name, bool fallback);

// Reads an optional positive count; defaults to one.
std::uint32_t ReadOptionalCount(const DataValue& arguments);

}
