using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Interop;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class ObjectModTests : IDisposable
{
    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void DescribeObjectModReadsCopiedFields()
    {
        var channel = new NativeChannel(Create());
        var mod = new Form(channel, new FormSnapshot(0x40, 9, "OMOD", "Ствол ✓", "", false, false, false)).As<ObjectMod>();
        using var describe = channel.Register<JsonElement, object>("forms.object_mod", arguments =>
        {
            Assert.Equal(0x40U, arguments.GetProperty("formId").GetUInt32());
            Assert.Equal(9UL, arguments.GetProperty("session").GetUInt64());
            return new
            {
                AttachPointKeywordFormId = 0x500U,
                AttachParentKeywordFormIds = new uint[] { 0x501, 0x502 },
                FilterKeywordFormIds = Array.Empty<uint>(),
                TargetFormType = "WEAP",
                MaxRank = 1,
                Priority = -2,
                Optional = false,
                ChildrenExclusive = true,
                LooseModFormId = 0U,
                AttachmentCount = 0U,
                PropertyModCount = 3U
            };
        });

        var snapshot = channel.Query(new DescribeObjectMod(mod));

        Assert.Equal(0x500U, snapshot.AttachPointKeywordFormId);
        Assert.Equal([0x501U, 0x502U], snapshot.AttachParentKeywordFormIds);
        Assert.Empty(snapshot.FilterKeywordFormIds);
        Assert.Equal("WEAP", snapshot.TargetFormType);
        Assert.Equal(-2, snapshot.Priority);
        Assert.True(snapshot.ChildrenExclusive);
        Assert.Equal(0U, snapshot.LooseModFormId);
        Assert.Equal(3U, snapshot.PropertyModCount);
        Assert.Equal("Ствол ✓", mod.Snapshot.Name);
    }

    [Fact]
    public void LooseModLookupSendsScopedIdAndReturnsEmptyLists()
    {
        var channel = new NativeChannel(Create());
        var looseMod = new Form(channel, new FormSnapshot(0x60, 9, "MISC", "", "", false, false, false));
        uint[] found = [0x40, 0x41];
        using var lookup = channel.Register<JsonElement, uint[]>("forms.object_mods_for_loose_mod", arguments =>
        {
            Assert.Equal(0x60U, arguments.GetProperty("formId").GetUInt32());
            Assert.Equal(9UL, arguments.GetProperty("session").GetUInt64());
            return found;
        });

        Assert.Equal([0x40U, 0x41U], channel.Query(new GetObjectModsForLooseMod(looseMod)));
        found = [];
        Assert.Empty(channel.Query(new GetObjectModsForLooseMod(looseMod)));
    }

    [Fact]
    public void ObjectModOperationsRejectForeignScopeAndRedirectedCopiesBeforeDispatch()
    {
        var channel = new NativeChannel(Create());
        var calls = 0;
        using var describe = channel.Register<JsonElement, object?>("forms.object_mod", _ => { ++calls; return null; });
        var snapshot = new FormSnapshot(0x40, 9, "OMOD", "", "", false, false, false);
        var mod = new Form(channel, snapshot).As<ObjectMod>();
        var other = new Form(channel, snapshot with { FormId = 0x41 }).As<ObjectMod>();
        var foreignContext = new PluginContext(@"C:\plugins\Foreign", channel, channel, channel.Serializer);
        var foreign = new Form(foreignContext.Messages, snapshot).As<ObjectMod>();

        Assert.Throws<ArgumentException>(() => channel.Query(new DescribeObjectMod(foreign)));
        Assert.Throws<ArgumentException>(() => channel.Query(new DescribeObjectMod(mod) with { ObjectMod = other }));
        Assert.Throws<ArgumentException>(() => channel.Query(new GetObjectModsForLooseMod(new Form(foreignContext.Messages, snapshot))));
        Assert.Throws<InvalidCastException>(() => new Form(channel, snapshot with { Type = "MISC" }).As<ObjectMod>());
        Assert.Equal(0, calls);
    }

    [Fact]
    public void NativeErrorsSurfaceAsMessageExceptions()
    {
        var channel = new NativeChannel(Create());
        using var describe = channel.Register<JsonElement, object>("forms.object_mod",
            _ => throw new InvalidOperationException("The supplied form is not an object modification."));
        var mod = new Form(channel, new FormSnapshot(0x40, 9, "OMOD", "", "", false, false, false)).As<ObjectMod>();

        var exception = Assert.Throws<MessageException>(() => channel.Query(new DescribeObjectMod(mod)));
        Assert.Equal("handler_failed", exception.Code);
    }

    public void Dispose() => Destroy();
}
