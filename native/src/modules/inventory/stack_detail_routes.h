#pragma once

#include "item_routes.h"
#include <string>
#include <vector>

namespace f4forge::inventory {

// Engine state of one stack beyond its fingerprint.
struct StackStatus {
    bool equipped = false;
    bool equipStateLocked = false;
    bool temporary = false;
    std::string displayName;
};

// The weight of one item of a stack before and after the owner's adjustments, such as perks.
struct AdjustedWeight {
    float baseWeight = 0.0f;
    float weight = 0.0f;
    // Whether the adjustment applies to the stack as a whole rather than to each item.
    bool wholeStack = false;
};

// A value per damage or resistance type, keyed as the engine reports it.
struct TypedValue {
    std::uint32_t typeId = 0;
    float value = 0.0f;
};

using TypedValues = std::vector<TypedValue>;

// Engine operations behind the stack detail routes. Each receives the original
// arguments so it can resolve the owner and item on the game thread, and throws if
// the descriptor's stack changed.
struct StackDetailBackend {
    std::function<InventoryStacks(const DataValue& arguments)> stacks;
    std::function<StackStatus(const DataValue& arguments, const ItemInstance& instance)> status;
    std::function<void(const DataValue& arguments, const ItemInstance& instance, bool locked)> setEquipLocked;
    std::function<AdjustedWeight(const DataValue& arguments, const ItemInstance& instance)> adjustedWeight;
    std::function<TypedValues(const DataValue& arguments, const ItemInstance& instance)> damageTypes;
    std::function<TypedValues(const DataValue& arguments, const ItemInstance& instance, float scale)> resistances;
};

// Routes (a descriptor is {formId, session, itemFormId, stackIndex, fingerprint}):
//   inventory.stack_status           {descriptor} -> {equipped, equipStateLocked, temporary, displayName}
//   inventory.set_stack_equip_locked {descriptor, locked} -> true
//   inventory.adjusted_item_weight   {descriptor} -> {baseWeight, weight, wholeStack}
//   inventory.item_damage_types      {descriptor} -> [{typeId, value}, ...]
//   inventory.item_resistances       {descriptor, scale?} -> [{typeId, value}, ...]
class StackDetailRoutes final {
public:
    StackDetailRoutes(Channel& channel, StackDetailBackend backend);

private:
    StackDetailBackend backend_;
    forms::RouteSet routes_;
};

// Reads an optional non-negative finite "scale"; defaults to 1.
float ReadScale(const DataValue& arguments);

}
