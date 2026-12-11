using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Interop;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class FormEnumerationTests : IDisposable
{
    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void FormsByTypeSendsPagingAndWrapsTypedForms()
    {
        var channel = new NativeChannel(Create());
        using var byType = channel.Register<JsonElement, FormSnapshotPage>("forms.by_type", arguments =>
        {
            Assert.Equal("OMOD", arguments.GetProperty("type").GetString());
            var offset = arguments.GetProperty("offset").GetInt32();
            Assert.Equal(2, arguments.GetProperty("limit").GetInt32());
            return offset == 0
                ? new FormSnapshotPage([Snapshot(1, "OMOD", "Приклад Ω"), Snapshot(2, "OMOD", "")], 2)
                : new FormSnapshotPage([Snapshot(3, "OMOD", "")], null);
        });

        var first = channel.QueryPage(new FormsByType<ObjectMod>("OMOD", Limit: 2));
        var last = channel.QueryPage(new FormsByType<ObjectMod>("OMOD", first.NextOffset!.Value, 2));

        Assert.Equal([1U, 2U], first.Items.Select(mod => mod.FormId));
        Assert.Equal("Приклад Ω", first.Items[0].Snapshot.Name);
        Assert.Same(channel, first.Items[0].Messages);
        Assert.Equal(3U, Assert.Single(last.Items).FormId);
        Assert.Null(last.NextOffset);
    }

    [Fact]
    public void FormsByTypeRejectsMismatchedItemTypes()
    {
        var channel = new NativeChannel(Create());
        using var byType = channel.Register<JsonElement, FormSnapshotPage>("forms.by_type",
            _ => new FormSnapshotPage([Snapshot(1, "WEAP", "")], null));

        Assert.Throws<InvalidCastException>(() => channel.QueryPage(new FormsByType<Keyword>("KYWD")));
    }

    [Fact]
    public void PagingArgumentsAreValidatedBeforeDispatch()
    {
        var channel = new NativeChannel(Create());
        var calls = 0;
        using var byType = channel.Register<JsonElement, FormSnapshotPage>("forms.by_type", _ =>
        {
            ++calls;
            return new FormSnapshotPage([], null);
        });

        Assert.Throws<ArgumentException>(() => channel.QueryPage(new FormsByType<Form>("weap")));
        Assert.Throws<ArgumentException>(() => channel.QueryPage(new FormsByType<Form>("WEAPON")));
        Assert.Throws<ArgumentNullException>(() => channel.QueryPage(new FormsByType<Form>(null!)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.QueryPage(new FormsByType<Form>("WEAP", -1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.QueryPage(new FormsByType<Form>("WEAP", Limit: 0)));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => channel.QueryPage(new FormsByType<Form>("WEAP", Limit: FormPaging.MaxLimit + 1)));
        Assert.Equal(0, calls);

        var empty = channel.QueryPage(new FormsByType<Form>("WEAP", Limit: FormPaging.MaxLimit));
        Assert.Empty(empty.Items);
        Assert.Null(empty.NextOffset);
        Assert.Equal(1, calls);
    }

    [Fact]
    public void FormListQueriesSendScopedIdsAndReadMixedEntries()
    {
        var channel = new NativeChannel(Create());
        var list = new Form(channel, Snapshot(0x70, "FLST", "")).As<FormList>();
        var item = new Form(channel, Snapshot(2, "MISC", ""));
        using var entries = channel.Register<JsonElement, FormSnapshotPage>("forms.list", arguments =>
        {
            Assert.Equal(0x70U, arguments.GetProperty("formId").GetUInt32());
            Assert.Equal(7UL, arguments.GetProperty("session").GetUInt64());
            Assert.Equal(0, arguments.GetProperty("offset").GetInt32());
            Assert.Equal(FormPaging.DefaultLimit, arguments.GetProperty("limit").GetInt32());
            return new FormSnapshotPage([Snapshot(1, "WEAP", ""), Snapshot(2, "MISC", "")], null);
        });
        using var contains = channel.Register<JsonElement, bool>("forms.list_contains", arguments =>
        {
            Assert.Equal(0x70U, arguments.GetProperty("formId").GetUInt32());
            Assert.Equal(7UL, arguments.GetProperty("itemSession").GetUInt64());
            return arguments.GetProperty("itemFormId").GetUInt32() == 2;
        });

        var page = channel.QueryPage(new GetFormListEntries<Form>(list));

        Assert.Equal(["WEAP", "MISC"], page.Items.Select(form => form.Snapshot.Type));
        Assert.True(channel.Query(new FormListContains(list, item)));
    }

    [Fact]
    public void FormListQueriesRejectForeignExpiredAndRedirectedFormsBeforeDispatch()
    {
        var channel = new NativeChannel(Create());
        var calls = 0;
        using var entries = channel.Register<JsonElement, FormSnapshotPage>("forms.list", _ =>
        {
            ++calls;
            return new FormSnapshotPage([], null);
        });
        using var contains = channel.Register<JsonElement, bool>("forms.list_contains", _ => ++calls > 0);
        var list = new Form(channel, Snapshot(0x70, "FLST", "")).As<FormList>();
        var otherList = new Form(channel, Snapshot(0x71, "FLST", "")).As<FormList>();
        var item = new Form(channel, Snapshot(2, "MISC", ""));
        var expired = new Form(channel, Snapshot(2, "MISC", "") with { Session = 6 });
        var foreignContext = new PluginContext(@"C:\plugins\Foreign", channel, channel, channel.Serializer);
        var foreignList = new Form(foreignContext.Messages, list.Snapshot).As<FormList>();

        Assert.Throws<ArgumentException>(() => channel.QueryPage(new GetFormListEntries<Form>(foreignList)));
        Assert.Throws<ArgumentException>(
            () => channel.QueryPage(new GetFormListEntries<Form>(list) with { List = otherList }));
        Assert.Throws<ArgumentOutOfRangeException>(() => channel.QueryPage(new GetFormListEntries<Form>(list, -1)));
        Assert.Throws<ArgumentException>(() => channel.Query(new FormListContains(list, expired)));
        Assert.Throws<ArgumentException>(() => channel.Query(new FormListContains(foreignList, item)));
        Assert.Throws<ArgumentException>(() => channel.Query(new FormListContains(list, item) with { Item = expired }));
        Assert.Equal(0, calls);
    }

    private static FormSnapshot Snapshot(uint formId, string type, string name) =>
        new(formId, 7, type, name, "", false, false, false);

    public void Dispose() => Destroy();
}
