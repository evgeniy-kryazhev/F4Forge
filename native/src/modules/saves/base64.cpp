#include "base64.h"
#include <stdexcept>

namespace f4forge::saves {
namespace {

constexpr std::string_view Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";

std::uint32_t Sextet(char character)
{
    const auto position = Alphabet.find(character);
    if (position == std::string_view::npos) {
        throw std::invalid_argument("data must be base64 text.");
    }
    return static_cast<std::uint32_t>(position);
}

}

std::string EncodeBase64(const std::vector<std::uint8_t>& bytes)
{
    std::string text;
    text.reserve((bytes.size() + 2) / 3 * 4);
    for (std::size_t index = 0; index < bytes.size(); index += 3) {
        const auto remaining = bytes.size() - index;
        std::uint32_t group = static_cast<std::uint32_t>(bytes[index]) << 16;
        if (remaining > 1) {
            group |= static_cast<std::uint32_t>(bytes[index + 1]) << 8;
        }
        if (remaining > 2) {
            group |= bytes[index + 2];
        }
        text.push_back(Alphabet[(group >> 18) & 0x3F]);
        text.push_back(Alphabet[(group >> 12) & 0x3F]);
        text.push_back(remaining > 1 ? Alphabet[(group >> 6) & 0x3F] : '=');
        text.push_back(remaining > 2 ? Alphabet[group & 0x3F] : '=');
    }
    return text;
}

std::vector<std::uint8_t> DecodeBase64(std::string_view text)
{
    if (text.size() % 4 != 0) {
        throw std::invalid_argument("data must be base64 text.");
    }
    std::vector<std::uint8_t> bytes;
    bytes.reserve(text.size() / 4 * 3);
    for (std::size_t index = 0; index < text.size(); index += 4) {
        const bool last = index + 4 == text.size();
        const auto padding = last ? (text[index + 3] == '=') + (text[index + 2] == '=') : 0;
        if (padding == 1 && text[index + 2] == '=') {
            throw std::invalid_argument("data must be base64 text.");
        }
        std::uint32_t group = (Sextet(text[index]) << 18) | (Sextet(text[index + 1]) << 12);
        if (padding < 2) {
            group |= Sextet(text[index + 2]) << 6;
        }
        if (padding < 1) {
            group |= Sextet(text[index + 3]);
        }
        bytes.push_back(static_cast<std::uint8_t>(group >> 16));
        if (padding < 2) {
            bytes.push_back(static_cast<std::uint8_t>(group >> 8));
        }
        if (padding < 1) {
            bytes.push_back(static_cast<std::uint8_t>(group));
        }
    }
    return bytes;
}

}
