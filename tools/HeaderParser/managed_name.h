#pragma once

#include <cctype>
#include <cstdint>
#include <sstream>
#include <string>
#include <string_view>

// Preserve CommonLib acronyms while converting word and scope separators to casing.
inline std::string ManagedIdentifier(std::string_view native, bool capitalizeFirst = true)
{
    std::string name;
    bool capitalize = capitalizeFirst;
    for (char letter : native) {
        if (letter == '_' || letter == ':') {
            capitalize = true;
            continue;
        }
        if (capitalize) {
            letter = static_cast<char>(std::toupper(static_cast<unsigned char>(letter)));
        }
        name.push_back(letter);
        capitalize = false;
    }
    return name;
}

inline std::string SignatureSuffix(std::string_view route)
{
    std::uint64_t hash = 14695981039346656037ull;
    for (const unsigned char value : route) {
        hash = (hash ^ value) * 1099511628211ull;
    }
    std::ostringstream suffix;
    suffix << std::hex << hash;
    return suffix.str();
}
