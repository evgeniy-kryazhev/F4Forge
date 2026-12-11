using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Interop;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.Saves;
using F4Forge.Net.Saves.Commands;
using F4Forge.Net.Saves.Queries;

namespace F4Forge.Net.Tests;

public sealed partial class SaveDataTests : IDisposable
{
    private readonly NativeChannel _channel = new(Create());
    private readonly Dictionary<(string PluginId, string Key), string> _native = [];

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void CommandsAndQueriesUseTheWireContract()
    {
        using var routes = RegisterStore();
        byte[] data = [0, 255, 0];

        Assert.True(_channel.Execute(new SetSaveData("Alpha", "Ключ Ω", data)));
        Assert.Equal("AP8A", _native[("Alpha", "Ключ Ω")]);
        Assert.Equal(data, _channel.Query(new GetSaveData("Alpha", "Ключ Ω"))!);
        Assert.Null(_channel.Query(new GetSaveData("Alpha", "missing")));
        Assert.Equal(["Ключ Ω"], _channel.Query(new ListSaveDataKeys("Alpha")));
        Assert.Equal(["Alpha"], _channel.Query(new ListSaveDataPlugins()));
        Assert.True(_channel.Execute(new RemoveSaveData("Alpha", "Ключ Ω")));
        Assert.False(_channel.Execute(new RemoveSaveData("Alpha", "Ключ Ω")));
        Assert.Empty(_channel.Query(new ListSaveDataKeys("Alpha")));
    }

    [Fact]
    public void EmptyDataIsSentAsEmptyBase64()
    {
        using var routes = RegisterStore();
        _channel.Execute(new SetSaveData("Alpha", "empty", []));
        Assert.Equal(string.Empty, _native[("Alpha", "empty")]);
        Assert.Equal([], _channel.Query(new GetSaveData("Alpha", "empty"))!);
    }

    [Fact]
    public void FacadeUsesTheAssemblyNameOrAnExplicitSaveId()
    {
        Assert.Equal("Alpha", new GameSaveData(Context("Alpha")).SaveId);
        Assert.Equal("My.Stable-Id_1", new GameSaveData(Context("Alpha"), "My.Stable-Id_1").SaveId);
        Assert.Throws<ArgumentException>(() => new GameSaveData(Context("Alpha"), "bad id"));
        Assert.Throws<ArgumentException>(() => new GameSaveData(Context("Has Space")));
        Assert.Throws<ArgumentNullException>(() => new GameSaveData(null!));
    }

    [Fact]
    public void FacadesOfDifferentPluginsAreIsolated()
    {
        using var routes = RegisterStore();
        var alpha = new GameSaveData(Context("Alpha"));
        var beta = new GameSaveData(Context("Beta"));

        alpha.SetString("state", "Ω alpha");
        beta.Set("state", [1, 2]);

        Assert.Equal("Ω alpha", alpha.GetString("state"));
        Assert.Equal([1, 2], beta.Get("state")!);
        Assert.True(beta.Remove("state"));
        Assert.Equal("Ω alpha", alpha.GetString("state"));
        Assert.Null(beta.GetString("state"));
        Assert.Equal(["state"], alpha.GetKeys());
        Assert.Empty(beta.GetKeys());
    }

    [Fact]
    public void ResolveFormIdSendsTheSavedIdAndPreservesNull()
    {
        using var resolve = _channel.Register<JsonElement, uint?>("saves.resolve_form_id", arguments =>
            arguments.GetProperty("formId").GetUInt32() == 0x05000001 ? 0x07000001 : null);
        var data = new GameSaveData(Context("Alpha"));

        Assert.Equal(0x07000001U, data.ResolveFormId(0x05000001));
        Assert.Null(data.ResolveFormId(0x09000001));
        Assert.Throws<ArgumentOutOfRangeException>(() => data.ResolveFormId(0));
    }

