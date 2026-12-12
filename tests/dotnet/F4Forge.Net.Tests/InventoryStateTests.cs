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

public sealed partial class InventoryStateTests : IDisposable
{
    private const ulong LargeFingerprint = 0xFEDC_BA98_7654_3210;

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void OwnerOperationsSendScopedIdsAndReturnResults()
    {
        var channel = new NativeChannel(Create());
        var (owner, item) = OwnerAndItem(channel);
        using var totals = channel.Register<JsonElement, InventoryItemTotals>("inventory.item_totals", arguments =>
        {
            AssertTarget(arguments);
            return new InventoryItemTotals(5, 2, 1.5f, 1);
        });
        using var gold = channel.Register<JsonElement, long>("inventory.gold_amount", arguments =>
        {
            AssertOwner(arguments);
            return 5_000_000_000;
        });
        using var merge = channel.Register<JsonElement, bool>("inventory.merge_stacks", arguments =>
        {
            AssertTarget(arguments);
            return false;
        });
        using var reset = channel.Register<JsonElement, bool>("inventory.reset", arguments =>
        {
            AssertOwner(arguments);
            Assert.True(arguments.GetProperty("leveledOnly").GetBoolean());
            return true;
        });

        Assert.Equal(new InventoryItemTotals(5, 2, 1.5f, 1), channel.Query(new GetInventoryItemTotals(owner, item)));
        Assert.Equal(5_000_000_000, channel.Query(new GetGoldAmount(owner)));
        Assert.False(channel.Execute(new MergeInventoryStacks(owner, item)));
        Assert.True(channel.Execute(new ResetInventory(owner, LeveledOnly: true)));
    }

    [Fact]
    public void ContainerEntriesAndItemHealthSendTheirArguments()
    {
        var channel = new NativeChannel(Create());
        var (owner, _) = OwnerAndItem(channel);
        using var entries = channel.Register<JsonElement, ContainerEntry[]>("inventory.container_entries", arguments =>
        {
            AssertOwner(arguments);
            return [new ContainerEntry(0x100, 3), new ContainerEntry(0x200, -1)];
        });
        using var health = channel.Register<JsonElement, bool>("inventory.set_item_health", arguments =>
        {
            AssertOwner(arguments);
            Assert.Equal(0x100U, arguments.GetProperty("itemFormId").GetUInt32());
            Assert.Equal(1U, arguments.GetProperty("stackIndex").GetUInt32());
            Assert.Equal(LargeFingerprint, arguments.GetProperty("fingerprint").GetUInt64());
            Assert.Equal(0.25f, arguments.GetProperty("health").GetSingle());
            return true;
        });

        Assert.Equal([new ContainerEntry(0x100, 3), new ContainerEntry(0x200, -1)], channel.Query(new GetContainerEntries(owner)));
        Assert.True(channel.Execute(new SetItemHealth(new InventoryItemInstance(owner, 0x100, 1, LargeFingerprint), 0.25f)));
    }

    [Fact]
    public void InvalidOperationsAreRejectedBeforeDispatch()
    {
        var channel = new NativeChannel(Create());
        var calls = 0;
        using var gold = channel.Register<JsonElement, long>("inventory.gold_amount", _ => ++calls);
        using var health = channel.Register<JsonElement, bool>("inventory.set_item_health", _ => ++calls > 0);
        var (owner, item) = OwnerAndItem(channel);
        var foreignContext = new PluginContext(@"C:\plugins\Foreign", channel, channel, channel.Serializer);
        var foreignOwner = new Form(foreignContext.Messages, owner.Snapshot).As<Reference>();
        var otherOwner = new Form(channel, owner.Snapshot with { FormId = 11 }).As<Reference>();
        var expiredItem = new Form(channel, item.Snapshot with { Session = 6 });
        var stack = new InventoryItemInstance(owner, 0x100, 1, LargeFingerprint);

        Assert.Throws<ArgumentException>(() => channel.Query(new GetGoldAmount(foreignOwner)));
        Assert.Throws<ArgumentException>(() => channel.Query(new GetGoldAmount(owner) with { Owner = otherOwner }));
        Assert.Throws<ArgumentException>(() => channel.Execute(new ResetInventory(foreignOwner)));
        Assert.Throws<ArgumentException>(() => channel.Query(new GetInventoryItemTotals(owner, expiredItem)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new MergeInventoryStacks(foreignOwner, item)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new SetItemHealth(stack, 1.5f)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new SetItemHealth(stack, -0.1f)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new SetItemHealth(stack, float.NaN)));
        Assert.Equal(0, calls);
    }

    [Fact]
    public void ChangedStacksSurfaceAsMessageExceptions()
    {
        var channel = new NativeChannel(Create());
        var (owner, _) = OwnerAndItem(channel);
        using var health = channel.Register<JsonElement, bool>("inventory.set_item_health",
            _ => throw new InvalidOperationException("The inventory item changed. Read the inventory again."));

        var exception = Assert.Throws<MessageException>(() =>
            channel.Execute(new SetItemHealth(new InventoryItemInstance(owner, 0x100, 1, LargeFingerprint), 0.5f)));
        Assert.Equal("The inventory item changed. Read the inventory again.", exception.Message);
    }

    private static (Reference Owner, Form Item) OwnerAndItem(IMessageChannel channel)
    {
        var owner = new Form(channel, new FormSnapshot(10, 7, "REFR", "Ящик", "", true, false, false)).As<Reference>();
        var item = new Form(channel, new FormSnapshot(15, 7, "MISC", "", "", false, false, false));
        return (owner, item);
    }

    private static void AssertOwner(JsonElement arguments)
    {
        Assert.Equal(10U, arguments.GetProperty("formId").GetUInt32());
        Assert.Equal(7UL, arguments.GetProperty("session").GetUInt64());
    }

    private static void AssertTarget(JsonElement arguments)
    {
        AssertOwner(arguments);
        Assert.Equal(15U, arguments.GetProperty("itemFormId").GetUInt32());
    }

    public void Dispose() => Destroy();
}
