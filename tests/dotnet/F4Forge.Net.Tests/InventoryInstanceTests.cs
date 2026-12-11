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

public sealed partial class InventoryInstanceTests : IDisposable
{
    private const ulong LargeFingerprint = 0xFEDC_BA98_7654_3210;

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void InventoryItemsAreReadInPagesWithModsAndUnicodeNames()
    {
        var channel = new NativeChannel(Create());
        var owner = Owner(channel);
        using var items = channel.Register<JsonElement, InventoryItemPage>("inventory.items", arguments =>
        {
            Assert.Equal(10U, arguments.GetProperty("formId").GetUInt32());
            Assert.Equal(7UL, arguments.GetProperty("session").GetUInt64());
            Assert.Equal(3, arguments.GetProperty("limit").GetInt32());
            return arguments.GetProperty("offset").GetInt32() == 0
                ? new InventoryItemPage([Stack(0, "Винтовка ✓"), Stack(1, "")], 2)
                : new InventoryItemPage([], null);
        });

        var first = channel.Query(new GetInventoryItems(owner, Limit: 3));
        var last = channel.Query(new GetInventoryItems(owner, first.NextOffset!.Value, 3));

        Assert.Equal("Винтовка ✓", first.Items[0].DisplayName);
        Assert.Equal(new ObjectModSlot(0x40, 1, 1, false), Assert.Single(first.Items[0].Mods));
        Assert.Equal(LargeFingerprint, first.Items[0].Fingerprint);
        Assert.Null(first.Items[1].HealthPercent);
        Assert.Empty(last.Items);
        Assert.Null(last.NextOffset);
    }

    [Fact]
    public void DescriptorOperationsSendTheStackIdentity()
    {
        var channel = new NativeChannel(Create());
        var owner = Owner(channel);
        var item = InventoryItemInstance.Of(owner, Stack(1, "Old"));
        var removed = 0;
        string? renamed = null;
        using var read = channel.Register<JsonElement, InventoryItemSnapshot>("inventory.item", arguments =>
        {
            AssertDescriptor(arguments);
            return Stack(1, "Old");
        });
        using var remove = channel.Register<JsonElement, bool>("inventory.remove_item", arguments =>
        {
            AssertDescriptor(arguments);
            removed += arguments.GetProperty("count").GetInt32();
            return true;
        });
        using var rename = channel.Register<JsonElement, bool>("inventory.set_item_name", arguments =>
        {
            AssertDescriptor(arguments);
            renamed = arguments.GetProperty("name").GetString();
            return true;
        });

        Assert.Equal(1U, channel.Query(new GetInventoryItem(item)).StackIndex);
        Assert.True(channel.Execute(new RemoveInventoryItem(item, 2)));
        Assert.True(channel.Execute(new SetItemDisplayName(item, "Новое имя Ω")));
        Assert.Equal(2, removed);
        Assert.Equal("Новое имя Ω", renamed);
    }

    [Fact]
    public void ChangedItemsSurfaceAsMessageExceptions()
    {
        var channel = new NativeChannel(Create());
        var item = InventoryItemInstance.Of(Owner(channel), Stack(0, ""));
        using var read = channel.Register<JsonElement, InventoryItemSnapshot>("inventory.item",
            _ => throw new InvalidOperationException("The inventory item changed. Read the inventory again."));

        var exception = Assert.Throws<MessageException>(() => channel.Query(new GetInventoryItem(item)));
        Assert.Equal("handler_failed", exception.Code);
        Assert.Equal("The inventory item changed. Read the inventory again.", exception.Message);
    }

    [Fact]
    public void InvalidOperationsAreRejectedBeforeDispatch()
    {
        var channel = new NativeChannel(Create());
        var calls = 0;
        using var items = channel.Register<JsonElement, InventoryItemPage>("inventory.items", _ =>
        {
            ++calls;
            return new InventoryItemPage([], null);
        });
        using var remove = channel.Register<JsonElement, bool>("inventory.remove_item", _ => ++calls > 0);
        using var rename = channel.Register<JsonElement, bool>("inventory.set_item_name", _ => ++calls > 0);
        var owner = Owner(channel);
        var otherOwner = new Form(channel, owner.Snapshot with { FormId = 11 }).As<Reference>();
        var item = InventoryItemInstance.Of(owner, Stack(0, ""));
        var foreignContext = new PluginContext(@"C:\plugins\Foreign", channel, channel, channel.Serializer);
        var foreignOwner = new Form(foreignContext.Messages, owner.Snapshot).As<Reference>();
        var expiredOwner = new Form(channel, owner.Snapshot with { Session = 0 }).As<Reference>();

        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Query(new GetInventoryItems(owner, -1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Query(new GetInventoryItems(owner, Limit: 0)));
        Assert.Throws<ArgumentException>(() => channel.Query(new GetInventoryItems(foreignOwner)));
        Assert.Throws<ArgumentException>(() => channel.Query(new GetInventoryItems(owner) with { Owner = otherOwner }));
        Assert.Throws<ArgumentException>(() => channel.Execute(new RemoveInventoryItem(item with { Owner = foreignOwner }, 1)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new RemoveInventoryItem(item with { Owner = expiredOwner }, 1)));
        Assert.Throws<ArgumentException>(
            () => channel.Execute(new RemoveInventoryItem(item, 1) with { Item = item with { Owner = otherOwner } }));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new RemoveInventoryItem(item, 0)));
        Assert.Throws<ArgumentNullException>(() => channel.Execute(new RemoveInventoryItem(null!, 1)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new SetItemDisplayName(item, "")));
        Assert.Throws<ArgumentException>(() => channel.Execute(new SetItemDisplayName(item, "a\0b")));
        Assert.Throws<ArgumentException>(
            () => channel.Execute(new SetItemDisplayName(item, new string('Ж', SetItemDisplayName.MaxNameBytes / 2 + 1))));
        Assert.Equal(0, calls);
    }

    private static Reference Owner(IMessageChannel channel) =>
        new Form(channel, new FormSnapshot(10, 7, "ACHR", "", "", true, true, false)).As<Reference>();

    private static InventoryItemSnapshot Stack(uint stackIndex, string name) =>
        new(0x100, stackIndex, 3, false, [new ObjectModSlot(0x40, 1, 1, false)], LargeFingerprint, name, false, 25, 1.5f,
            stackIndex == 0 ? 0.5f : null);

    private static void AssertDescriptor(JsonElement arguments)
    {
        Assert.Equal(10U, arguments.GetProperty("formId").GetUInt32());
        Assert.Equal(7UL, arguments.GetProperty("session").GetUInt64());
        Assert.Equal(0x100U, arguments.GetProperty("itemFormId").GetUInt32());
        Assert.Equal(1U, arguments.GetProperty("stackIndex").GetUInt32());
        Assert.Equal(LargeFingerprint, arguments.GetProperty("fingerprint").GetUInt64());
    }

    public void Dispose() => Destroy();
}
