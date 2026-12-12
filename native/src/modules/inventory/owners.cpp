#include "owner_routes.h"
#include "stack_writes.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

OwnerBackend Engine(Channel& channel)
{
    OwnerBackend backend;
    backend.totals = [&channel](const DataValue& arguments) {
        const auto target = ResolveTarget(channel, arguments);
        ItemTotals totals;
        auto item = FindItem(*target.owner, target.item);
        if (!item) {
            return totals;
        }
        totals.count = item->GetCount();
        totals.stackCount = static_cast<std::uint32_t>(item->GetStackCount());
        totals.totalWeight = item->GetTotalWeight();
        totals.questItemCount = target.owner->inventoryList->GetQuestItemCount(target.item);
        return totals;
    };
    backend.gold = [&channel](const DataValue& arguments) {
        return ResolveOwner(channel, arguments)->GetGoldAmount();
    };
    backend.mergeStacks = [&channel](const DataValue& arguments) {
        const auto target = ResolveTarget(channel, arguments);
        auto* item = LiveItem(*target.owner, target.item);
        if (item == nullptr) {
            return false;
        }
        item->MergeStacks();
        return true;
    };
    backend.reset = [&channel](const DataValue& arguments, bool leveledOnly) {
        ResolveOwner(channel, arguments)->ResetInventory(leveledOnly);
    };
    return backend;
}

std::unique_ptr<OwnerRoutes> routes;
const ComponentRegistration component({"inventory.owners",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<OwnerRoutes>(channel, Engine(channel));
    },
    [] {
        routes.reset();
    }});

}
}
