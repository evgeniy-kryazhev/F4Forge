#pragma once

#include "../forms/routes.h"
#include <cstdint>
#include <functional>
#include <optional>

namespace f4forge::inventory {

// The inventory item that an engine inventory handle refers to.
struct HandleItem {
    std::uint32_t ownerFormId = 0;
    std::uint32_t itemFormId = 0;
    std::uint32_t count = 0;
    std::uint32_t stackCount = 0;
};

// Engine operations behind the inventory handle routes. Handles are the engine's
// IDs for inventory items shown in menus, such as the barter menu's item handles.
struct HandleBackend {
    // The handle of the item named by itemFormId in the owner's inventory, if the engine has one.
    std::function<std::optional<std::uint32_t>(const DataValue& arguments)> find;
    // The item a handle refers to; empty when the handle is unknown.
    std::function<std::optional<HandleItem>(std::uint32_t handle)> item;
    // Merges the stacks of the handle's item; false when the handle is unknown or nothing merged.
    std::function<bool(std::uint32_t handle)> merge;
};

// Routes:
//   inventory.find_handle         {formId, session, itemFormId} -> handle or null
//   inventory.handle_item         {handle} -> {ownerFormId, itemFormId, count, stackCount} or null
//   inventory.merge_handle_stacks {handle} -> bool
class HandleRoutes final {
public:
    HandleRoutes(Channel& channel, HandleBackend backend);

private:
    HandleBackend backend_;
    forms::RouteSet routes_;
};

// Reads a required 32-bit "handle".
std::uint32_t ReadHandle(const DataValue& arguments);

}
