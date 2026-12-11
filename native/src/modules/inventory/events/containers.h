#pragma once

#include "../../game_events/runtime.h"

namespace f4forge::game_events {

struct ContainerChange {
    std::uint32_t oldContainer;
    std::uint32_t newContainer;
    std::uint32_t item;
    std::int32_t count;
    std::uint32_t reference;
};

inline void ContainerChanged(Runtime& runtime, const ContainerChange& change)
{
    runtime.Publish("game.container.changed", {
        {"oldContainerFormId", change.oldContainer},
        {"newContainerFormId", change.newContainer},
        {"itemFormId", change.item},
        {"count", change.count},
        {"referenceFormId", change.reference}});
}

}
