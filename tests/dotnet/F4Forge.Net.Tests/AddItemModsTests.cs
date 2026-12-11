using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Interop;
using F4Forge.Net.Inventory;
using F4Forge.Net.Inventory.Commands;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class AddItemModsTests : IDisposable
{
    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void AddItemSendsModsOnlyWhenGiven()
    {
        var channel = new NativeChannel(Create());
        var owner = Owner(channel);
        var weapon = new Form(channel, new FormSnapshot(15, 7, "WEAP", "", "", false, false, false));
        var received = new List<JsonElement>();
        using var add = channel.Register<JsonElement, bool>("inventory.add_item", arguments =>
        {
            received.Add(arguments.Clone());
            return true;
        });

        Assert.True(channel.Execute(new AddItem(owner, weapon, 1)));
        Assert.True(channel.Execute(new AddItem(owner, weapon, 2, [new ObjectModAttachment(Mod(channel, 0x40, 7), 2, 3), new ObjectModAttachment(Mod(channel, 0x41, 7))])));

        Assert.Equal(JsonValueKind.Null, received[0].GetProperty("mods").ValueKind);
        var mods = received[1].GetProperty("mods").EnumerateArray().ToArray();
        Assert.Equal(2, mods.Length);
        Assert.Equal(0x40U, mods[0].GetProperty("modFormId").GetUInt32());
        Assert.Equal(7UL, mods[0].GetProperty("modSession").GetUInt64());
        Assert.Equal(2, mods[0].GetProperty("attachIndex").GetInt32());
        Assert.Equal(3, mods[0].GetProperty("rank").GetInt32());
        Assert.Equal(JsonValueKind.Null, mods[1].GetProperty("attachIndex").ValueKind);
        Assert.Equal(1, mods[1].GetProperty("rank").GetInt32());
    }

    [Fact]
    public void InvalidModsAreRejectedBeforeDispatch()
    {
        var channel = new NativeChannel(Create());
        var calls = 0;
        using var add = channel.Register<JsonElement, bool>("inventory.add_item", _ => ++calls > 0);
        var owner = Owner(channel);
        var weapon = new Form(channel, new FormSnapshot(15, 7, "WEAP", "", "", false, false, false));
        var foreignContext = new PluginContext(@"C:\plugins\Foreign", channel, channel, channel.Serializer);
        var foreignMod = new Form(foreignContext.Messages, Mod(channel, 0x40, 7).Snapshot).As<ObjectMod>();

        Assert.Throws<ArgumentException>(() => channel.Execute(new AddItem(owner, weapon, 1, [new ObjectModAttachment(Mod(channel, 0x40, 6))])));
        Assert.Throws<ArgumentException>(() => channel.Execute(new AddItem(owner, weapon, 1, [new ObjectModAttachment(foreignMod)])));
        Assert.Throws<ArgumentNullException>(() => channel.Execute(new AddItem(owner, weapon, 1, [null!])));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AddItem(owner, weapon, 1, [new ObjectModAttachment(Mod(channel, 0x40, 7), 128)])));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AddItem(owner, weapon, 1, [new ObjectModAttachment(Mod(channel, 0x40, 7), Rank: 0)])));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.Execute(new AddItem(owner, weapon, 1,
            Enumerable.Repeat(new ObjectModAttachment(Mod(channel, 0x40, 7)), AddItem.MaxMods + 1).ToArray())));
        Assert.Equal(0, calls);
    }

    private static Reference Owner(NativeChannel channel) =>
        new Form(channel, new FormSnapshot(10, 7, "REFR", "", "", true, false, false)).As<Reference>();

    private static ObjectMod Mod(NativeChannel channel, uint formId, ulong session) =>
        new Form(channel, new FormSnapshot(formId, session, "OMOD", "", "", false, false, false)).As<ObjectMod>();

    public void Dispose() => Destroy();
}
