#include "owner_routes.h"
#include <stdexcept>

namespace f4forge::inventory {

bool ReadLeveledOnly(const DataValue& arguments)
{
    if (!arguments.is_object() || !arguments.contains("leveledOnly") || arguments.at("leveledOnly").is_null()) {
        return false;
    }
    const auto& value = arguments.at("leveledOnly");
    if (!value.is_boolean()) {
        throw std::invalid_argument("leveledOnly must be a boolean.");
    }
    return value.get<bool>();
}

OwnerRoutes::OwnerRoutes(Channel& channel, OwnerBackend backend)
    : backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.totals || !backend_.gold || !backend_.mergeStacks || !backend_.reset) {
        throw std::invalid_argument("A complete inventory owner backend is required.");
    }
    routes_.Add("inventory.item_totals", [this](const DataValue& arguments) {
        const auto totals = backend_.totals(arguments);
        return DataValue{{"count", totals.count}, {"stackCount", totals.stackCount},
            {"totalWeight", totals.totalWeight}, {"questItemCount", totals.questItemCount}};
    });
    routes_.Add("inventory.gold_amount", [this](const DataValue& arguments) {
        return DataValue(backend_.gold(arguments));
    });
    routes_.Add("inventory.merge_stacks", [this](const DataValue& arguments) {
        return DataValue(backend_.mergeStacks(arguments));
    });
    routes_.Add("inventory.reset", [this](const DataValue& arguments) {
        const auto leveledOnly = ReadLeveledOnly(arguments);
        backend_.reset(arguments, leveledOnly);
        return DataValue(true);
    });
}

}
