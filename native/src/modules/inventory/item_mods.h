#pragma once

#include "item_routes.h"
#include <optional>
#include <string>
#include <vector>

// Engine-free parsing and checks for object modifications (OMODs) on inventory items.
namespace f4forge::inventory {

inline constexpr std::size_t MaxModsPerItem = 64;
inline constexpr std::uint16_t NoAttachPoint = 0xffff;

// One requested modification. Without an attach index the engine chooses the slot.
struct ModRequest {
    std::uint32_t modFormId = 0;
    std::optional<std::uint8_t> attachIndex;
    std::uint8_t rank = 1;
};

// Reads {modFormId, modSession, attachIndex?, rank?}. The modification must come from
// the same game session as the owner ("session").
ModRequest ReadModRequest(const DataValue& arguments);

// Reads the optional "mods" array of inventory.add_item; absent means no mods.
std::vector<ModRequest> ReadModList(const DataValue& arguments);

// What the engine reports about an item and a modification, for CheckAttach.
struct AttachFacts {
    std::string modTargetType;               // Record type the OMOD targets, such as WEAP.
    std::string itemType;                    // Record type of the base item.
    std::uint16_t attachPoint = NoAttachPoint;  // OMOD attach point (typed keyword index).
    std::vector<std::uint16_t> attachParents;   // Slots the item instance provides.
};

struct AttachCheck {
    bool canAttach = false;
    std::string reason;
};

// Compares record types and attach slots only. Instantiation filters, exclusive
// children and other engine rules are not checked, so the engine may still refuse.
AttachCheck CheckAttach(const AttachFacts& facts);

// After a write, stacks can split or merge. Finds the stack of the item that
// satisfies matches, preferring the original stack index.
const InventoryStack* LocateChangedStack(const InventoryStacks& stacks, std::uint32_t itemFormId,
    std::uint32_t preferredIndex, const std::function<bool(const StackState&)>& matches);

// An attached modification can replace another one in the same slot, so after
// attaching only the presence of the new modification is known.
bool HasMod(const StackState& state, std::uint32_t modFormId);

// After removing, the stack holds the old modifications minus one copy of the removed one.
bool HasModsAfterRemove(const StackState& after, const StackState& before, std::uint32_t modFormId);

// {success, stackIndex, fingerprint}; the stack fields are null when it was not found.
DataValue ChangeResult(bool success, const InventoryStack* stack);

}
