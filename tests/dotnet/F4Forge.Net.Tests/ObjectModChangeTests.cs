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

public sealed partial class ObjectModChangeTests : IDisposable
{
    private const ulong LargeFingerprint = 0xFEDC_BA98_7654_3210;

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void AttachAndRemoveSendTheStackAndModAndReturnTheResultingStack()
    {
        var channel = new NativeChannel(Create());
        var item = Item(channel);
        var mod = Mod(channel, 7);
        using var attach = channel.Register<JsonElement, ObjectModChange>("inventory.attach_item_mod", arguments =>
        {
            AssertTarget(arguments);
            Assert.Equal(3, arguments.GetProperty("attachIndex").GetInt32());
            return new ObjectModChange(true, 1, 42);
        });
        using var remove = channel.Register<JsonElement, ObjectModChange>("inventory.remove_item_mod", arguments =>
        {
            AssertTarget(arguments);
            Assert.Equal(JsonValueKind.Null, arguments.GetProperty("attachIndex").ValueKind);
            return new ObjectModChange(false, null, null);
        });

        var attached = channel.Execute(new AttachObjectMod(item, mod, 3));
        var removed = channel.Execute(new RemoveObjectMod(item, mod));

        Assert.Equal(item with { StackIndex = 1, Fingerprint = 42 }, attached.Instance(item));
        Assert.False(removed.Success);
        Assert.Null(removed.Instance(item));
    }

    [Fact]
    public void CanAttachReturnsTheReason()
    {
        var channel = new NativeChannel(Create());
        using var check = channel.Register<JsonElement, ObjectModAttachCheck>("inventory.can_attach_item_mod", arguments =>
        {
            AssertTarget(arguments);
            return new ObjectModAttachCheck(false, "The modification targets ARMO items, not WEAP.");
        });

        var result = channel.Query(new CanAttachObjectMod(Item(channel), Mod(channel, 7)));

        Assert.False(result.CanAttach);
        Assert.Contains("ARMO", result.Reason);
    }

    [Fact]
    public void ChangedItemsSurfaceAsMessageExceptions()
    {
        var channel = new NativeChannel(Create());
        using var attach = channel.Register<JsonElement, ObjectModChange>("inventory.attach_item_mod",
            _ => throw new InvalidOperationException("The inventory item changed. Read the inventory again."));

        var exception = Assert.Throws<MessageException>(() => channel.Execute(new AttachObjectMod(Item(channel), Mod(channel, 7))));
        Assert.Equal("The inventory item changed. Read the inventory again.", exception.Message);
    }

    [Fact]
    public void InvalidChangesAreRejectedBeforeDispatch()
    {
        var channel = new NativeChannel(Create());
        var calls = 0;
        using var attach = channel.Register<JsonElement, ObjectModChange>("inventory.attach_item_mod", _ =>
        {
            ++calls;
            return new ObjectModChange(true, 0, 1);
        });
        using var check = channel.Register<JsonElement, ObjectModAttachCheck>("inventory.can_attach_item_mod", _ =>
        {
            ++calls;
            return new ObjectModAttachCheck(true, "");
        });
        var item = Item(channel);
        var foreignContext = new PluginContext(@"C:\plugins\Foreign", channel, channel, channel.Serializer);
        var foreignMod = new Form(foreignContext.Messages, Mod(channel, 7).Snapshot).As<ObjectMod>();

        Assert.Throws<ArgumentException>(() => channel.Execute(new AttachObjectMod(item, Mod(channel, 6))));
        Assert.Throws<ArgumentException>(() => channel.Execute(new AttachObjectMod(item, foreignMod)));
        Assert.Throws<ArgumentNullException>(() => channel.Execute(new AttachObjectMod(item, null!)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AttachObjectMod(item, Mod(channel, 7), -1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AttachObjectMod(item, Mod(channel, 7), 128)));
        Assert.Throws<ArgumentException>(() => channel.Query(new CanAttachObjectMod(item, Mod(channel, 6))));
        Assert.Equal(0, calls);
    }

    private static InventoryItemInstance Item(IMessageChannel channel)
    {
        var owner = new Form(channel, new FormSnapshot(10, 7, "ACHR", "", "", true, true, false)).As<Reference>();
        return new InventoryItemInstance(owner, 0x100, 0, LargeFingerprint);
    }

    private static ObjectMod Mod(IMessageChannel channel, ulong session) =>
        new Form(channel, new FormSnapshot(0x40, session, "OMOD", "Глушитель ✓", "", false, false, false)).As<ObjectMod>();

    private static void AssertTarget(JsonElement arguments)
    {
        Assert.Equal(10U, arguments.GetProperty("formId").GetUInt32());
        Assert.Equal(7UL, arguments.GetProperty("session").GetUInt64());
        Assert.Equal(0x100U, arguments.GetProperty("itemFormId").GetUInt32());
        Assert.Equal(0U, arguments.GetProperty("stackIndex").GetUInt32());
        Assert.Equal(LargeFingerprint, arguments.GetProperty("fingerprint").GetUInt64());
        Assert.Equal(0x40U, arguments.GetProperty("modFormId").GetUInt32());
        Assert.Equal(7UL, arguments.GetProperty("modSession").GetUInt64());
    }

    public void Dispose() => Destroy();
}
