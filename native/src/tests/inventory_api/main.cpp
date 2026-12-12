#include "../../modules/inventory/arguments.h"
#include "../../modules/inventory/armor_slot_routes.h"
#include "../../modules/inventory/container_edit_routes.h"
#include "../../modules/inventory/handle_routes.h"
#include "../../modules/inventory/list_routes.h"
#include "../../modules/inventory/reference_inventory_routes.h"
#include "../../modules/inventory/stack_detail_routes.h"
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

template<class Routes, class Backend>
bool RejectsIncomplete(Channel& channel, Session& session, Backend backend)
{
    try {
        Routes routes(channel, session, std::move(backend));
    } catch (const std::invalid_argument&) {
        return channel.RegisteredMethods().empty();
    }
    return false;
}

const DataValue Owner = {{"formId", 10}, {"session", 7}};

DataValue OwnerItem()
{
    auto arguments = Owner;
    arguments["itemFormId"] = 0x100;
    return arguments;
}

DataValue Descriptor(const InventoryStack& stack)
{
    auto descriptor = Owner;
    descriptor["itemFormId"] = stack.itemFormId;
    descriptor["stackIndex"] = stack.stackIndex;
    descriptor["fingerprint"] = Fingerprint(stack.state);
    return descriptor;
}

DataValue Stale(const InventoryStack& stack)
{
    auto descriptor = Descriptor(stack);
    descriptor["fingerprint"] = Fingerprint(stack.state) + 1;
    return descriptor;
}

// One unequipped stack of three items and one equipped stack of a single item.
InventoryStacks TwoStacks()
{
    return {{0x100, 0, StackState{3, false, {}}, nullptr}, {0x100, 1, StackState{1, true, {}}, nullptr}};
}

struct StackDetails {
    InventoryStacks stacks = TwoStacks();
    int engineCalls = 0;
    bool lastLocked = false;
    float lastScale = -1.0f;

    StackDetailBackend Backend()
    {
        return {
            [this](const DataValue&) { return stacks; },
            [this](const DataValue&, const ItemInstance& instance) {
                ++engineCalls;
                return StackStatus{instance.stackIndex == 1, true, false, "Пистолет"};
            },
            [this](const DataValue&, const ItemInstance&, bool locked) {
                ++engineCalls;
                lastLocked = locked;
            },
            [this](const DataValue&, const ItemInstance&) {
                ++engineCalls;
                return AdjustedWeight{2.0f, 0.0f, true};
            },
            [this](const DataValue&, const ItemInstance&) {
                ++engineCalls;
                return TypedValues{{0x60A87, 18.0f}, {0x60A81, 5.0f}};
            },
            [this](const DataValue&, const ItemInstance&, float scale) {
                ++engineCalls;
                lastScale = scale;
                return TypedValues{};
            }};
    }
};

void StackDetailsValidateBeforeTheEngine()
{
    Channel channel;
    StackDetails details;
    StackDetailRoutes routes(channel, details.Backend());
    const auto equipped = Descriptor(details.stacks[1]);

    const auto status = Value(channel, "inventory.stack_status", equipped);
    Require(status.at("equipped") == true && status.at("equipStateLocked") == true && status.at("temporary") == false,
        "Stack status flags are reported");
    Require(status.at("displayName") == "Пистолет", "Unicode display names survive the round trip");

    auto lock = equipped;
    lock["locked"] = true;
    Require(Value(channel, "inventory.set_stack_equip_locked", lock) == true && details.lastLocked, "The lock is forwarded");
    lock["locked"] = "yes";
    Require(Contains(Failure(channel, "inventory.set_stack_equip_locked", lock), "boolean"), "locked must be a boolean");
    lock.erase("locked");
    Require(Contains(Failure(channel, "inventory.set_stack_equip_locked", lock), "required"), "locked is required");

    const auto weight = Value(channel, "inventory.adjusted_item_weight", equipped);
    Require(weight.at("baseWeight").get<float>() == 2.0f && weight.at("weight").get<float>() == 0.0f
            && weight.at("wholeStack") == true,
        "Weights are reported");

    const auto damage = Value(channel, "inventory.item_damage_types", equipped);
    Require(damage.size() == 2 && damage[0].at("typeId") == 0x60A87 && damage[0].at("value").get<float>() == 18.0f,
        "Damage types are listed");

    Require(Value(channel, "inventory.item_resistances", equipped).empty() && details.lastScale == 1.0f,
        "The resistance scale defaults to 1");
    auto scaled = equipped;
    scaled["scale"] = 0.5;
    Value(channel, "inventory.item_resistances", scaled);
    Require(details.lastScale == 0.5f, "The resistance scale is forwarded");
    scaled["scale"] = -1;
    Require(Contains(Failure(channel, "inventory.item_resistances", scaled), "from 0 to 1000"), "A negative scale is rejected");
    scaled["scale"] = "big";
    Require(Contains(Failure(channel, "inventory.item_resistances", scaled), "number"), "The scale must be a number");

    const auto calls = details.engineCalls;
    for (const auto* method : {"inventory.stack_status", "inventory.adjusted_item_weight", "inventory.item_damage_types",
             "inventory.item_resistances"}) {
        Require(Contains(Failure(channel, method, Stale(details.stacks[1])), "Read the inventory again"), "Stale descriptors fail");
    }
    auto staleLock = Stale(details.stacks[1]);
    staleLock["locked"] = false;
    Require(Contains(Failure(channel, "inventory.set_stack_equip_locked", staleLock), "Read the inventory again"),
        "Stale lock requests fail");
    Require(details.engineCalls == calls, "Rejected calls never reach the engine");
}

