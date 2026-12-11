#pragma once

#include "../../game_events/runtime.h"

namespace f4forge::game_events {

struct EquipChange {
    std::uint32_t actor;
    std::uint32_t item;
    std::uint32_t stackIndex;
    bool equipped;
};

inline void ActorEquipChanged(Runtime& runtime, const EquipChange& change)
{
    if (change.actor != 0) {
        runtime.Publish("game.actor.equip.changed", {
            {"actorFormId", change.actor},
            {"itemFormId", change.item},
            {"stackIndex", change.stackIndex},
            {"equipped", change.equipped}});
    }
}

}
