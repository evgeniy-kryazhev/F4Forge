#include "../../modules/inventory/item_mod_routes.h"
#include <iostream>
#include <stdexcept>
#include <string>

namespace {

using f4forge::Channel;
using f4forge::DataValue;
using namespace f4forge::inventory;

void Require(bool condition, const char* message)
{
    if (!condition) {
        throw std::runtime_error(message);
    }
}

DataValue Call(Channel& channel, const char* method, const DataValue& arguments)
{
    const auto& serializer = channel.Serializer();
    const auto request = serializer.Serialize({{"method", method}, {"arguments", arguments}});
    return serializer.Deserialize(channel.Call(request));
}

DataValue Value(Channel& channel, const char* method, const DataValue& arguments)
{
    const auto response = Call(channel, method, arguments);
    if (!response.at("success").get<bool>()) {
        throw std::runtime_error(method + std::string(" failed: ") + response.at("error").at("message").get<std::string>());
    }
    return response.at("value");
}

std::string Failure(Channel& channel, const char* method, const DataValue& arguments)
{
    const auto response = Call(channel, method, arguments);
    Require(!response.at("success").get<bool>(), "Expected the call to fail");
    return response.at("error").at("message").get<std::string>();
}

bool Contains(const std::string& text, const char* fragment)
{
    return text.find(fragment) != std::string::npos;
}

void ModArguments()
{
    const auto mod = ReadModRequest({{"session", 7}, {"modFormId", 0x40}, {"modSession", 7}, {"attachIndex", 2}, {"rank", 3}});
    Require(mod.modFormId == 0x40 && mod.attachIndex == 2 && mod.rank == 3, "A full request is read");
    const auto defaults = ReadModRequest({{"session", 7}, {"modFormId", 0x40}, {"modSession", 7}});
    Require(!defaults.attachIndex && defaults.rank == 1, "The slot and rank are optional");

    const auto rejects = [](const DataValue& arguments, const char* fragment) {
        try {
            ReadModRequest(arguments);
        } catch (const std::invalid_argument& error) {
            return Contains(error.what(), fragment);
        }
        return false;
    };
    Require(rejects({{"session", 7}, {"modFormId", 0x40}, {"modSession", 6}}, "game session"), "Foreign sessions are rejected");
    Require(rejects({{"session", 7}, {"modFormId", 0}, {"modSession", 7}}, "modFormId"), "Form ID zero is rejected");
    Require(rejects({{"session", 7}, {"modFormId", 0x40}}, "modSession"), "The mod session is required");
    Require(rejects({{"session", 7}, {"modFormId", 0x40}, {"modSession", 7}, {"attachIndex", 128}}, "attachIndex"),
        "Slots past 127 are rejected");
    Require(rejects({{"session", 7}, {"modFormId", 0x40}, {"modSession", 7}, {"rank", 0}}, "rank"), "Rank zero is rejected");

    Require(ReadModList({{"session", 7}}).empty(), "No mods list means no mods");
    Require(ReadModList({{"session", 7}, {"mods", nullptr}}).empty(), "A null mods list means no mods");
    const auto list = ReadModList({{"session", 7}, {"mods", {{{"modFormId", 1}, {"modSession", 7}}, {{"modFormId", 2}, {"modSession", 7}}}}});
    Require(list.size() == 2 && list[1].modFormId == 2, "A mods list keeps its order");
    bool rejected = false;
    try {
        ReadModList({{"session", 7}, {"mods", DataValue::array({1, 2})}});
    } catch (const std::invalid_argument&) {
        rejected = true;
    }
    Require(rejected, "Non-object list entries are rejected");
    rejected = false;
    try {
        ReadModList({{"session", 7}, {"mods", DataValue(std::vector<DataValue>(MaxModsPerItem + 1, {{"modFormId", 1}, {"modSession", 7}}))}});
    } catch (const std::invalid_argument&) {
        rejected = true;
    }
    Require(rejected, "Oversized lists are rejected");
}

void AttachChecks()
{
    Require(CheckAttach({"WEAP", "WEAP", 4, {1, 4}}).canAttach, "A matching slot allows attaching");
    Require(Contains(CheckAttach({"ARMO", "WEAP", 4, {4}}).reason, "targets ARMO"), "The target type is checked");
    Require(Contains(CheckAttach({"WEAP", "WEAP", 5, {4}}).reason, "no slot"), "The slot is checked");
    Require(Contains(CheckAttach({"WEAP", "WEAP", NoAttachPoint, {4}}).reason, "no attach point"), "A missing attach point is reported");
}

StackState Modded(std::vector<std::uint32_t> mods, bool equipped = false)
{
    StackState state{1, equipped, {}};
    for (const auto id : mods) {
        state.mods.push_back({id, 0, 1, false});
    }
    return state;
}

DataValue Descriptor(const InventoryStack& stack)
{
    return {{"formId", 10}, {"session", 7}, {"itemFormId", stack.itemFormId}, {"stackIndex", stack.stackIndex},
        {"fingerprint", Fingerprint(stack.state)}, {"modFormId", 0x40}, {"modSession", 7}};
}

struct Inventory {
    InventoryStacks stacks;
    int writes = 0;
    int refreshes = 0;
    bool engineSuccess = true;
    std::function<void(bool attach)> applyWrite;

