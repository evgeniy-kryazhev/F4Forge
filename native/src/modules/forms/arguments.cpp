#include "arguments.h"
#include <limits>
#include <stdexcept>
#include <string>

namespace f4forge::forms {

std::uint64_t ReadUnsigned(const DataValue& value, const char* name, std::uint64_t maximum)
{
    if (!value.is_number_integer() || (!value.is_number_unsigned() && value.get<std::int64_t>() < 0)) {
        throw std::invalid_argument(std::string(name) + " must be an unsigned integer.");
    }
    const auto result = value.get<std::uint64_t>();
    if (result > maximum) {
        throw std::invalid_argument(std::string(name) + " is out of range.");
    }
    return result;
}

namespace {

std::uint64_t RequiredNonzero(const DataValue& arguments, const char* name, std::uint64_t maximum)
{
    if (!arguments.is_object() || !arguments.contains(name)) {
        throw std::invalid_argument(std::string(name) + " is required.");
    }
    const auto value = ReadUnsigned(arguments.at(name), name, maximum);
    if (value == 0) {
        throw std::invalid_argument(std::string(name) + " must be nonzero.");
    }
    return value;
}

}

std::uint32_t RequiredFormId(const DataValue& arguments, const char* name)
{
    return static_cast<std::uint32_t>(RequiredNonzero(arguments, name, std::numeric_limits<std::uint32_t>::max()));
}

std::uint64_t RequiredSession(const DataValue& arguments, const char* name)
{
    return RequiredNonzero(arguments, name, std::numeric_limits<std::uint64_t>::max());
}

Page ReadPage(const DataValue& arguments)
{
    Page page;
    if (!arguments.is_object()) {
        return page;
    }
    if (arguments.contains("offset")) {
        page.offset = static_cast<std::size_t>(
            ReadUnsigned(arguments.at("offset"), "offset", std::numeric_limits<std::uint32_t>::max()));
    }
    if (arguments.contains("limit")) {
        page.limit = static_cast<std::size_t>(ReadUnsigned(arguments.at("limit"), "limit", MaxPageSize));
        if (page.limit == 0) {
            throw std::invalid_argument("limit must be between 1 and " + std::to_string(MaxPageSize) + ".");
        }
    }
    return page;
}

}
