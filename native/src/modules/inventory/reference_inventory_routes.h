#pragma once

#include "../forms/routes.h"
#include <cstdint>
#include <functional>
#include <optional>

namespace f4forge::inventory {

// Containers on either side of a container change; at least one is present.
struct ContainerChange {
    std::optional<std::uint32_t> oldContainerFormId;
    std::optional<std::uint32_t> newContainerFormId;
    std::uint32_t itemFormId = 0;
    std::int32_t count = 0;
};

// Engine operations behind the reference inventory routes. Each receives the original
// arguments so it can resolve the reference ({formId, session}) and item on the game thread.
struct ReferenceInventoryBackend {
    std::function<void(const DataValue& arguments, std::int32_t count, std::optional<std::uint32_t> sourceFormId)> addInventoryItem;
    std::function<bool(const DataValue& arguments, std::int32_t count, bool forceEquip)> addWornItem;
    std::function<void(const DataValue& arguments, bool locked)> setEquipLocked;
    std::function<void(const DataValue& arguments)> removeAllWorn;
    std::function<void(const DataValue& arguments, const ContainerChange& change)> sendContainerChanged;
    // Any reference, not only containers.
    std::function<float(const DataValue& arguments)> weightInContainer;
    std::function<bool(const DataValue& arguments)> hasContainer;
};

// Routes:
//   inventory.add_inventory_item     {formId, session, itemFormId, count, sourceFormId?} -> true
//   inventory.add_worn_item          {formId, session, itemFormId, count, forceEquip?} -> bool
//   inventory.set_equip_locked       {formId, session, itemFormId, locked} -> true
//   inventory.remove_all_worn        {formId, session} -> true
//   inventory.send_container_changed {session, itemFormId, count, oldContainerFormId?, newContainerFormId?} -> true
//   inventory.weight_in_container    {formId, session} -> number
//   inventory.has_container          {formId, session} -> bool
class ReferenceInventoryRoutes final {
public:
    ReferenceInventoryRoutes(Channel& channel, ReferenceInventoryBackend backend);

private:
    ReferenceInventoryBackend backend_;
    forms::RouteSet routes_;
};

// Reads {itemFormId, count, oldContainerFormId?, newContainerFormId?}; at least one container is required.
ContainerChange ReadContainerChange(const DataValue& arguments);

}
