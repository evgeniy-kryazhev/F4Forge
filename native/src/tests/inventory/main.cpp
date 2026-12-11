#include "../../modules/inventory/item_routes.h"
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

StackState Modded(std::uint32_t count)
{
    return {count, false, {{0x40, 0, 1, false}, {0x41, 1, 1, false}}};
}

void Fingerprints()
{
    const auto base = Fingerprint(Modded(1));
    Require(base == Fingerprint(Modded(1)), "Equal states share a fingerprint");
    Require(base != Fingerprint(Modded(2)), "The count changes the fingerprint");

    auto equipped = Modded(1);
    equipped.equipped = true;
    Require(base != Fingerprint(equipped), "The equipped state changes the fingerprint");

    auto reordered = Modded(1);
    std::swap(reordered.mods[0], reordered.mods[1]);
    Require(base != Fingerprint(reordered), "Modification order changes the fingerprint");

    auto disabled = Modded(1);
    disabled.mods[1].disabled = true;
    Require(base != Fingerprint(disabled), "A disabled modification changes the fingerprint");

    auto ranked = Modded(1);
    ranked.mods[0].rank = 2;
    Require(base != Fingerprint(ranked), "The rank changes the fingerprint");

    Require(Fingerprint({}) != Fingerprint({0, false, {{0, 0, 0, false}}}), "An empty slot differs from no slots");
}

struct Inventory {
    InventoryStacks stacks;
    int reads = 0;
    int removed = 0;
    std::string renamed;

    ItemInstanceBackend Backend()
    {
        return {
            [this](const DataValue& arguments) {
                Require(arguments.at("formId") == 10 && arguments.at("session") == 7, "The owner arguments are forwarded");
                ++reads;
                return stacks;
            },
            [this](const DataValue&, const ItemInstance&, std::int32_t count) { removed += count; },
            [this](const DataValue&, const ItemInstance&, const std::string& name) { renamed = name; }};
    }
};

InventoryStacks Sample(std::size_t count)
{
    InventoryStacks stacks;
    for (std::uint32_t index = 0; index < count; ++index) {
        stacks.push_back({0x100 + index / 2, index % 2, Modded(index + 1),
            [index] { return DataValue{{"displayName", "Предмет ✓ " + std::to_string(index)}}; }});
    }
    return stacks;
}

DataValue Descriptor(const InventoryStack& stack)
{
    return {{"formId", 10}, {"session", 7}, {"itemFormId", stack.itemFormId}, {"stackIndex", stack.stackIndex},
        {"fingerprint", Fingerprint(stack.state)}};
}

void PagingAndDetails()
{
    Channel channel;
    Inventory inventory;
    inventory.stacks = Sample(5);
    ItemInstanceRoutes routes(channel, inventory.Backend());

    const auto first = Value(channel, "inventory.items", {{"formId", 10}, {"session", 7}, {"limit", 2}});
    Require(first.at("items").size() == 2 && first.at("nextOffset") == 2, "The first page holds two stacks");
    const auto& stack = first.at("items").front();
    Require(stack.at("itemFormId") == 0x100 && stack.at("stackIndex") == 0, "Stacks keep their item and index");
    Require(stack.at("displayName") == "Предмет ✓ 0", "Details and Unicode names are included");
    Require(stack.at("mods").size() == 2 && stack.at("mods").front().at("modFormId") == 0x40, "Modifications are listed");
    Require(stack.at("fingerprint") == Fingerprint(inventory.stacks[0].state), "The fingerprint is included");

    const auto last = Value(channel, "inventory.items", {{"formId", 10}, {"session", 7}, {"offset", 4}});
    Require(last.at("items").size() == 1 && last.at("nextOffset").is_null(), "The last page ends the inventory");

    inventory.stacks.clear();
    const auto empty = Value(channel, "inventory.items", {{"formId", 10}, {"session", 7}});
    Require(empty.at("items").empty() && empty.at("nextOffset").is_null(), "An empty inventory has one empty page");

    const auto reads = inventory.reads;
    Require(Contains(Failure(channel, "inventory.items", {{"formId", 10}, {"session", 7}, {"limit", 0}}), "limit"),
        "Limit zero is rejected");
    Require(Contains(Failure(channel, "inventory.items", {{"formId", 10}, {"session", 7}, {"offset", -1}}), "offset"),
        "Negative offsets are rejected");
    Require(inventory.reads == reads, "Invalid paging does not read the inventory");
}

