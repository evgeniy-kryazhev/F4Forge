#pragma once

#include "../../game_events/runtime.h"
#include <algorithm>
#include <iterator>
#include <optional>
#include <vector>

namespace f4forge::game_events {

// The modified stack as read through the examine menu.
struct ExaminedItem {
    std::uint32_t owner = 0;
    std::uint32_t item = 0;
    std::vector<std::uint32_t> mods;
};

// Mods in `from` that are missing from `to`, counting repeated mods separately.
inline std::vector<std::uint32_t> MissingMods(std::vector<std::uint32_t> from, std::vector<std::uint32_t> to)
{
    std::ranges::sort(from);
    std::ranges::sort(to);
    std::vector<std::uint32_t> missing;
    std::ranges::set_difference(from, to, std::back_inserter(missing));
    return missing;
}

// Shared by the real vtable hook and tests. The original runs exactly once, outside
// any lease, and a failed read cannot prevent it. When the stack cannot be read
// after the change, the added and removed lists are empty.
template<class Read, class Original>
void ForwardModdedItem(Runtime& runtime, Read&& read, Original&& original)
{
    std::optional<ExaminedItem> before;
    runtime.Invoke([&] { before = read(); });
    original();
    runtime.Invoke([&] {
        if (!before || before->owner == 0 || before->item == 0) {
            return;
        }
        std::vector<std::uint32_t> added;
        std::vector<std::uint32_t> removed;
        const std::optional<ExaminedItem> after = read();
        if (after && after->owner == before->owner && after->item == before->item) {
            added = MissingMods(after->mods, before->mods);
            removed = MissingMods(before->mods, after->mods);
        }
        runtime.Publish("game.item.modded", {
            {"ownerFormId", before->owner},
            {"itemFormId", before->item},
            {"addedModFormIds", added},
            {"removedModFormIds", removed}});
    });
}

}
