#include "equipment_routes.h"
#include <stdexcept>

namespace f4forge::actors {

bool ReadFlag(const DataValue& arguments, const char* name, bool fallback)
{
    if (!arguments.is_object() || !arguments.contains(name) || arguments.at(name).is_null()) {
        return fallback;
    }
    const auto& value = arguments.at(name);
    if (!value.is_boolean()) {
        throw std::invalid_argument(std::string(name) + " must be a boolean.");
    }
    return value.get<bool>();
}

std::uint32_t ReadOptionalCount(const DataValue& arguments)
{
    if (!arguments.is_object() || !arguments.contains("count") || arguments.at("count").is_null()) {
        return 1;
    }
    return static_cast<std::uint32_t>(inventory::ReadCount(arguments));
}

EquipmentRoutes::EquipmentRoutes(Channel& channel, EquipmentBackend backend)
    : backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.requireActor || !backend_.stacks || !backend_.equip || !backend_.unequip || !backend_.drop
        || !backend_.reset3D) {
        throw std::invalid_argument("A complete equipment backend is required.");
    }
    routes_.Add("actors.equip_item", [this](const DataValue& arguments) {
        const auto instance = inventory::ReadItemInstance(arguments);
        const auto count = ReadOptionalCount(arguments);
        const auto playSounds = ReadFlag(arguments, "playSounds", false);
        const auto state = Target(arguments, instance);
        if (state.equipped) {
            throw std::invalid_argument("The item is already equipped.");
        }
        if (count > state.count) {
            throw std::invalid_argument("count exceeds the number of items in the stack.");
        }
        return DataValue(backend_.equip(arguments, instance, count, playSounds));
    });
    routes_.Add("actors.unequip_item", [this](const DataValue& arguments) {
        const auto instance = inventory::ReadItemInstance(arguments);
        const auto playSounds = ReadFlag(arguments, "playSounds", false);
        if (!Target(arguments, instance).equipped) {
            throw std::invalid_argument("The item is not equipped.");
        }
        return DataValue(backend_.unequip(arguments, instance, playSounds));
    });
    routes_.Add("actors.drop_item", [this](const DataValue& arguments) {
        const auto instance = inventory::ReadItemInstance(arguments);
        const auto count = inventory::ReadCount(arguments);
        if (static_cast<std::uint32_t>(count) > Target(arguments, instance).count) {
            throw std::invalid_argument("count exceeds the number of items in the stack.");
        }
        const auto dropped = backend_.drop(arguments, instance, count);
        return dropped != 0 ? DataValue(dropped) : DataValue(nullptr);
    });
    routes_.Add("actors.reset_3d", [this](const DataValue& arguments) {
        const auto reloadAll = ReadFlag(arguments, "reloadAll", false);
        backend_.requireActor(arguments);
        backend_.reset3D(arguments, reloadAll);
        return DataValue(true);
    });
}

inventory::StackState EquipmentRoutes::Target(const DataValue& arguments, const ItemInstance& instance)
{
    backend_.requireActor(arguments);
    return inventory::FindStack(backend_.stacks(arguments), instance).state;
}

}
