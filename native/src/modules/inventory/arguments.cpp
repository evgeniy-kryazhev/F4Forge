#include "arguments.h"
#include "../forms/arguments.h"
#include <stdexcept>
#include <string>

namespace f4forge::inventory {
namespace {

bool IsMissing(const DataValue& arguments, const char* name)
{
    return !arguments.is_object() || !arguments.contains(name) || arguments.at(name).is_null();
}

}

bool ReadBoolean(const DataValue& arguments, const char* name, std::optional<bool> fallback)
{
    if (IsMissing(arguments, name)) {
        if (!fallback) {
            throw std::invalid_argument(std::string(name) + " is required.");
        }
        return *fallback;
    }
    const auto& value = arguments.at(name);
    if (!value.is_boolean()) {
        throw std::invalid_argument(std::string(name) + " must be a boolean.");
    }
    return value.get<bool>();
}

std::optional<std::uint32_t> ReadOptionalFormId(const DataValue& arguments, const char* name)
{
    if (IsMissing(arguments, name)) {
        return std::nullopt;
    }
    return forms::RequiredFormId(arguments, name);
}

}
