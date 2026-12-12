#include "item_health_routes.h"
#include "stacks.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

ItemHealthBackend Engine(Channel& channel)
{
    ItemHealthBackend backend;
    backend.stacks = [&channel](const DataValue& arguments) { return ReadStacks(channel, arguments); };
    backend.setHealth = [&channel](const DataValue& arguments, const ItemInstance& instance, float health) {
        const auto target = ResolveTarget(channel, arguments);
        MatchStack match(instance);
        // The engine functor carries its own virtual table. It splits the matched
        // stack from items that keep their health.
        RE::BGSInventoryItem::SetHealthFunctor write(health);
        target.owner->FindAndWriteStackDataForInventoryItem(target.item, match, write);
        if (!match.Matched()) {
            throw std::runtime_error("The inventory item changed. Read the inventory again.");
        }
    };
    return backend;
}

std::unique_ptr<ItemHealthRoutes> routes;
const ComponentRegistration component({"inventory.item_health",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<ItemHealthRoutes>(channel, Engine(channel));
    },
    [] {
        routes.reset();
    }});

}
}