struct List {
    InventoryStacks stacks = TwoStacks();
    ListEntry entry;
    bool hasList = true;
    int adds = 0;
    int removes = 0;
    int stackRemoves = 0;
    int clears = 0;
    std::int32_t lastCount = 0;
    std::uint32_t lastSource = 0;
    float lastHealth = -1.0f;

    ListBackend Backend()
    {
        return {
            [this](const DataValue& arguments) {
                Require(arguments.at("itemFormId") == 0x100, "The item argument is forwarded");
                return entry;
            },
            [this](const DataValue&) { return stacks; },
            [this](const DataValue&) { return stacks; },
            [this](const DataValue&, std::int32_t count) {
                ++adds;
                lastCount = count;
            },
            [this](const DataValue&, std::int32_t count) {
                ++removes;
                lastCount = count;
            },
            [this](const DataValue&, const ItemInstance& instance, std::int32_t count) {
                Require(instance.stackIndex == 0, "The stack descriptor is forwarded");
                ++stackRemoves;
                lastCount = count;
            },
            [this](const DataValue&) { ++clears; },
            [this](const DataValue&, std::uint32_t sourceFormId) { lastSource = sourceFormId; },
            [this](const DataValue&) { return !hasList; },
            [this](const DataValue&) { return hasList; },
            [this](const DataValue&, float health) {
                lastHealth = health;
                return static_cast<std::uint32_t>(stacks.size());
            }};
    }
};

void ListEntriesAndStacksAreReported()
{
    Channel channel;
    List list;
    ListRoutes routes(channel, list.Backend());

    Require(Value(channel, "inventory.list_entry", OwnerItem()).at("index").is_null(), "A missing item has no index");
    list.entry = {2, 4, 4};
    const auto entry = Value(channel, "inventory.list_entry", OwnerItem());
    Require(entry.at("index") == 2 && entry.at("listCount") == 4 && entry.at("objectCount") == 4, "List entries are reported");
    Require(Contains(Failure(channel, "inventory.list_entry", Owner), "itemFormId"), "The item is required");

    const auto stacks = Value(channel, "inventory.item_stacks", OwnerItem());
    Require(stacks.size() == 2 && stacks[1].at("stackIndex") == 1 && stacks[1].at("equipped") == true,
        "Item stacks use the stack wire format");
    Require(stacks[0].at("fingerprint") == Fingerprint(list.stacks[0].state), "Item stacks carry descriptors");
}

