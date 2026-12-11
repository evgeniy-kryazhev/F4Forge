#include "../../modules/actors/equipment_routes.h"
#include <iostream>
#include <stdexcept>
#include <string>

namespace {

using f4forge::Channel;
using f4forge::DataValue;
using namespace f4forge::actors;
using f4forge::inventory::Fingerprint;
using f4forge::inventory::InventoryStack;
using f4forge::inventory::StackState;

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

struct Actor {
    bool isActor = true;
    InventoryStacks stacks;
    int engineCalls = 0;
    std::uint32_t lastCount = 0;
    bool lastSounds = true;
    bool lastReloadAll = false;
    std::uint32_t droppedReference = 0x500;

    EquipmentBackend Backend()
    {
        return {
            [this](const DataValue&) {
                if (!isActor) {
                    throw std::invalid_argument("The inventory owner is not an actor: 10");
                }
            },
            [this](const DataValue&) { return stacks; },
            [this](const DataValue&, const ItemInstance&, std::uint32_t count, bool playSounds) {
                ++engineCalls;
                lastCount = count;
                lastSounds = playSounds;
                return true;
            },
            [this](const DataValue&, const ItemInstance&, bool playSounds) {
                ++engineCalls;
                lastSounds = playSounds;
                return true;
            },
            [this](const DataValue&, const ItemInstance&, std::int32_t count) {
                ++engineCalls;
                lastCount = static_cast<std::uint32_t>(count);
                return droppedReference;
            },
            [this](const DataValue&, bool reloadAll) {
                ++engineCalls;
                lastReloadAll = reloadAll;
            }};
    }
};

DataValue Descriptor(const InventoryStack& stack)
{
    return {{"formId", 10}, {"session", 7}, {"itemFormId", stack.itemFormId}, {"stackIndex", stack.stackIndex},
        {"fingerprint", Fingerprint(stack.state)}};
}

void Arguments()
{
    Require(ReadFlag(DataValue::object(), "playSounds", false) == false, "Flags default when absent");
    Require(ReadFlag({{"playSounds", nullptr}}, "playSounds", true) == true, "Null flags use the default");
    Require(ReadFlag({{"playSounds", true}}, "playSounds", false) == true, "Flags are read");
    bool rejected = false;
    try {
        ReadFlag({{"playSounds", 1}}, "playSounds", false);
    } catch (const std::invalid_argument&) {
        rejected = true;
    }
    Require(rejected, "Non-boolean flags are rejected");
    Require(ReadOptionalCount(DataValue::object()) == 1, "The count defaults to one");
    Require(ReadOptionalCount({{"count", 3}}) == 3, "The count is read");
}

void EquipAndUnequip()
{
    Channel channel;
    Actor actor;
    actor.stacks = {{0x100, 0, StackState{2, false, {}}, nullptr}, {0x100, 1, StackState{1, true, {}}, nullptr}};
    EquipmentRoutes routes(channel, actor.Backend());
    const auto unequipped = Descriptor(actor.stacks[0]);
    const auto equipped = Descriptor(actor.stacks[1]);

    Require(Value(channel, "actors.equip_item", unequipped) == true, "An unequipped stack is equipped");
    Require(actor.lastCount == 1 && actor.lastSounds == false, "Equip defaults to one item without sounds");
    auto withOptions = unequipped;
    withOptions["count"] = 2;
    withOptions["playSounds"] = true;
    Require(Value(channel, "actors.equip_item", withOptions) == true && actor.lastCount == 2 && actor.lastSounds,
        "Equip options are forwarded");
    Require(Value(channel, "actors.unequip_item", equipped) == true, "An equipped stack is unequipped");
    Require(actor.engineCalls == 3, "Valid calls reach the engine");

    Require(Contains(Failure(channel, "actors.equip_item", equipped), "already equipped"), "Equipping twice fails");
    Require(Contains(Failure(channel, "actors.unequip_item", unequipped), "not equipped"), "Unequipping an idle stack fails");
    withOptions["count"] = 3;
    Require(Contains(Failure(channel, "actors.equip_item", withOptions), "exceeds"), "Equip counts are bounded by the stack");
    auto stale = unequipped;
    stale["fingerprint"] = Fingerprint(actor.stacks[0].state) + 1;
    Require(Contains(Failure(channel, "actors.equip_item", stale), "Read the inventory again"), "Stale descriptors fail");
    auto badSounds = unequipped;
    badSounds["playSounds"] = "yes";
    Require(Contains(Failure(channel, "actors.equip_item", badSounds), "boolean"), "playSounds must be a boolean");

    actor.isActor = false;
    Require(Contains(Failure(channel, "actors.equip_item", unequipped), "not an actor"), "Containers cannot equip");
    Require(actor.engineCalls == 3, "Rejected calls never reach the engine");
}

void DropAndReset()
{
    Channel channel;
    Actor actor;
    actor.stacks = {{0x100, 0, StackState{3, false, {}}, nullptr}};
    EquipmentRoutes routes(channel, actor.Backend());
    auto drop = Descriptor(actor.stacks[0]);

    drop["count"] = 2;
    Require(Value(channel, "actors.drop_item", drop) == 0x500 && actor.lastCount == 2, "The dropped reference is returned");
    actor.droppedReference = 0;
    Require(Value(channel, "actors.drop_item", drop).is_null(), "No reference is reported as null");
    drop["count"] = 4;
    Require(Contains(Failure(channel, "actors.drop_item", drop), "exceeds"), "Drop counts are bounded by the stack");
    drop.erase("count");
    Require(Contains(Failure(channel, "actors.drop_item", drop), "count is required"), "Drop requires a count");

    Require(Value(channel, "actors.reset_3d", {{"formId", 10}, {"session", 7}}) == true && !actor.lastReloadAll,
        "Reset defaults to a partial reload");
    Require(Value(channel, "actors.reset_3d", {{"formId", 10}, {"session", 7}, {"reloadAll", true}}) == true
            && actor.lastReloadAll,
        "reloadAll is forwarded");
    actor.isActor = false;
    Require(Contains(Failure(channel, "actors.reset_3d", {{"formId", 10}, {"session", 7}}), "not an actor"),
        "Only actors can reset 3D");
}

void Lifetime()
{
    Channel channel;
    bool rejected = false;
    try {
        EquipmentRoutes incomplete(channel, {});
    } catch (const std::invalid_argument&) {
        rejected = true;
    }
    Require(rejected && channel.RegisteredMethods().empty(), "An incomplete backend registers nothing");
    {
        Actor actor;
        EquipmentRoutes routes(channel, actor.Backend());
        Require(channel.RegisteredMethods().size() == 4, "Equipment routes are registered");
    }
    Require(channel.RegisteredMethods().empty(), "Routes are removed on destruction");
}

}

int main()
{
    try {
        Arguments();
        EquipAndUnequip();
        DropAndReset();
        Lifetime();
        std::cout << "Actor equipment tests passed.\n";
        return 0;
    } catch (const std::exception& exception) {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
