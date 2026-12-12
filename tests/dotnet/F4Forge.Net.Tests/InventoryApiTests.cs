using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Interop;
using F4Forge.Net.Inventory;
using F4Forge.Net.Inventory.Commands;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class InventoryApiTests : IDisposable
{
    private const ulong LargeFingerprint = 0xFEDC_BA98_7654_3210;

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void StackDetailOperationsSendTheDescriptor()
    {
        var channel = new NativeChannel(Create());
        var stack = Stack(channel);
        using var status = channel.Register<JsonElement, InventoryStackStatus>("inventory.stack_status", arguments =>
        {
            AssertDescriptor(arguments);
            return new InventoryStackStatus(true, true, false, "Пистолет");
        });
        using var locked = channel.Register<JsonElement, bool>("inventory.set_stack_equip_locked", arguments =>
        {
            AssertDescriptor(arguments);
            return arguments.GetProperty("locked").GetBoolean();
        });
        using var weight = channel.Register<JsonElement, AdjustedItemWeight>("inventory.adjusted_item_weight", arguments =>
        {
            AssertDescriptor(arguments);
            return new AdjustedItemWeight(2, 0, true);
        });
        using var damage = channel.Register<JsonElement, ItemTypeValue[]>("inventory.item_damage_types", arguments =>
        {
            AssertDescriptor(arguments);
            return [new ItemTypeValue(0x60A87, 18)];
        });
        using var resistances = channel.Register<JsonElement, ItemTypeValue[]>("inventory.item_resistances", arguments =>
        {
            AssertDescriptor(arguments);
            Assert.Equal(0.5f, arguments.GetProperty("scale").GetSingle());
            return [];
        });

        Assert.Equal(new InventoryStackStatus(true, true, false, "Пистолет"), channel.Query(new GetInventoryStackStatus(stack)));
        Assert.True(channel.Execute(new SetStackEquipLocked(stack, Locked: true)));
        Assert.Equal(new AdjustedItemWeight(2, 0, true), channel.Query(new GetAdjustedItemWeight(stack)));
        Assert.Equal([new ItemTypeValue(0x60A87, 18)], channel.Query(new GetItemDamageTypes(stack)));
        Assert.Empty(channel.Query(new GetItemResistances(stack, 0.5f)));
    }

    [Fact]
    public void ListOperationsSendTheirArguments()
    {
        var channel = new NativeChannel(Create());
        var (owner, item) = OwnerAndItem(channel);
        var source = new Form(channel, new FormSnapshot(30, 7, "CONT", "", "", false, false, false));
        var snapshot = new InventoryItemSnapshot(15, 1, 3, false, [], LargeFingerprint, "Стимулятор", false, 50, 0.1f, null);
        using var entry = channel.Register<JsonElement, InventoryListEntry>("inventory.list_entry", arguments =>
        {
            AssertTarget(arguments);
            return new InventoryListEntry(null, 0, 0);
        });
        using var stacks = channel.Register<JsonElement, InventoryItemSnapshot[]>("inventory.item_stacks", arguments =>
        {
            AssertTarget(arguments);
            return [snapshot];
        });
        using var add = channel.Register<JsonElement, bool>("inventory.list_add_item", arguments =>
        {
            AssertTarget(arguments);
            return arguments.GetProperty("count").GetInt32() == 4;
        });
        using var remove = channel.Register<JsonElement, bool>("inventory.list_remove_item", arguments =>
        {
            AssertTarget(arguments);
            return arguments.GetProperty("count").GetInt32() == 2;
        });
        using var removeStack = channel.Register<JsonElement, bool>("inventory.list_remove_stack", arguments =>
        {
            AssertDescriptor(arguments);
            return arguments.GetProperty("count").GetInt32() == 1;
        });
        using var clear = channel.Register<JsonElement, bool>("inventory.list_clear", arguments => IsOwner(arguments));
        using var fill = channel.Register<JsonElement, bool>("inventory.list_fill", arguments =>
            IsOwner(arguments) && arguments.GetProperty("sourceFormId").GetUInt32() == 30);
        using var create = channel.Register<JsonElement, bool>("inventory.list_create", arguments => IsOwner(arguments));
        using var destroy = channel.Register<JsonElement, bool>("inventory.list_destroy", arguments => !IsOwner(arguments));
        using var health = channel.Register<JsonElement, uint>("inventory.set_all_item_health", arguments =>
        {
            AssertTarget(arguments);
            Assert.Equal(0.25f, arguments.GetProperty("health").GetSingle());
            return 3;
        });

        Assert.Equal(new InventoryListEntry(null, 0, 0), channel.Query(new GetInventoryListEntry(owner, item)));
        var returned = Assert.Single(channel.Query(new GetInventoryItemStacks(owner, item)));
        Assert.Equal(snapshot with { Mods = returned.Mods }, returned);
        Assert.Equal(InventoryItemInstance.Of(owner, snapshot), InventoryItemInstance.Of(owner, returned));
        Assert.True(channel.Execute(new AddInventoryListItem(owner, item, 4)));
        Assert.True(channel.Execute(new RemoveInventoryListItem(owner, item, 2)));
        Assert.True(channel.Execute(new RemoveInventoryListStack(Stack(channel, owner), 1)));
        Assert.True(channel.Execute(new ClearInventoryList(owner)));
        Assert.True(channel.Execute(new FillInventoryList(owner, source)));
        Assert.True(channel.Execute(new CreateInventoryList(owner)));
        Assert.False(channel.Execute(new DestroyInventoryList(owner)));
        Assert.Equal(3U, channel.Execute(new SetInventoryItemHealth(owner, item, 0.25f)));
    }

    [Fact]
    public void HandleOperationsSendTheHandle()
    {
        var channel = new NativeChannel(Create());
        var (owner, item) = OwnerAndItem(channel);
        using var find = channel.Register<JsonElement, uint?>("inventory.find_handle", arguments =>
        {
            AssertTarget(arguments);
            return uint.MaxValue;
        });
        using var describe = channel.Register<JsonElement, InventoryHandleItem?>("inventory.handle_item", arguments =>
            arguments.GetProperty("handle").GetUInt32() == uint.MaxValue ? new InventoryHandleItem(10, 15, 4, 2) : null);
        using var merge = channel.Register<JsonElement, bool>("inventory.merge_handle_stacks", arguments =>
            arguments.GetProperty("handle").GetUInt32() == 5);

        var handle = Assert.NotNull(channel.Query(new FindInventoryHandle(owner, item)));
        Assert.Equal(new InventoryHandleItem(10, 15, 4, 2), channel.Query(new GetInventoryHandleItem(handle)));
        Assert.Null(channel.Query(new GetInventoryHandleItem(1)));
        Assert.True(channel.Execute(new MergeInventoryHandleStacks(5)));
    }

    [Fact]
    public void ReferenceAndContainerOperationsSendTheirArguments()
    {
        var channel = new NativeChannel(Create());
        var (owner, item) = OwnerAndItem(channel);
        var other = new Form(channel, owner.Snapshot with { FormId = 11 }).As<Reference>();
        var container = new Form(channel, new FormSnapshot(30, 7, "CONT", "", "", false, false, false));
        var armor = new Form(channel, new FormSnapshot(40, 7, "ARMO", "", "", false, false, false));
        using var addInventory = channel.Register<JsonElement, bool>("inventory.add_inventory_item", arguments =>
        {
            AssertTarget(arguments);
            return arguments.GetProperty("sourceFormId").GetUInt32() == 11;
        });
        using var addWorn = channel.Register<JsonElement, bool>("inventory.add_worn_item", arguments =>
        {
            AssertTarget(arguments);
            return arguments.GetProperty("forceEquip").GetBoolean();
        });
        using var equipLocked = channel.Register<JsonElement, bool>("inventory.set_equip_locked", arguments =>
        {
            AssertTarget(arguments);
            return !arguments.GetProperty("locked").GetBoolean();
        });
        using var removeWorn = channel.Register<JsonElement, bool>("inventory.remove_all_worn", arguments => IsOwner(arguments));
        using var changed = channel.Register<JsonElement, bool>("inventory.send_container_changed", arguments =>
        {
            Assert.Equal(7UL, arguments.GetProperty("session").GetUInt64());
            Assert.Equal(15U, arguments.GetProperty("itemFormId").GetUInt32());
            Assert.Equal(JsonValueKind.Null, arguments.GetProperty("oldContainerFormId").ValueKind);
            return arguments.GetProperty("newContainerFormId").GetUInt32() == 10;
        });
        using var weight = channel.Register<JsonElement, float>("inventory.weight_in_container", _ => 1.5f);
        using var hasContainer = channel.Register<JsonElement, bool>("inventory.has_container", arguments => IsOwner(arguments));
        using var overlap = channel.Register<JsonElement, bool>("inventory.armor_slots_overlap", arguments =>
            arguments.GetProperty("formId").GetUInt32() == 40 && arguments.GetProperty("otherFormId").GetUInt32() == 40);
        using var addEntry = channel.Register<JsonElement, bool>("inventory.add_container_entry", arguments =>
            arguments.GetProperty("formId").GetUInt32() == 30 && arguments.GetProperty("count").GetInt32() == 2);
        using var addEntries = channel.Register<JsonElement, bool>("inventory.add_container_entries", arguments =>
            arguments.GetProperty("entries")[0].GetProperty("itemFormId").GetUInt32() == 15);
        using var removeEntry = channel.Register<JsonElement, bool>("inventory.remove_container_entry", arguments =>
            arguments.GetProperty("itemFormId").GetUInt32() == 15);

        Assert.True(channel.Execute(new AddInventoryItem(owner, item, 2, other)));
        Assert.True(channel.Execute(new AddWornItem(owner, item, 1, ForceEquip: true)));
        Assert.True(channel.Execute(new SetItemEquipLocked(owner, item, Locked: false)));
        Assert.True(channel.Execute(new RemoveAllWornObjects(owner)));
        Assert.True(channel.Execute(new SendContainerChanged(item, 1, null, owner)));
        Assert.Equal(1.5f, channel.Query(new GetWeightInContainer(owner)));
        Assert.True(channel.Query(new HasContainer(owner)));
        Assert.True(channel.Query(new DoArmorSlotsOverlap(armor, armor)));
        Assert.True(channel.Execute(new AddContainerEntry(container, item, 2)));
        Assert.True(channel.Execute(new AddContainerEntries(container, [new NewContainerEntry(item, 1)])));
        Assert.True(channel.Execute(new RemoveContainerEntry(container, item)));
    }

    [Fact]
    public void InvalidOperationsAreRejectedBeforeDispatch()
    {
        var channel = new NativeChannel(Create());
        var calls = 0;
        using var add = channel.Register<JsonElement, bool>("inventory.list_add_item", _ => ++calls > 0);
        var (owner, item) = OwnerAndItem(channel);
        var stack = Stack(channel, owner);
        var foreignContext = new PluginContext(@"C:\plugins\Foreign", channel, channel, channel.Serializer);
        var foreignOwner = new Form(foreignContext.Messages, owner.Snapshot).As<Reference>();
        var expiredOwner = new Form(channel, owner.Snapshot with { Session = 6 }).As<Reference>();
        var container = new Form(channel, new FormSnapshot(30, 7, "CONT", "", "", false, false, false));
        var expiredItem = new Form(channel, item.Snapshot with { Session = 6 });

        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AddInventoryListItem(owner, item, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new RemoveInventoryListItem(owner, item, -1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new RemoveInventoryListStack(stack, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new SetInventoryItemHealth(owner, item, 1.5f)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Query(new GetItemResistances(stack, float.NaN)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AddInventoryItem(owner, item, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AddWornItem(owner, item, 0)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new AddInventoryItem(owner, item, 1, foreignOwner)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new FillInventoryList(owner, expiredItem)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new ClearInventoryList(foreignOwner)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new SendContainerChanged(item, 1, null, null)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new SendContainerChanged(item, 1, owner, owner)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new SendContainerChanged(item, 1, expiredOwner, null)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new SendContainerChanged(item, 0, owner, null)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AddContainerEntry(container, item, 0)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new AddContainerEntry(container, expiredItem, 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AddContainerEntries(container, [])));
        Assert.Throws<ArgumentException>(() => channel.Execute(
            new AddContainerEntries(container, [new NewContainerEntry(item, 1), new NewContainerEntry(item, 2)])));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(
            new AddContainerEntries(container, [new NewContainerEntry(item, 0)])));
        Assert.Throws<ArgumentException>(() => channel.Execute(
            new AddContainerEntries(container, [new NewContainerEntry(expiredItem, 1)])));
        Assert.Equal(0, calls);
    }

    [Fact]
    public void EngineRefusalsSurfaceAsMessageExceptions()
    {
        var channel = new NativeChannel(Create());
        var (owner, _) = OwnerAndItem(channel);
        using var clear = channel.Register<JsonElement, bool>("inventory.list_clear",
            _ => throw new InvalidOperationException("Actor inventory lists cannot be cleared or destroyed; use ResetInventory instead."));

        var exception = Assert.Throws<MessageException>(() => channel.Execute(new ClearInventoryList(owner)));
        Assert.Contains("ResetInventory", exception.Message);
    }

    private static (Reference Owner, Form Item) OwnerAndItem(IMessageChannel channel)
    {
        var owner = new Form(channel, new FormSnapshot(10, 7, "REFR", "Ящик", "", true, false, false)).As<Reference>();
        var item = new Form(channel, new FormSnapshot(15, 7, "MISC", "", "", false, false, false));
        return (owner, item);
    }

    private static InventoryItemInstance Stack(IMessageChannel channel, Reference? owner = null) =>
        new(owner ?? OwnerAndItem(channel).Owner, 15, 1, LargeFingerprint);

    private static bool IsOwner(JsonElement arguments) =>
        arguments.GetProperty("formId").GetUInt32() == 10 && arguments.GetProperty("session").GetUInt64() == 7;

    private static void AssertTarget(JsonElement arguments)
    {
        Assert.True(IsOwner(arguments));
        Assert.Equal(15U, arguments.GetProperty("itemFormId").GetUInt32());
    }

    private static void AssertDescriptor(JsonElement arguments)
    {
        AssertTarget(arguments);
        Assert.Equal(1U, arguments.GetProperty("stackIndex").GetUInt32());
        Assert.Equal(LargeFingerprint, arguments.GetProperty("fingerprint").GetUInt64());
    }

    public void Dispose() => Destroy();
}
