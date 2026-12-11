#include "item_instance.h"
#include "../forms/arguments.h"
#include <limits>
#include <stdexcept>

namespace f4forge::inventory {

namespace {

constexpr std::uint64_t FnvOffset = 14695981039346656037ULL;
constexpr std::uint64_t FnvPrime = 1099511628211ULL;

void Mix(std::uint64_t& hash, std::uint64_t value, int bytes)
{
    for (int index = 0; index < bytes; ++index) {
        hash ^= (value >> (index * 8)) & 0xff;
        hash *= FnvPrime;
    }
}

const DataValue& Required(const DataValue& arguments, const char* name)
{
    if (!arguments.is_object() || !arguments.contains(name)) {
        throw std::invalid_argument(std::string(name) + " is required.");
    }
    return arguments.at(name);
}

}

std::uint64_t Fingerprint(const StackState& state)
{
    auto hash = FnvOffset;
    Mix(hash, state.mods.size(), 4);
    for (const auto& mod : state.mods) {
        Mix(hash, mod.modFormId, 4);
        Mix(hash, mod.attachIndex, 1);
        Mix(hash, mod.rank, 1);
        Mix(hash, mod.disabled ? 1 : 0, 1);
    }
    Mix(hash, state.count, 4);
    Mix(hash, state.equipped ? 1 : 0, 1);
    return hash;
}

ItemInstance ReadItemInstance(const DataValue& arguments)
{
    ItemInstance instance;
    instance.itemFormId = forms::RequiredFormId(arguments, "itemFormId");
    instance.stackIndex = static_cast<std::uint32_t>(forms::ReadUnsigned(
        Required(arguments, "stackIndex"), "stackIndex", std::numeric_limits<std::uint32_t>::max()));
    instance.fingerprint = forms::ReadUnsigned(
        Required(arguments, "fingerprint"), "fingerprint", std::numeric_limits<std::uint64_t>::max());
    return instance;
}

std::int32_t ReadCount(const DataValue& arguments)
{
    const auto count = forms::ReadUnsigned(Required(arguments, "count"), "count", std::numeric_limits<std::int32_t>::max());
    if (count == 0) {
        throw std::invalid_argument("count must be positive.");
    }
    return static_cast<std::int32_t>(count);
}

std::string ReadDisplayName(const DataValue& arguments)
{
    const auto& value = Required(arguments, "name");
    if (!value.is_string()) {
        throw std::invalid_argument("name must be a string.");
    }
    auto name = value.get<std::string>();
    if (name.empty() || name.size() > MaxDisplayNameBytes || name.find('\0') != std::string::npos) {
        throw std::invalid_argument("name must be 1 to " + std::to_string(MaxDisplayNameBytes)
            + " bytes of text without NUL characters.");
    }
    return name;
}

DataValue StackStateValue(const StackState& state)
{
    auto mods = DataValue::array();
    for (const auto& mod : state.mods) {
        mods.push_back({{"modFormId", mod.modFormId}, {"attachIndex", mod.attachIndex}, {"rank", mod.rank},
            {"disabled", mod.disabled}});
    }
    return {{"count", state.count}, {"equipped", state.equipped}, {"mods", std::move(mods)},
        {"fingerprint", Fingerprint(state)}};
}

}
