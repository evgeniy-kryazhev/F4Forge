using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Interop;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class KeywordTests : IDisposable
{
    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void KeywordQueriesSendScopedIdsAndReadResults()
    {
        var channel = new NativeChannel(Create());
        var weapon = new Form(channel, new FormSnapshot(20, 7, "WEAP", "Оружие Ω", "", false, false, false));
        var keyword = new Form(channel, new FormSnapshot(0x300, 7, "KYWD", "", "TagΩ", false, false, false)).As<Keyword>();
        using var list = channel.Register<JsonElement, uint[]>("forms.keywords", arguments =>
        {
            Assert.Equal(20U, arguments.GetProperty("formId").GetUInt32());
            Assert.Equal(7UL, arguments.GetProperty("session").GetUInt64());
            return [0x300, 0x301];
        });
        using var has = channel.Register<JsonElement, bool>("forms.has_keyword", arguments =>
        {
            Assert.Equal(20U, arguments.GetProperty("formId").GetUInt32());
            Assert.Equal(7UL, arguments.GetProperty("session").GetUInt64());
            Assert.Equal(7UL, arguments.GetProperty("keywordSession").GetUInt64());
            return arguments.GetProperty("keywordFormId").GetUInt32() == 0x300;
        });

        Assert.Equal([0x300U, 0x301U], channel.Query(new GetKeywords(weapon)));
        Assert.True(channel.Query(new HasKeyword(weapon, keyword)));
        Assert.Equal("TagΩ", keyword.Snapshot.EditorId);
    }

    [Fact]
    public void KeywordTypeMatchesOnlyKeywordRecords()
    {
        var channel = new NativeChannel(Create());
        var keyword = new Form(channel, new FormSnapshot(1, 7, "KYWD", "", "", false, false, false));
        var weapon = new Form(channel, new FormSnapshot(2, 7, "WEAP", "", "", false, false, false));

        Assert.True(keyword.Is<Keyword>());
        Assert.False(weapon.Is<Keyword>());
        Assert.Throws<InvalidCastException>(() => weapon.As<Keyword>());
    }

    [Fact]
    public void KeywordQueriesRejectForeignAndExpiredFormsBeforeDispatch()
    {
        var channel = new NativeChannel(Create());
        var calls = 0;
        using var has = channel.Register<JsonElement, bool>("forms.has_keyword", _ => ++calls > 0);
        using var list = channel.Register<JsonElement, uint[]>("forms.keywords", _ => { ++calls; return []; });
        var weapon = new Form(channel, new FormSnapshot(20, 7, "WEAP", "", "", false, false, false));
        var keywordSnapshot = new FormSnapshot(0x300, 7, "KYWD", "", "", false, false, false);
        var expired = new Form(channel, keywordSnapshot with { Session = 6 }).As<Keyword>();
        var foreignContext = new PluginContext(@"C:\plugins\Foreign", channel, channel, channel.Serializer);
        var foreignKeyword = new Form(foreignContext.Messages, keywordSnapshot).As<Keyword>();
        var foreignWeapon = new Form(foreignContext.Messages, weapon.Snapshot);

        Assert.Throws<ArgumentException>(() => channel.Query(new HasKeyword(weapon, expired)));
        Assert.Throws<ArgumentException>(() => channel.Query(new HasKeyword(weapon, foreignKeyword)));
        Assert.Throws<ArgumentException>(() => channel.Query(new GetKeywords(foreignWeapon)));
        Assert.Throws<ArgumentNullException>(() => channel.Query(new HasKeyword(weapon, null!)));
        Assert.Equal(0, calls);
    }

    public void Dispose() => Destroy();
}