void ListMutationsAreValidated()
{
    Channel channel;
    List list;
    ListRoutes routes(channel, list.Backend());
    auto request = OwnerItem();

    request["count"] = 5;
    Require(Value(channel, "inventory.list_add_item", request) == true && list.adds == 1 && list.lastCount == 5,
        "Adds are forwarded");
    request["count"] = 0;
    Require(Contains(Failure(channel, "inventory.list_add_item", request), "positive"), "Adds need a positive count");

    request["count"] = 3;
    Require(Value(channel, "inventory.list_remove_item", request) == true && list.removes == 1, "The first stack can be emptied");
    request["count"] = 4;
    Require(Contains(Failure(channel, "inventory.list_remove_item", request), "exceeds"), "Removal stays within the first stack");
    auto missing = request;
    missing["itemFormId"] = 0x200;
    missing["count"] = 1;
    Require(Contains(Failure(channel, "inventory.list_remove_item", missing), "does not hold"), "Missing items are rejected");

    auto fromStack = Descriptor(list.stacks[0]);
    fromStack["count"] = 2;
    Require(Value(channel, "inventory.list_remove_stack", fromStack) == true && list.stackRemoves == 1 && list.lastCount == 2,
        "Stack removal is forwarded");
    auto equipped = Descriptor(list.stacks[1]);
    equipped["count"] = 1;
    Require(Contains(Failure(channel, "inventory.list_remove_stack", equipped), "equipped"), "Equipped stacks are left alone");
    list.stacks[0].state.equipped = true;
    request["count"] = 1;
    Require(Contains(Failure(channel, "inventory.list_remove_item", request), "equipped"), "An equipped first stack is left alone");
    auto stale = Stale(list.stacks[0]);
    stale["count"] = 1;
    Require(Contains(Failure(channel, "inventory.list_remove_stack", stale), "Read the inventory again"), "Stale stacks fail");
    Require(list.removes == 1 && list.stackRemoves == 1, "Rejected removals never reach the engine");

    Require(Value(channel, "inventory.list_clear", Owner) == true && list.clears == 1, "Clear is forwarded");
    auto fill = Owner;
    Require(Contains(Failure(channel, "inventory.list_fill", fill), "sourceFormId"), "Fill needs a source");
    fill["sourceFormId"] = 0x300;
    Require(Value(channel, "inventory.list_fill", fill) == true && list.lastSource == 0x300, "The source is forwarded");

    Require(Value(channel, "inventory.list_create", Owner) == false && Value(channel, "inventory.list_destroy", Owner) == true,
        "Create and destroy report an existing list");
    list.hasList = false;
    Require(Value(channel, "inventory.list_create", Owner) == true && Value(channel, "inventory.list_destroy", Owner) == false,
        "Create and destroy report a missing list");

    auto health = OwnerItem();
    health["health"] = 0.75;
    Require(Value(channel, "inventory.set_all_item_health", health) == 2 && list.lastHealth == 0.75f,
        "Health writes report the stacks written");
    health["health"] = 2;
    Require(Contains(Failure(channel, "inventory.set_all_item_health", health), "from 0 to 1"), "Health is a fraction");
}

struct Handles {
    std::optional<std::uint32_t> found;
    std::optional<HandleItem> item;
    std::uint32_t lastHandle = 0;
    bool mergeResult = true;

    HandleBackend Backend()
    {
        return {
            [this](const DataValue&) { return found; },
            [this](std::uint32_t handle) {
                lastHandle = handle;
                return item;
            },
            [this](std::uint32_t handle) {
                lastHandle = handle;
                return mergeResult;
            }};
    }
};

void HandlesAreValidatedAndReported()
{
    Channel channel;
    Handles handles;
    HandleRoutes routes(channel, handles.Backend());

    Require(Value(channel, "inventory.find_handle", OwnerItem()).is_null(), "Unknown items have no handle");
    handles.found = 0xFFFFFFFF;
    Require(Value(channel, "inventory.find_handle", OwnerItem()) == 0xFFFFFFFFU, "Handles use the full 32 bits");

    Require(Value(channel, "inventory.handle_item", {{"handle", 42}}).is_null() && handles.lastHandle == 42,
        "Unknown handles report null");
    handles.item = HandleItem{10, 0x100, 4, 2};
    const auto item = Value(channel, "inventory.handle_item", {{"handle", 42}});
    Require(item.at("ownerFormId") == 10 && item.at("itemFormId") == 0x100 && item.at("count") == 4 && item.at("stackCount") == 2,
        "Handle items are reported");

    Require(Value(channel, "inventory.merge_handle_stacks", {{"handle", 7}}) == true && handles.lastHandle == 7, "Merges are forwarded");
    Require(Contains(Failure(channel, "inventory.merge_handle_stacks", DataValue::object()), "required"), "A handle is required");
    Require(Contains(Failure(channel, "inventory.handle_item", {{"handle", -1}}), "unsigned"), "Negative handles are rejected");
    Require(Contains(Failure(channel, "inventory.handle_item", {{"handle", 0x1'0000'0000}}), "out of range"),
        "Handles beyond 32 bits are rejected");
}

