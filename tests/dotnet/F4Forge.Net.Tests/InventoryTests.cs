using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Interop;
using F4Forge.Net.Inventory.Commands;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class InventoryTests : IDisposable
{
    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void InventoryOperationsSendScopedIdsAndDistinguishEmptyFromUnreadable()
    {
        var channel = new NativeChannel(Create());
        var owner = new Form(channel, new FormSnapshot(10, 7, "REFR", "", "", true, false, false)).As<Reference>();
        var item = new Form(channel, new FormSnapshot(15, 7, "MISC", "", "", false, false, false));
        uint? count = 0;
        using var read = channel.Register<JsonElement, uint?>("inventory.item_count", arguments =>
        {
            AssertTarget(arguments);
            return count;
        });
        using var add = channel.Register<JsonElement, bool>("inventory.add_item", arguments =>
        {
            AssertTarget(arguments);
            var added = arguments.GetProperty("count").GetUInt32();
            Assert.Equal(5U, added);
            count += added;
            return true;
        });

        var query = new GetItemCount(owner, item);
        Assert.Equal(0U, channel.Query(query));
        Assert.True(channel.Execute(new AddItem(owner, item, 5)));
        Assert.Equal(5U, channel.Query(query));
        count = null;
        Assert.Null(channel.Query(query));
    }

    [Fact]
    public void InventoryOperationsRejectInvalidAmountsAndUnrelatedFormsBeforeDispatch()
    {
        var channel = new NativeChannel(Create());
        var owner = new Form(channel, new FormSnapshot(10, 7, "REFR", "", "", true, false, false)).As<Reference>();
        var snapshot = new FormSnapshot(15, 7, "MISC", "", "", false, false, false);
        var item = new Form(channel, snapshot);
        var expired = new Form(channel, snapshot with { Session = 6 });
        var foreignContext = new PluginContext(@"C:\plugins\Foreign", channel, channel, channel.Serializer);
        var foreign = new Form(foreignContext.Messages, snapshot);

        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AddItem(owner, item, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AddItem(owner, item, -1)));
        Assert.Throws<ArgumentException>(() => channel.Query(new GetItemCount(owner, expired)));
        Assert.Throws<ArgumentException>(() => channel.Execute(new AddItem(owner, foreign, 5)));
    }

    private static void AssertTarget(JsonElement arguments)
    {
        Assert.Equal(10U, arguments.GetProperty("formId").GetUInt32());
        Assert.Equal(7UL, arguments.GetProperty("session").GetUInt64());
        Assert.Equal(15U, arguments.GetProperty("itemFormId").GetUInt32());
    }

    public void Dispose() => Destroy();
}
