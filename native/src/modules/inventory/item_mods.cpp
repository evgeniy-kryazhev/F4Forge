#include "item_mods.h"
#include "../forms/arguments.h"
#include <algorithm>
#include <limits>
#include <stdexcept>

namespace f4forge::inventory {

namespace {

ModRequest ReadMod(const DataValue& value, std::uint64_t ownerSession)
{
    if (!value.is_object()) {
        throw std::invalid_argument("Each modification must be an object.");
    }
    ModRequest request;
    request.modFormId = forms::RequiredFormId(value, "modFormId");
    if (forms::RequiredSession(value, "modSession") != ownerSession) {
        throw std::invalid_argument("The modification must belong to the owner's game session.");
    }
    if (value.contains("attachIndex") && !value.at("attachIndex").is_null()) {
        request.attachIndex = static_cast<std::uint8_t>(
            forms::ReadUnsigned(value.at("attachIndex"), "attachIndex", std::numeric_limits<std::int8_t>::max()));
    }
    if (value.contains("rank") && !value.at("rank").is_null()) {
        request.rank = static_cast<std::uint8_t>(
            forms::ReadUnsigned(value.at("rank"), "rank", std::numeric_limits<std::uint8_t>::max()));
        if (request.rank == 0) {
            throw std::invalid_argument("rank must be positive.");
        }
    }
    return request;
}

std::vector<std::uint32_t> ModIds(const StackState& state)
{
    std::vector<std::uint32_t> ids;
    for (const auto& mod : state.mods) {
        ids.push_back(mod.modFormId);
    }
    return ids;
}

}

ModRequest ReadModRequest(const DataValue& arguments)
{
    return ReadMod(arguments, forms::RequiredSession(arguments, "session"));
}

std::vector<ModRequest> ReadModList(const DataValue& arguments)
{
    std::vector<ModRequest> mods;
    if (!arguments.is_object() || !arguments.contains("mods") || arguments.at("mods").is_null()) {
        return mods;
    }
    const auto& list = arguments.at("mods");
    if (!list.is_array() || list.size() > MaxModsPerItem) {
        throw std::invalid_argument("mods must be an array of at most " + std::to_string(MaxModsPerItem) + " entries.");
    }
    const auto session = forms::RequiredSession(arguments, "session");
    for (const auto& value : list) {
        mods.push_back(ReadMod(value, session));
    }
    return mods;
}

AttachCheck CheckAttach(const AttachFacts& facts)
{
    if (facts.modTargetType != facts.itemType) {
        return {false, "The modification targets " + facts.modTargetType + " items, not " + facts.itemType + "."};
    }
    if (facts.attachPoint == NoAttachPoint) {
        return {false, "The modification has no attach point."};
    }
    if (std::find(facts.attachParents.begin(), facts.attachParents.end(), facts.attachPoint) == facts.attachParents.end()) {
        return {false, "The item has no slot for the modification's attach point."};
    }
    return {true, ""};
}

const InventoryStack* LocateChangedStack(const InventoryStacks& stacks, std::uint32_t itemFormId,
    std::uint32_t preferredIndex, const std::function<bool(const StackState&)>& matches)
{
    const InventoryStack* found = nullptr;
    for (const auto& stack : stacks) {
        if (stack.itemFormId != itemFormId || !matches(stack.state)) {
            continue;
        }
        if (stack.stackIndex == preferredIndex) {
            return &stack;
        }
        if (found == nullptr) {
            found = &stack;
        }
    }
    return found;
}

bool HasMod(const StackState& state, std::uint32_t modFormId)
{
    const auto ids = ModIds(state);
    return std::find(ids.begin(), ids.end(), modFormId) != ids.end();
}

bool HasModsAfterRemove(const StackState& after, const StackState& before, std::uint32_t modFormId)
{
    auto expected = ModIds(before);
    const auto position = std::find(expected.begin(), expected.end(), modFormId);
    if (position != expected.end()) {
        expected.erase(position);
    }
    auto actual = ModIds(after);
    std::sort(expected.begin(), expected.end());
    std::sort(actual.begin(), actual.end());
    return actual == expected;
}

DataValue ChangeResult(bool success, const InventoryStack* stack)
{
    if (stack == nullptr) {
        return {{"success", success}, {"stackIndex", nullptr}, {"fingerprint", nullptr}};
    }
    return {{"success", success}, {"stackIndex", stack->stackIndex}, {"fingerprint", Fingerprint(stack->state)}};
}

}
