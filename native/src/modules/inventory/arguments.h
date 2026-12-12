#pragma once

#include "channel.h"
#include <cstdint>
#include <optional>

// Engine-free parsing of optional and boolean inventory route arguments.
namespace f4forge::inventory {

// Reads a boolean argument. A missing or null value returns the fallback; without a
// fallback the argument is required.
bool ReadBoolean(const DataValue& arguments, const char* name, std::optional<bool> fallback = std::nullopt);

// Reads an optional nonzero form ID; a missing or null value returns no ID.
std::optional<std::uint32_t> ReadOptionalFormId(const DataValue& arguments, const char* name);

}
