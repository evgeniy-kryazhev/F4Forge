#pragma once

#include "channel.h"
#include <cstddef>
#include <cstdint>
#include <string>
#include <vector>

// Engine-free identity of one inventory stack. A stack has no persistent ID, so a
// descriptor names the owner, base item and stack position, plus a fingerprint
// of the stack's state. Any change to the stack invalidates the descriptor.
namespace f4forge::inventory {

// One object modification attached to an item instance.
struct ModSlot {
    std::uint32_t modFormId = 0;
    std::uint8_t attachIndex = 0;
    std::uint8_t rank = 0;
    bool disabled = false;
};

// The parts of a stack that identify its contents.
struct StackState {
    std::uint32_t count = 0;
    bool equipped = false;
    std::vector<ModSlot> mods;
};

// Stack position and fingerprint; the owner and base item travel as formId/itemFormId.
struct ItemInstance {
    std::uint32_t itemFormId = 0;
    std::uint32_t stackIndex = 0;
    std::uint64_t fingerprint = 0;
};

inline constexpr std::size_t MaxDisplayNameBytes = 256;

// FNV-1a 64 over the ordered modifications, count and equipped state.
std::uint64_t Fingerprint(const StackState& state);

// Reads {itemFormId, stackIndex, fingerprint}.
ItemInstance ReadItemInstance(const DataValue& arguments);

// Reads a positive "count" that fits in a signed 32-bit engine count.
std::int32_t ReadCount(const DataValue& arguments);

// Reads a non-empty UTF-8 "name" without NUL characters, at most MaxDisplayNameBytes.
std::string ReadDisplayName(const DataValue& arguments);

// Converts a stack state to its wire fields.
DataValue StackStateValue(const StackState& state);

}
