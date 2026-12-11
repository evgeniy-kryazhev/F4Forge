#pragma once

#include "../../game_events/runtime.h"

namespace f4forge::game_events {

inline void ObjectLoaded(Runtime& runtime, std::uint32_t form, bool loaded)
{
    if (form != 0) {
        runtime.Publish("game.object.loaded", {{"formId", form}, {"loaded", loaded}});
    }
}

}