    [Fact]
    public void NativeErrorsSurfaceAsMessageExceptions()
    {
        using var set = _channel.Register<JsonElement, bool>("saves.set_data",
            _ => throw new InvalidOperationException("Saved plugin data would exceed the 16 MiB total limit."));
        using var resolve = _channel.Register<JsonElement, uint?>("saves.resolve_form_id",
            _ => throw new InvalidOperationException("No saved game is loaded."));
        var data = new GameSaveData(Context("Alpha"));

        Assert.Equal("Saved plugin data would exceed the 16 MiB total limit.",
            Assert.Throws<MessageException>(() => data.Set("key", [1])).Message);
        Assert.Equal("No saved game is loaded.", Assert.Throws<MessageException>(() => data.ResolveFormId(1)).Message);
    }

    [Fact]
    public void InvalidArgumentsAreRejectedBeforeDispatch()
    {
        var calls = 0;
        using var set = _channel.Register<JsonElement, bool>("saves.set_data", _ => ++calls > 0);
        using var get = _channel.Register<JsonElement, byte[]?>("saves.get_data", _ => { ++calls; return null; });

        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetSaveData("", "key", [])));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetSaveData("../other", "key", [])));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetSaveData(new string('a', 129), "key", [])));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetSaveData("Alpha", "", [])));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetSaveData("Alpha", "a\0b", [])));
        Assert.Throws<ArgumentException>(() => _channel.Execute(new SetSaveData("Alpha", new string('Ω', 129), [])));
        Assert.Throws<ArgumentNullException>(() => _channel.Execute(new SetSaveData("Alpha", "key", null!)));
        Assert.Throws<ArgumentException>(() =>
            _channel.Execute(new SetSaveData("Alpha", "key", new byte[SaveDataLimits.MaxDataBytes + 1])));
        Assert.Throws<ArgumentException>(() => _channel.Query(new GetSaveData("Alpha", new string('k', 257))));
        Assert.Throws<ArgumentNullException>(() => new GameSaveData(Context("Alpha")).SetString("key", null!));
        Assert.Equal(0, calls);

        Assert.True(_channel.Execute(new SetSaveData(new string('a', 128), new string('k', 256),
            new byte[SaveDataLimits.MaxDataBytes])));
        Assert.Equal(1, calls);
    }

    private PluginContext Context(string assemblyName)
    {
        return new PluginContext(@"C:\plugins\" + assemblyName, _channel, _channel, _channel.Serializer,
            @"C:\plugins\" + assemblyName + @"\" + assemblyName + ".dll");
    }

    // A fake of the native store: keeps base64 text by plugin ID and key, as the wire carries it.
    private Registrations RegisterStore()
    {
        return new Registrations(
            _channel.Register<JsonElement, bool>("saves.set_data", arguments =>
            {
                _native[(Text(arguments, "pluginId"), Text(arguments, "key"))] = Text(arguments, "data");
                return true;
            }),
            _channel.Register<JsonElement, string?>("saves.get_data", arguments =>
                _native.GetValueOrDefault((Text(arguments, "pluginId"), Text(arguments, "key")))),
            _channel.Register<JsonElement, bool>("saves.remove_data", arguments =>
                _native.Remove((Text(arguments, "pluginId"), Text(arguments, "key")))),
            _channel.Register<JsonElement, string[]>("saves.list_keys", arguments =>
                _native.Keys.Where(entry => entry.PluginId == Text(arguments, "pluginId")).Select(entry => entry.Key)
                    .Order(StringComparer.Ordinal).ToArray()),
            _channel.Register<JsonElement, string[]>("saves.list_plugins", _ =>
                _native.Keys.Select(entry => entry.PluginId).Distinct().Order(StringComparer.Ordinal).ToArray()));
    }

    private static string Text(JsonElement arguments, string name)
    {
        return arguments.GetProperty(name).GetString()!;
    }

    private sealed class Registrations(params IDisposable[] registrations) : IDisposable
    {
        public void Dispose()
        {
            foreach (var registration in registrations)
            {
                registration.Dispose();
            }
        }
    }

    public void Dispose()
    {
        Destroy();
    }
}
