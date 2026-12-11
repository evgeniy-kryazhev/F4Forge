#pragma once

#include "../../game_events/runtime.h"

namespace f4forge::game_events {

struct CraftedItem {
    std::uint32_t workbench;
    std::uint32_t recipe;
    std::uint32_t createdItem;
};

inline void ItemCrafted(Runtime& runtime, const CraftedItem& crafted)
{
    runtime.Publish("game.item.crafted", {
        {"workbenchFormId", crafted.workbench},
        {"recipeFormId", crafted.recipe},
        {"createdItemFormId", crafted.createdItem}});
}

}
