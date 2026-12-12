#include "../../modules/inventory/container_entry_routes.h"
#include "../../modules/inventory/item_health_routes.h"
#include "../../modules/inventory/owner_routes.h"
#include <iostream>
#include <stdexcept>
#include <string>

namespace {

using f4forge::Channel;
using f4forge::DataValue;
using f4forge::forms::Session;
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

template<class Routes, class Backend>
bool RejectsIncomplete(Channel& channel, Backend backend)
{
    try {
        Routes routes(channel, std::move(backend));
    } catch (const std::invalid_argument&) {
        return channel.RegisteredMethods().empty();
    }
    return false;
}

const DataValue Owner = {{"formId", 10}, {"session", 7}};

struct Inventory {
    ItemTotals totals;
    std::int64_t gold = 0;
    bool hasItem = true;
    bool lastLeveledOnly = true;
    int resets = 0;
    int merges = 0;

    OwnerBackend Backend()
    {
        return {
            [this](const DataValue& arguments) {
                Require(arguments.at("itemFormId") == 0x100, "The item argument is forwarded");
                return totals;
            },
            [this](const DataValue&) { return gold; },
            [this](const DataValue&) {
                ++merges;
                return hasItem;
            },
            [this](const DataValue&, bool leveledOnly) {
                ++resets;
                lastLeveledOnly = leveledOnly;
            }};
    }
};

void OwnerRoutesForwardResults()
{
    Channel channel;
    Inventory inventory;
    inventory.totals = {5, 2, 1.5f, 1};
    inventory.gold = 5'000'000'000;
    OwnerRoutes routes(channel, inventory.Backend());
    auto item = Owner;
    item["itemFormId"] = 0x100;

    const auto totals = Value(channel, "inventory.item_totals", item);
    Require(totals.at("count") == 5 && totals.at("stackCount") == 2 && totals.at("questItemCount") == 1,
        "Totals are reported");
    Require(totals.at("totalWeight").get<float>() == 1.5f, "The total weight is reported");
    inventory.totals = {};
    Require(Value(channel, "inventory.item_totals", item).at("count") == 0, "A missing item reports zero totals");

    Require(Value(channel, "inventory.gold_amount", Owner) == 5'000'000'000, "Gold beyond 32 bits is reported");

    Require(Value(channel, "inventory.merge_stacks", item) == true, "Merging reports a present item");
    inventory.hasItem = false;
    Require(Value(channel, "inventory.merge_stacks", item) == false, "Merging reports a missing item");
    Require(inventory.merges == 2, "Merges reach the engine");
}

void ResetReadsTheLeveledFlag()
{
    Channel channel;
    Inventory inventory;
    OwnerRoutes routes(channel, inventory.Backend());

    Require(Value(channel, "inventory.reset", Owner) == true && !inventory.lastLeveledOnly,
        "Reset defaults to the whole inventory");
    auto leveled = Owner;
    leveled["leveledOnly"] = true;
    Require(Value(channel, "inventory.reset", leveled) == true && inventory.lastLeveledOnly, "leveledOnly is forwarded");
    leveled["leveledOnly"] = "yes";
    Require(Contains(Failure(channel, "inventory.reset", leveled), "boolean"), "leveledOnly must be a boolean");
    Require(inventory.resets == 2, "Rejected resets never reach the engine");
}

struct Stacks {
    InventoryStacks stacks;
    float lastHealth = -1.0f;
    int writes = 0;

    ItemHealthBackend Backend()
    {
        return {
            [this](const DataValue&) { return stacks; },
            [this](const DataValue&, const ItemInstance&, float health) {
                ++writes;
                lastHealth = health;
            }};
    }
};

DataValue Descriptor(const InventoryStack& stack)
{
    auto descriptor = Owner;
    descriptor["itemFormId"] = stack.itemFormId;
    descriptor["stackIndex"] = stack.stackIndex;
    descriptor["fingerprint"] = Fingerprint(stack.state);
    return descriptor;
}

void HealthIsValidatedBeforeTheEngine()
{
    Channel channel;
    Stacks inventory;
    inventory.stacks = {{0x100, 0, StackState{1, false, {}}, nullptr}};
    ItemHealthRoutes routes(channel, inventory.Backend());
    auto request = Descriptor(inventory.stacks[0]);

    request["health"] = 0.25;
    Require(Value(channel, "inventory.set_item_health", request) == true && inventory.lastHealth == 0.25f,
        "The health is forwarded");
    request["health"] = 0;
    Require(Value(channel, "inventory.set_item_health", request) == true && inventory.lastHealth == 0.0f,
        "Integer health is accepted");

    request["health"] = 1.5;
    Require(Contains(Failure(channel, "inventory.set_item_health", request), "from 0 to 1"), "Health above 1 is rejected");
    request["health"] = -0.1;
    Require(Contains(Failure(channel, "inventory.set_item_health", request), "from 0 to 1"), "Negative health is rejected");
    request["health"] = "full";
    Require(Contains(Failure(channel, "inventory.set_item_health", request), "number"), "Health must be a number");
    request.erase("health");
    Require(Contains(Failure(channel, "inventory.set_item_health", request), "required"), "Health is required");

    auto stale = Descriptor(inventory.stacks[0]);
    stale["fingerprint"] = Fingerprint(inventory.stacks[0].state) + 1;
    stale["health"] = 0.5;
    Require(Contains(Failure(channel, "inventory.set_item_health", stale), "Read the inventory again"),
        "Stale descriptors fail");
    Require(inventory.writes == 2, "Rejected calls never reach the engine");
}

void ContainerEntriesRequireTheSession()
{
    Channel channel;
    bool gameThread = true;
    Session session([&gameThread] { return gameThread; });
    session.Ready(true);
    std::uint32_t requested = 0;
    ContainerEntryRoutes routes(channel, session, {[&requested](std::uint32_t formId) {
        requested = formId;
        return ContainerEntries{{0x100, 3}, {0x200, 1}};
    }});

    const auto current = static_cast<std::int64_t>(session.Require());
    const auto entries = Value(channel, "inventory.container_entries", {{"formId", 10}, {"session", current}});
    Require(requested == 10 && entries.size() == 2, "Entries are listed");
    Require(entries[0].at("itemFormId") == 0x100 && entries[0].at("count") == 3, "Entry fields are reported");

    Require(Contains(Failure(channel, "inventory.container_entries", {{"formId", 10}, {"session", current + 1}}), "expired"),
        "Expired sessions are rejected");
    gameThread = false;
    Require(Contains(Failure(channel, "inventory.container_entries", {{"formId", 10}, {"session", current}}), "game thread"),
        "Entries are read on the game thread");
}

void Lifetime()
{
    Channel channel;
    Require(RejectsIncomplete<OwnerRoutes>(channel, OwnerBackend{}), "An incomplete owner backend registers nothing");
    Require(RejectsIncomplete<ItemHealthRoutes>(channel, ItemHealthBackend{}), "An incomplete health backend registers nothing");
    Session session([] { return true; });
    bool rejected = false;
    try {
        ContainerEntryRoutes incomplete(channel, session, {});
    } catch (const std::invalid_argument&) {
        rejected = true;
    }
    Require(rejected && channel.RegisteredMethods().empty(), "An incomplete container backend registers nothing");
    {
        Inventory inventory;
        Stacks stacks;
        OwnerRoutes owners(channel, inventory.Backend());
        ItemHealthRoutes health(channel, stacks.Backend());
        ContainerEntryRoutes entries(channel, session, {[](std::uint32_t) { return ContainerEntries{}; }});
        Require(channel.RegisteredMethods().size() == 6, "Inventory state routes are registered");
    }
    Require(channel.RegisteredMethods().empty(), "Routes are removed on destruction");
}

}

int main()
{
    try {
        OwnerRoutesForwardResults();
        ResetReadsTheLeveledFlag();
        HealthIsValidatedBeforeTheEngine();
        ContainerEntriesRequireTheSession();
        Lifetime();
        std::cout << "Inventory state tests passed.\n";
        return 0;
    } catch (const std::exception& exception) {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