void ContainerEditsAreValidated()
{
    Channel channel;
    bool gameThread = true;
    Session session([&gameThread] { return gameThread; });
    session.Ready(true);
    ContainerEntry lastEntry;
    ContainerEntries lastEntries;
    std::uint32_t lastRemoved = 0;
    std::uint32_t lastContainer = 0;
    ContainerEditRoutes routes(channel, session,
        {[&](std::uint32_t container, const ContainerEntry& entry) {
             lastContainer = container;
             lastEntry = entry;
             return true;
         },
            [&](std::uint32_t container, const ContainerEntries& entries) {
                lastContainer = container;
                lastEntries = entries;
            },
            [&](std::uint32_t container, std::uint32_t item) {
                lastContainer = container;
                lastRemoved = item;
                return false;
            }});
    const auto current = static_cast<std::int64_t>(session.Require());

    DataValue add{{"formId", 20}, {"session", current}, {"itemFormId", 0x100}, {"count", 3}};
    Require(Value(channel, "inventory.add_container_entry", add) == true && lastContainer == 20 && lastEntry.count == 3,
        "Single entries are forwarded");
    add["count"] = -3;
    Require(Contains(Failure(channel, "inventory.add_container_entry", add), "unsigned"), "Counts must be positive");

    DataValue many{{"formId", 20}, {"session", current},
        {"entries", DataValue::array({{{"itemFormId", 0x100}, {"count", 1}}, {{"itemFormId", 0x200}, {"count", 2}}})}};
    Require(Value(channel, "inventory.add_container_entries", many) == true && lastEntries.size() == 2
            && lastEntries[1].itemFormId == 0x200,
        "Entry lists are forwarded");
    many["entries"][1]["itemFormId"] = 0x100;
    Require(Contains(Failure(channel, "inventory.add_container_entries", many), "once"), "Duplicate items are rejected");
    many["entries"] = DataValue::array();
    Require(Contains(Failure(channel, "inventory.add_container_entries", many), "1 to 256"), "Empty lists are rejected");
    many["entries"] = DataValue::array();
    for (std::uint32_t index = 1; index <= MaxContainerEntriesPerCall + 1; ++index) {
        many["entries"].push_back({{"itemFormId", index}, {"count", 1}});
    }
    Require(Contains(Failure(channel, "inventory.add_container_entries", many), "1 to 256"), "Oversized lists are rejected");

    DataValue remove{{"formId", 20}, {"session", current}, {"itemFormId", 0x100}};
    Require(Value(channel, "inventory.remove_container_entry", remove) == false && lastRemoved == 0x100, "Removal is forwarded");
    remove["session"] = current + 1;
    Require(Contains(Failure(channel, "inventory.remove_container_entry", remove), "expired"), "Expired sessions are rejected");
    remove["session"] = current;
    gameThread = false;
    Require(Contains(Failure(channel, "inventory.remove_container_entry", remove), "game thread"), "Edits run on the game thread");
}

struct References {
    std::optional<std::uint32_t> lastSource;
    bool lastForceEquip = true;
    bool lastLocked = false;
    int removedWorn = 0;
    ContainerChange lastChange;

    ReferenceInventoryBackend Backend()
    {
        return {
            [this](const DataValue&, std::int32_t, std::optional<std::uint32_t> source) { lastSource = source; },
            [this](const DataValue&, std::int32_t, bool forceEquip) {
                lastForceEquip = forceEquip;
                return true;
            },
            [this](const DataValue&, bool locked) { lastLocked = locked; },
            [this](const DataValue&) { ++removedWorn; },
            [this](const DataValue&, const ContainerChange& change) { lastChange = change; },
            [](const DataValue&) { return 1.5f; },
            [](const DataValue&) { return true; }};
    }
};

void ReferenceInventoryArgumentsAreForwarded()
{
    Channel channel;
    References references;
    ReferenceInventoryRoutes routes(channel, references.Backend());
    auto request = OwnerItem();
    request["count"] = 2;

    Require(Value(channel, "inventory.add_inventory_item", request) == true && !references.lastSource, "The source is optional");
    request["sourceFormId"] = 11;
    Value(channel, "inventory.add_inventory_item", request);
    Require(references.lastSource == 11U, "The source is forwarded");

    Require(Value(channel, "inventory.add_worn_item", request) == true && !references.lastForceEquip, "forceEquip defaults to false");
    request["forceEquip"] = true;
    Value(channel, "inventory.add_worn_item", request);
    Require(references.lastForceEquip, "forceEquip is forwarded");

    auto lock = OwnerItem();
    Require(Contains(Failure(channel, "inventory.set_equip_locked", lock), "required"), "locked is required");
    lock["locked"] = true;
    Require(Value(channel, "inventory.set_equip_locked", lock) == true && references.lastLocked, "The lock is forwarded");

    Require(Value(channel, "inventory.remove_all_worn", Owner) == true && references.removedWorn == 1, "Worn removal is forwarded");
    Require(Value(channel, "inventory.weight_in_container", Owner).get<float>() == 1.5f, "The weight is reported");
    Require(Value(channel, "inventory.has_container", Owner) == true, "Containers are reported");

    DataValue change{{"session", 7}, {"itemFormId", 0x100}, {"count", 1}};
    Require(Contains(Failure(channel, "inventory.send_container_changed", change), "old container"), "A container is required");
    change["oldContainerFormId"] = 10;
    change["newContainerFormId"] = 10;
    Require(Contains(Failure(channel, "inventory.send_container_changed", change), "differ"), "The containers must differ");
    change["newContainerFormId"] = nullptr;
    Require(Value(channel, "inventory.send_container_changed", change) == true && references.lastChange.oldContainerFormId == 10U
            && !references.lastChange.newContainerFormId,
        "Items can leave to the world");
    change.erase("session");
    Require(Contains(Failure(channel, "inventory.send_container_changed", change), "session"), "The session is required");
}

