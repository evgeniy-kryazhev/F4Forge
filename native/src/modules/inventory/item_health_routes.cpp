#include "item_health_routes.h"
#include <cmath>
#include <stdexcept>

namespace f4forge::inventory {

float ReadHealth(const DataValue& arguments)
{
    if (!arguments.is_object() || !arguments.contains("health")) {
        throw std::invalid_argument("health is required.");
    }
    const auto& value = arguments.at("health");
    if (!value.is_number()) {
        throw std::invalid_argument("health must be a number.");
    }
    const auto health = value.get<double>();
    if (!std::isfinite(health) || health < 0.0 || health > 1.0) {
        throw std::invalid_argument("health must be a fraction from 0 to 1.");
    }
    return static_cast<float>(health);
}

ItemHealthRoutes::ItemHealthRoutes(Channel& channel, ItemHealthBackend backend)
    : backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.stacks || !backend_.setHealth) {
        throw std::invalid_argument("A complete item health backend is required.");
    }
    routes_.Add("inventory.set_item_health", [this](const DataValue& arguments) {
        const auto instance = ReadItemInstance(arguments);
        const auto health = ReadHealth(arguments);
        FindStack(backend_.stacks(arguments), instance);
        backend_.setHealth(arguments, instance, health);
        return DataValue(true);
    });
}

}
