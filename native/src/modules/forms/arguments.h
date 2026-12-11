#pragma once

#include "channel.h"
#include <cstddef>
#include <cstdint>

// Engine-free parsing of wire arguments shared by every forms route.
namespace f4forge::forms {

// Paged responses stay far below Channel::MaxMessageBytes: a form description is
// a few hundred bytes, so the largest page is well under the 1 MiB message limit.
inline constexpr std::size_t DefaultPageSize = 100;
inline constexpr std::size_t MaxPageSize = 256;

struct Page {
    std::size_t offset = 0;
    std::size_t limit = DefaultPageSize;
};

// Reads an unsigned integer no larger than maximum; name is used in error messages.
std::uint64_t ReadUnsigned(const DataValue& value, const char* name, std::uint64_t maximum);

// Reads a required nonzero runtime form ID.
std::uint32_t RequiredFormId(const DataValue& arguments, const char* name);

// Reads a required nonzero session generation copied from a resolved form.
std::uint64_t RequiredSession(const DataValue& arguments, const char* name);

// Reads optional "offset" and "limit" arguments; limit must be 1..MaxPageSize.
Page ReadPage(const DataValue& arguments);

}
