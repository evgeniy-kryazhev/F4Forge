#pragma once

#include "../../game_events/runtime.h"
#include <optional>

namespace f4forge::game_events {

// Values of BGSInventoryListEvent::Type, in engine order.
inline std::optional<std::string_view> InventoryChangeName(std::uint16_t type)
{
    static constexpr std::string_view names[] = {
        "add_stack", "changed_stack", "add_new_item", "remove_item", "clear", "update_weight"};
    if (type >= std::size(names)) {
        return std::nullopt;
    }
    return names[type];
}

struct InventoryChange {
    std::uint32_t owner;
    std::uint16_t type;
    std::uint32_t item;
    std::uint32_t count;
    std::uint32_t stackIndex;
};

inline void InventoryChanged(Runtime& runtime, const InventoryChange& change)
{
    const auto type = InventoryChangeName(change.type);
    if (!type) {
        return;
    }
    runtime.Publish("game.inventory.changed", {
        {"ownerFormId", change.owner},
        {"changeType", *type},
        {"itemFormId", change.item},
        {"count", change.count},
        {"stackIndex", change.stackIndex}});
}

}