void ArmorSlotsRequireTheSession()
{
    Channel channel;
    Session session([] { return true; });
    session.Ready(true);
    std::uint32_t first = 0;
    std::uint32_t second = 0;
    ArmorSlotRoutes routes(channel, session, {[&](std::uint32_t armor, std::uint32_t other) {
        first = armor;
        second = other;
        return true;
    }});
    const auto current = static_cast<std::int64_t>(session.Require());

    Require(Value(channel, "inventory.armor_slots_overlap", {{"formId", 1}, {"otherFormId", 2}, {"session", current}}) == true
            && first == 1 && second == 2,
        "Both armors are forwarded");
    Require(Contains(Failure(channel, "inventory.armor_slots_overlap", {{"formId", 1}, {"session", current}}), "otherFormId"),
        "The second armor is required");
}

void BooleanAndOptionalArguments()
{
    Require(ReadBoolean(DataValue::object(), "flag", true), "Missing flags use the fallback");
    Require(!ReadBoolean({{"flag", nullptr}}, "flag", false), "Null flags use the fallback");
    Require(ReadBoolean({{"flag", true}}, "flag"), "Present flags are read");
    Require(!ReadOptionalFormId({{"formId", nullptr}}, "formId"), "Null form IDs are absent");
    Require(ReadOptionalFormId({{"formId", 5}}, "formId") == 5U, "Present form IDs are read");
    bool rejected = false;
    try {
        ReadOptionalFormId({{"formId", 0}}, "formId");
    } catch (const std::invalid_argument&) {
        rejected = true;
    }
    Require(rejected, "A present form ID must be nonzero");
}

void Lifetime()
{
    Channel channel;
    Session session([] { return true; });
    Require(RejectsIncomplete<StackDetailRoutes>(channel, StackDetailBackend{}), "An incomplete stack backend registers nothing");
    Require(RejectsIncomplete<ListRoutes>(channel, ListBackend{}), "An incomplete list backend registers nothing");
    Require(RejectsIncomplete<HandleRoutes>(channel, HandleBackend{}), "An incomplete handle backend registers nothing");
    Require(RejectsIncomplete<ReferenceInventoryRoutes>(channel, ReferenceInventoryBackend{}),
        "An incomplete reference backend registers nothing");
    Require(RejectsIncomplete<ContainerEditRoutes>(channel, session, ContainerEditBackend{}),
        "An incomplete container edit backend registers nothing");
    Require(RejectsIncomplete<ArmorSlotRoutes>(channel, session, ArmorSlotBackend{}), "An incomplete armor backend registers nothing");
    {
        StackDetails details;
        List list;
        Handles handles;
        References references;
        StackDetailRoutes stackRoutes(channel, details.Backend());
        ListRoutes listRoutes(channel, list.Backend());
        HandleRoutes handleRoutes(channel, handles.Backend());
        ReferenceInventoryRoutes referenceRoutes(channel, references.Backend());
        ContainerEditRoutes editRoutes(channel, session,
            {[](std::uint32_t, const ContainerEntry&) { return true; }, [](std::uint32_t, const ContainerEntries&) {},
                [](std::uint32_t, std::uint32_t) { return true; }});
        ArmorSlotRoutes armorRoutes(channel, session, {[](std::uint32_t, std::uint32_t) { return false; }});
        Require(channel.RegisteredMethods().size() == 29, "Inventory API routes are registered");
    }
    Require(channel.RegisteredMethods().empty(), "Routes are removed on destruction");
}

}

int main()
{
    try {
        StackDetailsValidateBeforeTheEngine();
        ListEntriesAndStacksAreReported();
        ListMutationsAreValidated();
        HandlesAreValidatedAndReported();
        ContainerEditsAreValidated();
        ReferenceInventoryArgumentsAreForwarded();
        ArmorSlotsRequireTheSession();
        BooleanAndOptionalArguments();
        Lifetime();
        std::cout << "Inventory API tests passed.\n";
        return 0;
    } catch (const std::exception& exception) {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
