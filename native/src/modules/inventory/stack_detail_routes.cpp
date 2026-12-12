#include "stack_detail_routes.h"
#include "arguments.h"
#include <cmath>
#include <stdexcept>

namespace f4forge::inventory {
namespace {

DataValue TypedValueList(const TypedValues& values)
{
    auto list = DataValue::array();
    for (const auto& entry : values) {
        list.push_back({{"typeId", entry.typeId}, {"value", entry.value}});
    }
    return list;
}

}

float ReadScale(const DataValue& arguments)
{
    if (!arguments.is_object() || !arguments.contains("scale") || arguments.at("scale").is_null()) {
        return 1.0f;
    }
    const auto& value = arguments.at("scale");
    if (!value.is_number()) {
        throw std::invalid_argument("scale must be a number.");
    }
    const auto scale = value.get<double>();
    if (!std::isfinite(scale) || scale < 0.0 || scale > 1000.0) {
        throw std::invalid_argument("scale must be a finite number from 0 to 1000.");
    }
    return static_cast<float>(scale);
}

StackDetailRoutes::StackDetailRoutes(Channel& channel, StackDetailBackend backend)
    : backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.stacks || !backend_.status || !backend_.setEquipLocked || !backend_.adjustedWeight
        || !backend_.damageTypes || !backend_.resistances) {
        throw std::invalid_argument("A complete stack detail backend is required.");
    }
    routes_.Add("inventory.stack_status", [this](const DataValue& arguments) {
        const auto instance = ReadItemInstance(arguments);
        FindStack(backend_.stacks(arguments), instance);
        const auto status = backend_.status(arguments, instance);
        return DataValue{{"equipped", status.equipped}, {"equipStateLocked", status.equipStateLocked},
            {"temporary", status.temporary}, {"displayName", status.displayName}};
    });
    routes_.Add("inventory.set_stack_equip_locked", [this](const DataValue& arguments) {
        const auto instance = ReadItemInstance(arguments);
        const auto locked = ReadBoolean(arguments, "locked");
        FindStack(backend_.stacks(arguments), instance);
        backend_.setEquipLocked(arguments, instance, locked);
        return DataValue(true);
    });
    routes_.Add("inventory.adjusted_item_weight", [this](const DataValue& arguments) {
        const auto instance = ReadItemInstance(arguments);
        FindStack(backend_.stacks(arguments), instance);
        const auto weight = backend_.adjustedWeight(arguments, instance);
        return DataValue{{"baseWeight", weight.baseWeight}, {"weight", weight.weight}, {"wholeStack", weight.wholeStack}};
    });
    routes_.Add("inventory.item_damage_types", [this](const DataValue& arguments) {
        const auto instance = ReadItemInstance(arguments);
        FindStack(backend_.stacks(arguments), instance);
        return TypedValueList(backend_.damageTypes(arguments, instance));
    });
    routes_.Add("inventory.item_resistances", [this](const DataValue& arguments) {
        const auto instance = ReadItemInstance(arguments);
        const auto scale = ReadScale(arguments);
        FindStack(backend_.stacks(arguments), instance);
        return TypedValueList(backend_.resistances(arguments, instance, scale));
    });
}

}
