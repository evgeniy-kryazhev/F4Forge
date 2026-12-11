#pragma once

#include <cstdint>
#include <string>
#include <string_view>
#include <vector>

// Standard base64 with padding (RFC 4648 section 4), the encoding .NET uses for byte[].
namespace f4forge::saves {

std::string EncodeBase64(const std::vector<std::uint8_t>& bytes);

// Throws std::invalid_argument for characters outside the alphabet or bad padding.
std::vector<std::uint8_t> DecodeBase64(std::string_view text);

}