    ItemModBackend Backend()
    {
        return {
            [this](const DataValue&) { return stacks; },
            [this](const DataValue&, const ItemInstance&, const ModRequest&, bool attach) {
                ++writes;
                if (applyWrite) {
                    applyWrite(attach);
                }
                return engineSuccess;
            },
            [](const DataValue&, const InventoryStack&, std::uint32_t) { return AttachFacts{"WEAP", "WEAP", 4, {4}}; },
            [this](const DataValue&, const InventoryStack&) { ++refreshes; }};
    }
};

void AttachAndRemove()
{
    Channel channel;
    Inventory inventory;
    // Two identical items share a stack; modifying one splits it off as stack 1.
    inventory.stacks = {{0x100, 0, {2, true, {}}, nullptr}};
    inventory.applyWrite = [&](bool) {
        inventory.stacks = {{0x100, 0, {1, false, {}}, nullptr}, {0x100, 1, Modded({0x40}, true), nullptr}};
    };
    ItemModRoutes routes(channel, inventory.Backend());

    const auto attached = Value(channel, "inventory.attach_item_mod", Descriptor({0x100, 0, {2, true, {}}, nullptr}));
    Require(attached.at("success") == true && attached.at("stackIndex") == 1, "The split stack is located");
    Require(attached.at("fingerprint") == Fingerprint(Modded({0x40}, true)), "The new fingerprint is returned");
    Require(inventory.refreshes == 1, "An equipped stack is refreshed");

    inventory.applyWrite = [&](bool) { inventory.stacks = {{0x100, 1, Modded({}, false), nullptr}}; };
    const auto removed = Value(channel, "inventory.remove_item_mod", Descriptor(inventory.stacks[1]));
    Require(removed.at("success") == true && removed.at("stackIndex") == 1, "The stack without the mod is located");
    Require(inventory.refreshes == 2, "The equipped stack is refreshed again");

    const auto missing = Failure(channel, "inventory.remove_item_mod", Descriptor(inventory.stacks[0]));
    Require(Contains(missing, "not attached"), "Removing a missing modification fails before the engine");
    Require(inventory.writes == 2, "Rejected removals never write");

    inventory.engineSuccess = false;
    inventory.applyWrite = nullptr;
    const auto refused = Value(channel, "inventory.attach_item_mod", Descriptor(inventory.stacks[0]));
    Require(refused.at("success") == false && refused.at("stackIndex").is_null(), "An engine refusal is reported");
    Require(inventory.refreshes == 2, "A refused change is not refreshed");
}

void Rejections()
{
    Channel channel;
    Inventory inventory;
    inventory.stacks = {{0x100, 0, Modded({0x40}), nullptr}};
    ItemModRoutes routes(channel, inventory.Backend());
    auto descriptor = Descriptor(inventory.stacks[0]);

    auto stale = descriptor;
    stale["fingerprint"] = Fingerprint(inventory.stacks[0].state) + 1;
    Require(Contains(Failure(channel, "inventory.attach_item_mod", stale), "Read the inventory again"), "Stale descriptors fail");
    auto ranked = descriptor;
    ranked["rank"] = 2;
    Require(Contains(Failure(channel, "inventory.attach_item_mod", ranked), "rank"), "Rank is rejected for existing items");
    auto foreign = descriptor;
    foreign["modSession"] = 6;
    Require(Contains(Failure(channel, "inventory.attach_item_mod", foreign), "game session"), "Foreign mods are rejected");
    Require(inventory.writes == 0, "Rejected changes never write");

    const auto check = Value(channel, "inventory.can_attach_item_mod", descriptor);
    Require(check.at("canAttach") == true && check.at("reason") == "", "The attach check is reported");
}

}

int main()
{
    try {
        ModArguments();
        AttachChecks();
        AttachAndRemove();
        Rejections();
        std::cout << "Inventory mod tests passed.\n";
        return 0;
    } catch (const std::exception& exception) {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
