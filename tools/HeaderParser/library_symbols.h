#pragma once

#include <array>
#include <cstdint>
#include <filesystem>
#include <fstream>
#include <set>
#include <stdexcept>
#include <string>
#include <string_view>

// MSVC's first archive linker member contains big-endian offsets followed by
// the NUL-terminated decorated names of definitions available to the linker.
inline std::set<std::string> ReadLibrarySymbols(const std::filesystem::path& library)
{
    std::ifstream input(library, std::ios::binary);
    std::array<char, 68> header{};
    input.read(header.data(), header.size());
    if (!input || std::string_view(header.data(), 9) != "!<arch>\n/") {
        throw std::runtime_error("Missing COFF linker member in " + library.string());
    }
    const auto length = std::stoul(std::string(header.data() + 56, 10));
    std::string member(length, '\0');
    input.read(member.data(), length);
    if (!input || length < 4) {
        throw std::runtime_error("Truncated COFF linker member");
    }
    std::size_t count = 0;
    for (std::size_t index = 0; index < 4; ++index) {
        count = count * 256 + static_cast<unsigned char>(member[index]);
    }
    if (count > (length - 4) / 4) {
        throw std::runtime_error("Invalid COFF symbol count");
    }
    std::size_t start = 4 + count * 4;
    std::set<std::string> symbols;
    for (std::size_t index = 0; index < count; ++index) {
        const auto end = member.find('\0', start);
        if (end == std::string::npos) {
            throw std::runtime_error("Invalid COFF symbol name");
        }
        symbols.insert(member.substr(start, end - start));
        start = end + 1;
    }
    return symbols;
}
