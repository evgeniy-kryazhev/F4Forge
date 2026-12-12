#include "handle_routes.h"
#include "stacks.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

RE::BGSInventoryInterface& Interface()
{
    auto* inventory = RE::BGSInventoryInterface::GetSingleton();
    if (inventory == nullptr) {
        throw std::runtime_error("The inventory interface is unavailable.");
    }
    return *inventory;
}

// The engine's record for a handle, or null when the handle is unknown.
const RE::BGSInventoryInterface::Agent* FindAgent(const RE::BGSInventoryInterface& inventory, std::uint32_t handle)
{
    for (const auto& agent : inventory.agentArray) {
        if (agent.handleID == handle) {
            return &agent;
        }
    }
    return nullptr;
}

HandleBackend Engine(Channel& channel)
{
    HandleBackend backend;
    backend.find = [&channel](const DataValue& arguments) -> std::optional<std::uint32_t> {
        const auto target = ResolveTarget(channel, arguments);
        auto* list = target.owner->inventoryList;
        if (list == nullptr) {
            return std::nullopt;
        }
        // An agent names its item by owner and position in the owner's inventory list.
        const auto index = list->FindItemIndex(target.item);
        const auto owner = target.owner->GetHandle();
        for (const auto& agent : Interface().agentArray) {
            if (agent.itemOwner == owner && agent.listIndex == index) {
                return agent.handleID;
            }
        }
        return std::nullopt;
    };
    backend.item = [](std::uint32_t handle) -> std::optional<HandleItem> {
        extensions::RequireGameThread();
        auto& inventory = Interface();
        const auto* agent = FindAgent(inventory, handle);
        const auto* found = agent != nullptr ? inventory.RequestInventoryItem(handle) : nullptr;
        if (found == nullptr || found->object == nullptr) {
            return std::nullopt;
        }
        // The copy holds references to the stacks, so it stays readable after the call.
        auto item = *found;
        const auto owner = agent->itemOwner.get();
        return HandleItem{owner != nullptr ? owner->GetFormID() : 0U, item.object->GetFormID(), item.GetCount(),
            static_cast<std::uint32_t>(item.GetStackCount())};
    };
    backend.merge = [](std::uint32_t handle) {
        extensions::RequireGameThread();
        auto& inventory = Interface();
        return FindAgent(inventory, handle) != nullptr && inventory.ForceMergeStacks(handle);
    };
    return backend;
}

std::unique_ptr<HandleRoutes> routes;
const ComponentRegistration component({"inventory.handles",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<HandleRoutes>(channel, Engine(channel));
    },
    [] {
        routes.reset();
    }});

}
}
