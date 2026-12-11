using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Interop;
using F4Forge.Net.Inventory;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class EquipmentTests : IDisposable
{
    private const ulong LargeFingerprint = 0xFEDC_BA98_7654_3210;

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void EquipmentCommandsSendTheStackAndOptions()
    {
        var channel = new NativeChannel(Create());
        var item = Item(channel, isActor: true);
        using var equip = channel.Register<JsonElement, bool>("actors.equip_item", arguments =>
        {
            AssertDescriptor(arguments);
            Assert.Equal(2, arguments.GetProperty("count").GetInt32());
            Assert.True(arguments.GetProperty("playSounds").GetBoolean());
            return true;
        });
        using var unequip = channel.Register<JsonElement, bool>("actors.unequip_item", arguments =>
        {
            AssertDescriptor(arguments);
            Assert.False(arguments.GetProperty("playSounds").GetBoolean());
            return false;
        });
        using var drop = channel.Register<JsonElement, uint?>("actors.drop_item", arguments =>
        {
            AssertDescriptor(arguments);
            return arguments.GetProperty("count").GetInt32() == 1 ? 0x500U : null;
        });
        using var reset = channel.Register<JsonElement, bool>("actors.reset_3d", arguments =>
        {
            Assert.Equal(10U, arguments.GetProperty("formId").GetUInt32());
            Assert.True(arguments.GetProperty("reloadAll").GetBoolean());
            return true;
        });

        Assert.True(channel.Execute(new EquipItem(item, 2, PlaySounds: true)));
        Assert.False(channel.Execute(new UnequipItem(item)));
        Assert.Equal(0x500U, channel.Execute(new DropItem(item, 1)));
        Assert.Null(channel.Execute(new DropItem(item, 2)));
        Assert.True(channel.Execute(new ResetActor3D(item.Owner.As<Actor>(), ReloadAll: true)));
    }

    [Fact]
    public void ChangedOrUnequippedItemsSurfaceAsMessageExceptions()
    {
        var channel = new NativeChannel(Create());
        using var unequip = channel.Register<JsonElement, bool>("actors.unequip_item",
            _ => throw new InvalidOperationException("The item is not equipped."));

        var exception = Assert.Throws<MessageException>(() => channel.Execute(new UnequipItem(Item(channel, isActor: true))));
        Assert.Equal("The item is not equipped.", exception.Message);
    }

    [Fact]
    public void InvalidEquipmentCommandsAreRejectedBeforeDispatch()
    {
        var channel = new NativeChannel(Create());
        var calls = 0;
        using var equip = channel.Register<JsonElement, bool>("actors.equip_item", _ => ++calls > 0);
        using var drop = channel.Register<JsonElement, uint?>("actors.drop_item", _ => { ++calls; return null; });
        using var reset = channel.Register<JsonElement, bool>("actors.reset_3d", _ => ++calls > 0);
        var item = Item(channel, isActor: true);
        var container = Item(channel, isActor: false);
        var foreignContext = new PluginContext(@"C:\plugins\Foreign", channel, channel, channel.Serializer);
        var foreignActor = new Form(foreignContext.Messages, item.Owner.Snapshot).As<Actor>();
        var otherActor = new Form(channel, item.Owner.Snapshot with { FormId = 11 }).As<Actor>();

        Assert.Throws<ArgumentException>(() => channel.Execute(new EquipItem(container)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new DropItem(container, 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new EquipItem(item, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new DropItem(item, 0)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new EquipItem(item with { Owner = foreignActor })));
        Assert.Throws<ArgumentException>(() => channel.Execute(new ResetActor3D(foreignActor)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new ResetActor3D(item.Owner.As<Actor>()) with { Actor = otherActor }));
        Assert.Equal(0, calls);
    }

    private static InventoryItemInstance Item(IMessageChannel channel, bool isActor)
    {
        var owner = new Form(channel, new FormSnapshot(10, 7, isActor ? "ACHR" : "REFR", "Робот Ω", "", true, isActor, false))
            .As<Reference>();
        return new InventoryItemInstance(owner, 0x100, 1, LargeFingerprint);
    }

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
