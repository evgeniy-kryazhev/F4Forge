#include "equip.h"
#include "equipment_routes.h"
#include "components.h"

namespace f4forge::actors {
namespace {

EquipmentBackend Engine(Channel& channel)
{
    EquipmentBackend backend;
    backend.requireActor = [&channel](const DataValue& arguments) {
        RequireActor(*inventory::ResolveOwner(channel, arguments));
    };
    backend.stacks = [&channel](const DataValue& arguments) { return inventory::ReadStacks(channel, arguments); };
    backend.equip = [&channel](const DataValue& arguments, const ItemInstance& instance, std::uint32_t count, bool playSounds) {
        const auto target = inventory::ResolveTarget(channel, arguments);
        return EquipStack(RequireActor(*target.owner), *target.item, instance.stackIndex, count, playSounds);
    };
    backend.unequip = [&channel](const DataValue& arguments, const ItemInstance& instance, bool playSounds) {
        const auto target = inventory::ResolveTarget(channel, arguments);
        const auto count = inventory::FindStack(inventory::ReadStacks(channel, arguments), instance).state.count;
        return UnequipStack(RequireActor(*target.owner), *target.item, instance.stackIndex, count, playSounds);
    };
    backend.drop = [&channel](const DataValue& arguments, const ItemInstance& instance, std::int32_t count) {
        const auto target = inventory::ResolveTarget(channel, arguments);
        auto& actor = RequireActor(*target.owner);
        const auto object = StackObject(actor, *target.item, instance.stackIndex);
        RE::BSTSmallArray<std::uint32_t, 4> stackData;
        stackData.push_back(instance.stackIndex);
        // No point or rotation: the engine places the item at the actor.
        const auto dropped = actor.DropObject(object, &stackData, count, nullptr, nullptr).get();
        return dropped ? dropped->GetFormID() : 0u;
    };
    backend.reset3D = [&channel](const DataValue& arguments, bool reloadAll) {
        auto& actor = RequireActor(*inventory::ResolveOwner(channel, arguments));
        // Queue the reset in the engine's own 3D update instead of rebuilding inside this call.
        constexpr std::uint32_t additionalFlags = 0;
        constexpr bool queueReset = true;
        constexpr std::uint32_t excludeFlags = 0;
        actor.Reset3D(reloadAll, additionalFlags, queueReset, excludeFlags);
    };
    return backend;
}

std::unique_ptr<EquipmentRoutes> routes;
const ComponentRegistration component({"actors.equipment",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<EquipmentRoutes>(channel, Engine(channel));
    },
    [] {
        routes.reset();
    }});

}
}
