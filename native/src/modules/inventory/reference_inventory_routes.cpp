#include "reference_inventory_routes.h"
#include "arguments.h"
#include "item_instance.h"
#include <stdexcept>

namespace f4forge::inventory {

ContainerChange ReadContainerChange(const DataValue& arguments)
{
    ContainerChange change;
    change.itemFormId = forms::RequiredFormId(arguments, "itemFormId");
    change.count = ReadCount(arguments);
    change.oldContainerFormId = ReadOptionalFormId(arguments, "oldContainerFormId");
    change.newContainerFormId = ReadOptionalFormId(arguments, "newContainerFormId");
    if (!change.oldContainerFormId && !change.newContainerFormId) {
        throw std::invalid_argument("A container change needs an old container, a new container, or both.");
    }
    if (change.oldContainerFormId == change.newContainerFormId) {
        throw std::invalid_argument("The old and new containers must differ.");
    }
    return change;
}

ReferenceInventoryRoutes::ReferenceInventoryRoutes(Channel& channel, ReferenceInventoryBackend backend)
    : backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.addInventoryItem || !backend_.addWornItem || !backend_.setEquipLocked || !backend_.removeAllWorn
        || !backend_.sendContainerChanged || !backend_.weightInContainer || !backend_.hasContainer) {
        throw std::invalid_argument("A complete reference inventory backend is required.");
    }
    routes_.Add("inventory.add_inventory_item", [this](const DataValue& arguments) {
        forms::RequiredFormId(arguments, "itemFormId");
        const auto count = ReadCount(arguments);
        backend_.addInventoryItem(arguments, count, ReadOptionalFormId(arguments, "sourceFormId"));
        return DataValue(true);
    });
    routes_.Add("inventory.add_worn_item", [this](const DataValue& arguments) {
        forms::RequiredFormId(arguments, "itemFormId");
        const auto count = ReadCount(arguments);
        return DataValue(backend_.addWornItem(arguments, count, ReadBoolean(arguments, "forceEquip", false)));
    });
    routes_.Add("inventory.set_equip_locked", [this](const DataValue& arguments) {
        forms::RequiredFormId(arguments, "itemFormId");
        backend_.setEquipLocked(arguments, ReadBoolean(arguments, "locked"));
        return DataValue(true);
    });
    routes_.Add("inventory.remove_all_worn", [this](const DataValue& arguments) {
        backend_.removeAllWorn(arguments);
        return DataValue(true);
    });
    routes_.Add("inventory.send_container_changed", [this](const DataValue& arguments) {
        const auto change = ReadContainerChange(arguments);
        forms::RequiredSession(arguments, "session");
        backend_.sendContainerChanged(arguments, change);
        return DataValue(true);
    });
    routes_.Add("inventory.weight_in_container", [this](const DataValue& arguments) {
        return DataValue(backend_.weightInContainer(arguments));
    });
    routes_.Add("inventory.has_container", [this](const DataValue& arguments) {
        return DataValue(backend_.hasContainer(arguments));
    });
}

}
