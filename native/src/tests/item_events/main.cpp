#include "../../modules/actors/events/equipment.h"
#include "../../modules/actors/events/objects.h"
#include "../../modules/crafting/events/items.h"
#include "../../modules/inventory/events/containers.h"
#include "../../modules/inventory/events/inventory_lists.h"
#include "../../modules/ui/events/examine.h"
#include <iostream>
#include <stdexcept>

namespace {

using f4forge::DataValue;
using namespace f4forge::game_events;

void Require(bool condition, const char* message)
{
    if (!condition) {
        throw std::runtime_error(message);
    }
}

// Collects every publication of one notification name.
struct Recorder {
    std::vector<DataValue> values;

    Recorder(f4forge::Channel& channel, const char* name)
    {
        channel.Events().Subscribe(name, [this](const DataValue& value) { values.push_back(value); });
    }
};

void Containers()
{
    f4forge::Channel channel;
    Runtime runtime;
    runtime.Start(channel, {});
    Recorder changes(channel, "game.container.changed");
    runtime.Invoke([&] {
        ContainerChanged(runtime, {0x14, 0, 0xF, 25, 0});
        ContainerChanged(runtime, {0, 0x1234, 0xA, -1, 0xFF000001});
    });
    Require(changes.values.size() == 2, "Container changes were not published");
    Require(changes.values[0] == DataValue({{"oldContainerFormId", 0x14}, {"newContainerFormId", 0},
        {"itemFormId", 0xF}, {"count", 25}, {"referenceFormId", 0}}), "Container payload changed");
    Require(changes.values[1].at("count") == -1 && changes.values[1].at("referenceFormId") == 0xFF000001u,
        "Signed count or high reference ID was not preserved");
    runtime.Stop();
}

void InventoryLists()
{
    Require(InventoryChangeName(0) == "add_stack" && InventoryChangeName(1) == "changed_stack"
        && InventoryChangeName(2) == "add_new_item" && InventoryChangeName(3) == "remove_item"
        && InventoryChangeName(4) == "clear" && InventoryChangeName(5) == "update_weight",
        "Inventory change names do not follow the engine order");
    Require(!InventoryChangeName(6) && !InventoryChangeName(0xFFFF), "Unknown change type was named");

    f4forge::Channel channel;
    Runtime runtime;
    runtime.Start(channel, {});
    Recorder changes(channel, "game.inventory.changed");
    runtime.Invoke([&] {
        InventoryChanged(runtime, {0x14, 1, 0x4822, 1, 2});
        InventoryChanged(runtime, {0x14, 9, 0x4822, 1, 0});
        InventoryChanged(runtime, {0x14, 4, 0, 0, 0});
    });
    Require(changes.values.size() == 2, "Unknown change type was published or a known one was lost");
    Require(changes.values[0] == DataValue({{"ownerFormId", 0x14}, {"changeType", "changed_stack"},
        {"itemFormId", 0x4822}, {"count", 1}, {"stackIndex", 2}}), "Inventory payload changed");
    Require(changes.values[1].at("changeType") == "clear" && changes.values[1].at("itemFormId") == 0,
        "A change without an item was not published with a zero ID");
    runtime.Stop();
}

void EquipmentAndObjects()
{
    f4forge::Channel channel;
    Runtime runtime;
    runtime.Start(channel, {});
    Recorder equips(channel, "game.actor.equip.changed");
    Recorder objects(channel, "game.object.loaded");
    runtime.Invoke([&] {
        ActorEquipChanged(runtime, {0x14, 0xDE, 1, true});
        ActorEquipChanged(runtime, {0x14, 0, 0, false});
        ActorEquipChanged(runtime, {0, 0xDE, 0, true});
        ObjectLoaded(runtime, 0x1234, true);
        ObjectLoaded(runtime, 0x1234, false);
        ObjectLoaded(runtime, 0, true);
    });
    Require(equips.values.size() == 2, "A missing actor was published or an equip change was lost");
    Require(equips.values[0] == DataValue({{"actorFormId", 0x14}, {"itemFormId", 0xDE},
        {"stackIndex", 1}, {"equipped", true}}), "Equip payload changed");
    Require(equips.values[1].at("equipped") == false && equips.values[1].at("itemFormId") == 0,
        "Unequip or missing item mapping failed");
    Require(objects.values.size() == 2 && objects.values[0] == DataValue({{"formId", 0x1234}, {"loaded", true}})
        && objects.values[1].at("loaded") == false, "Object load payload or zero-ID filtering failed");
    runtime.Stop();
}

void Crafting()
{
    f4forge::Channel channel;
    Runtime runtime;
    runtime.Start(channel, {});
    Recorder crafted(channel, "game.item.crafted");
    runtime.Invoke([&] {
        ItemCrafted(runtime, {0x10, 0x20, 0x30});
        ItemCrafted(runtime, {0, 0x20, 0});
    });
    Require(crafted.values.size() == 2 && crafted.values[0] == DataValue({{"workbenchFormId", 0x10},
        {"recipeFormId", 0x20}, {"createdItemFormId", 0x30}}), "Crafting payload changed");
    Require(crafted.values[1].at("workbenchFormId") == 0 && crafted.values[1].at("createdItemFormId") == 0,
        "Absent workbench or created item was not zero");
    runtime.Stop();
}

void Examine()
{
    Require(MissingMods({1, 2, 2, 3}, {2, 3, 4}) == std::vector<std::uint32_t>{1, 2},
        "Repeated mods were not counted separately");
    Require(MissingMods({}, {1}).empty(), "An empty list had missing mods");

    f4forge::Channel channel;
    Runtime runtime;
    runtime.Start(channel, {});
    Recorder modded(channel, "game.item.modded");
    int originalCalls = 0;
    std::vector<std::size_t> publishedBeforeOriginal;
    std::optional<ExaminedItem> state = ExaminedItem{0x14, 0xDE, {0x100, 0x200}};
    const auto read = [&] { return state; };
    const auto original = [&] {
        publishedBeforeOriginal.push_back(modded.values.size());
        ++originalCalls;
        state->mods = {0x100, 0x300};
    };

    ForwardModdedItem(runtime, read, original);
    Require(originalCalls == 1 && publishedBeforeOriginal == std::vector<std::size_t>{0}, "Original was not called once before publishing");
    Require(modded.values.size() == 1 && modded.values[0] == DataValue({{"ownerFormId", 0x14}, {"itemFormId", 0xDE},
        {"addedModFormIds", {0x300}}, {"removedModFormIds", {0x200}}}), "Mod difference payload changed");

    // The result cannot be read: the change is still reported, with empty lists.
    ForwardModdedItem(runtime, read, [&] {
        ++originalCalls;
        state.reset();
    });
    Require(originalCalls == 2 && modded.values.size() == 2 && modded.values[1].at("addedModFormIds").empty()
        && modded.values[1].at("removedModFormIds").empty() && modded.values[1].at("itemFormId") == 0xDE,
        "An unreadable result was not reported with empty lists");

    // The stack cannot be read before the change: nothing is published.
    ForwardModdedItem(runtime, read, [&] { ++originalCalls; });
    Require(originalCalls == 3 && modded.values.size() == 2, "An unknown item was published");

    // A failing read is isolated and never prevents the original.
    std::vector<std::string> errors;
    f4forge::Channel failingChannel;
    Runtime failing;
    failing.Start(failingChannel, [&](std::string_view error) { errors.emplace_back(error); });
    ForwardModdedItem(failing, []() -> std::optional<ExaminedItem> { throw std::runtime_error("read failed"); },
        [&] { ++originalCalls; });
    Require(originalCalls == 4 && errors.size() == 1, "A read failure blocked the original or was not reported");
    failing.Stop();

    runtime.Stop();
    state = ExaminedItem{0x14, 0xDE, {}};
    ForwardModdedItem(runtime, read, [&] { ++originalCalls; });
    Require(originalCalls == 5 && modded.values.size() == 2, "A stopped runtime blocked the original or still published");
}

}

int main()
{
    try {
        Containers();
        InventoryLists();
        EquipmentAndObjects();
        Crafting();
        Examine();
        std::cout << "Item event payloads, filtering and hook forwarding passed.\n";
        return 0;
    } catch (const std::exception& exception) {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