void DescriptorsAndChanges()
{
    Channel channel;
    Inventory inventory;
    inventory.stacks = Sample(3);
    ItemInstanceRoutes routes(channel, inventory.Backend());
    const auto descriptor = Descriptor(inventory.stacks[1]);

    Require(Value(channel, "inventory.item", descriptor).at("stackIndex") == 1, "A descriptor reads its stack");

    auto outOfBounds = descriptor;
    outOfBounds["stackIndex"] = 99;
    Require(Contains(Failure(channel, "inventory.item", outOfBounds), "Read the inventory again"),
        "A stack index past the end reports a changed item");

    inventory.stacks[1].state.count += 1;
    Require(Failure(channel, "inventory.item", descriptor) == "The inventory item changed. Read the inventory again.",
        "A changed stack is detected");
    Require(Contains(Failure(channel, "inventory.remove_item", [&] {
            auto removal = descriptor;
            removal["count"] = 1;
            return removal;
        }()), "Read the inventory again"),
        "A changed stack is not removed");
    Require(inventory.removed == 0, "A stale descriptor never reaches the engine");

    auto missing = descriptor;
    missing.erase("fingerprint");
    Require(Contains(Failure(channel, "inventory.item", missing), "fingerprint is required"), "The fingerprint is required");
    auto negative = descriptor;
    negative["stackIndex"] = -1;
    Require(Contains(Failure(channel, "inventory.item", negative), "stackIndex"), "Negative stack indexes are rejected");
}

void RemoveAndRename()
{
    Channel channel;
    Inventory inventory;
    inventory.stacks = Sample(2);
    ItemInstanceRoutes routes(channel, inventory.Backend());
    auto descriptor = Descriptor(inventory.stacks[1]);

    auto removal = descriptor;
    removal["count"] = 2;
    Require(Value(channel, "inventory.remove_item", removal) == true, "Items are removed from a stack");
    Require(inventory.removed == 2, "The count reaches the engine");
    removal["count"] = 3;
    Require(Contains(Failure(channel, "inventory.remove_item", removal), "exceeds"), "Removing more than the stack fails");
    removal["count"] = 0;
    Require(Contains(Failure(channel, "inventory.remove_item", removal), "positive"), "Removing zero fails");
    Require(inventory.removed == 2, "Rejected removals never reach the engine");

    auto rename = descriptor;
    rename["name"] = "Новое имя Ω";
    Require(Value(channel, "inventory.set_item_name", rename) == true, "A stack can be renamed");
    Require(inventory.renamed == "Новое имя Ω", "The UTF-8 name reaches the engine");
    rename["name"] = "";
    Require(Contains(Failure(channel, "inventory.set_item_name", rename), "name"), "Empty names are rejected");
    rename["name"] = std::string("a\0b", 3);
    Require(Contains(Failure(channel, "inventory.set_item_name", rename), "NUL"), "NUL characters are rejected");
    rename["name"] = std::string(MaxDisplayNameBytes + 1, 'x');
    Require(Contains(Failure(channel, "inventory.set_item_name", rename), "name"), "Long names are rejected");
    rename["name"] = 5;
    Require(Contains(Failure(channel, "inventory.set_item_name", rename), "string"), "Non-string names are rejected");
    Require(inventory.renamed == "Новое имя Ω", "Rejected names never reach the engine");
}

void Lifetime()
{
    Channel channel;
    bool rejected = false;
    try {
        ItemInstanceRoutes incomplete(channel, {});
    } catch (const std::invalid_argument&) {
        rejected = true;
    }
    Require(rejected && channel.RegisteredMethods().empty(), "An incomplete backend registers nothing");
    {
        Inventory inventory;
        ItemInstanceRoutes routes(channel, inventory.Backend());
        Require(channel.RegisteredMethods().size() == 4, "Item routes are registered");
    }
    Require(channel.RegisteredMethods().empty(), "Routes are removed on destruction");
}

}

int main()
{
    try {
        Fingerprints();
        PagingAndDetails();
        DescriptorsAndChanges();
        RemoveAndRename();
        Lifetime();
        std::cout << "Inventory tests passed.\n";
        return 0;
    } catch (const std::exception& exception) {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
