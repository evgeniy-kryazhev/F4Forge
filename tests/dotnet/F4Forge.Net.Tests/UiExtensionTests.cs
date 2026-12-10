using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Interop;
using F4Forge.Net.Messaging;
using F4Forge.Net.Plugins;
using F4Forge.Net.Papyrus;
using F4Forge.Net.Serialization;
using F4Forge.Net.UI;
using F4Forge.Net.Resources;
using System.Text;

namespace F4Forge.Net.Tests;

public sealed partial class UiExtensionTests
{
    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();
    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreateBinary")]
    private static partial ChannelBinding CreateBinary();
    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ViewsIsolateOwnersHandleImmediateReadinessAndDetachBeforeLateMessages(bool binary)
    {
        await using var fixture = new Fixture(binary);
        var scopes = new List<string>();
        var released = new List<string>();
        using var create = fixture.Channel.Register<JsonElement, bool>("prisma.create", request =>
        {
            var scope = request.GetProperty("scope").GetString()!;
            scopes.Add(scope);
            fixture.Channel.Publish("prisma.ready", new { Scope = scope });
            return true;
        });
        using var release = fixture.Channel.Register<JsonElement, bool>("prisma.release", request =>
        {
            released.Add(request.GetProperty("scope").GetString()!);
            return true;
        });
        var firstMessages = new List<string>();
        var secondMessages = new List<string>();
        var ui = new GamePrismaUi(fixture.Context);
        using var first = await ui.CreateAsync("first.html", firstMessages.Add);
        using var second = await ui.CreateAsync("second.html", secondMessages.Add);
        await first.WaitUntilReadyAsync();
        await second.WaitUntilReadyAsync();
        var reloads = 0;
        first.Reloaded += () => reloads++;
        fixture.Channel.Publish("prisma.ready", new { Scope = scopes[0] });
        Assert.Equal(1, reloads);
        fixture.Channel.Publish("prisma.message", new { Scope = scopes[0], Message = "Привет Ω" });
        Assert.Equal("Привет Ω", Assert.Single(firstMessages));
        Assert.Empty(secondMessages);
        first.Dispose();
        fixture.Channel.Publish("prisma.ready", new { Scope = scopes[0] });
        Assert.Equal(1, reloads);
        fixture.Channel.Publish("prisma.message", new { Scope = scopes[0], Message = "late" });
        Assert.Single(firstMessages);
        Assert.Equal(scopes[0], Assert.Single(released));
        await Assert.ThrowsAsync<ObjectDisposedException>(async () => await first.ShowAsync());
    }

    [Fact]
    public async Task StartupFailureRemovesSubscriptionsAndDoesNotDestroyAnUncreatedView()
    {
        await using var fixture = new Fixture(false);
        string? scope = null;
        using var create = fixture.Channel.Register<JsonElement, bool>("prisma.create", request =>
        {
            scope = request.GetProperty("scope").GetString();
            throw new InvalidOperationException("Renderer failed");
        });
        var rollback = 0;
        using var release = fixture.Channel.Register<JsonElement, bool>("prisma.release", request =>
        {
            Assert.Equal(scope, request.GetProperty("scope").GetString());
            rollback++;
            return true;
        });
        var calls = 0;
        var failure = await Assert.ThrowsAsync<MessageException>(() =>
            new GamePrismaUi(fixture.Context).CreateAsync("failed.html", _ => calls++));
        Assert.Equal("Renderer failed", failure.Message);
        Assert.Equal(1, rollback);
        fixture.Channel.Publish("prisma.message", new { Scope = scope, Message = "late" });
        Assert.Equal(0, calls);
    }

    [Fact]
    public async Task LostCreationResponseReleasesTheCreatedViewAndRevokesItsCallbacks()
    {
        await using var fixture = new Fixture(false, channel => new LostCreateResponse(channel));
        string? scope = null;
        using var create = fixture.Channel.Register<JsonElement, bool>("prisma.create", request =>
        {
            scope = request.GetProperty("scope").GetString();
            return true;
        });
        var released = 0;
        using var release = fixture.Channel.Register<JsonElement, bool>("prisma.release", request =>
        {
            Assert.Equal(scope, request.GetProperty("scope").GetString());
            released++;
            return true;
        });
        var delivered = 0;
        await Assert.ThrowsAsync<InvalidDataException>(() =>
            new GamePrismaUi(fixture.Context).CreateAsync("created.html", _ => delivered++));
        Assert.Equal(1, released);
        fixture.Channel.Publish("prisma.message", new { Scope = scope, Message = "late" });
        Assert.Equal(0, delivered);
    }

    private sealed class LostCreateResponse(IMessageChannel channel) : IMessageChannel
    {
        public TResult Call<TResult>(string method, object? arguments)
        {
            var result = channel.Call<TResult>(method, arguments);
            return method == "prisma.create" ? throw new InvalidDataException("Lost Prisma creation response.") : result;
        }

        public IDisposable Register<TArguments, TResult>(string method, Func<TArguments, TResult> handler) =>
            channel.Register(method, handler);
    }

    [Fact]
    public async Task ShutdownDuringCreationReleasesTheNativeViewBeforeLifetimeCompletion()
    {
        await using var fixture = new Fixture(false);
        using var create = fixture.Channel.Register<JsonElement, bool>("prisma.create", _ =>
        {
            fixture.Lifetime.Close();
            return true;
        });
        var released = 0;
        using var release = fixture.Channel.Register<JsonElement, bool>("prisma.release", _ =>
        {
            released++;
            return true;
        });
        await Assert.ThrowsAsync<ObjectDisposedException>(() =>
            new GamePrismaUi(fixture.Context).CreateAsync("closing.html", _ => { }));
        await fixture.Lifetime.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(1, released);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task NativeFunctionRegistrationSupportsNestedCallsAndRevokesCallbackOnClose(bool binary)
    {
        await using var fixture = new Fixture(binary);
        string? callback = null;
        using var register = fixture.Channel.Register<JsonElement, string>("papyrus.functions.register", request =>
        {
            Assert.Equal("Probe", request.GetProperty("script").GetString());
            Assert.Equal("int", request.GetProperty("returnType").GetString());
            callback = request.GetProperty("callback").GetString();
            return "Probe:Count";
        });
        var released = false;
        using var release = fixture.Channel.Register<JsonElement, bool>("papyrus.functions.release", request =>
        {
            Assert.Equal("Probe:Count", request.GetProperty("key").GetString());
            released = true;
            return true;
        });
        using var nested = fixture.Channel.Register<object?, int>("probe.nested", _ => 40);
        using var registration = await new GamePapyrusFunctions(fixture.Context).RegisterAsync(
            "Probe", "Count", "int", ["int"], arguments =>
                fixture.Context.Messages.Call<int>("probe.nested", null) + arguments[0].GetInt32());
        Assert.Equal(42, fixture.Channel.Call<int>(callback!, new[] { 2 }));
        registration.Dispose();
        Assert.True(released);
        Assert.Throws<MessageException>(() => fixture.Channel.Call<int>(callback!, new[] { 2 }));
    }

    [Fact]
    public async Task PluginShutdownRevokesPauseMenuEntryAndPreventsLateSelection()
    {
        await using var fixture = new Fixture(false);
        string? scope = null;
        using var register = fixture.Channel.Register<JsonElement, bool>("ui.pause.register", request =>
        {
            scope = request.GetProperty("scope").GetString();
            return true;
        });
        var released = 0;
        using var release = fixture.Channel.Register<JsonElement, bool>("ui.pause.release", _ =>
        {
            released++;
            return true;
        });
        var selections = 0;
        new GamePauseMenu(fixture.Context).Register("Example Ω", () =>
        {
            selections++;
            return Task.CompletedTask;
        });
        fixture.Channel.Publish("ui.pause.selected", new { Scope = scope });
        Assert.Equal(1, selections);
        fixture.Lifetime.Close();
        await fixture.Lifetime.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        fixture.Channel.Publish("ui.pause.selected", new { Scope = scope });
        Assert.Equal(1, selections);
        Assert.Equal(1, released);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ResourceTextHonorsUtf16BomThroughTheSharedSerializer(bool binary)
    {
        await using var fixture = new Fixture(binary);
        using var read = fixture.Channel.Register<JsonElement, int[]?>("resources.read", request =>
        {
            Assert.Equal("Interface/Translations/Example_ru.txt", request.GetProperty("path").GetString());
            var bytes = Encoding.Unicode.GetPreamble().Concat(Encoding.Unicode.GetBytes("$TITLE\tНастройки Ω"));
            return bytes.Select(value => (int)value).ToArray();
        });
        var text = await new GameResources(fixture.Context).ReadTextAsync("Interface/Translations/Example_ru.txt");
        Assert.Equal("$TITLE\tНастройки Ω", text);
    }

    [Fact]
    public async Task ScaleformVoidCallsDiscardOpaqueReturnsAndPreserveArguments()
    {
        await using var fixture = new Fixture(false);
        using var invoke = fixture.Channel.Register<JsonElement, bool>("ui.movie.invoke", request =>
        {
            Assert.Equal("PauseMenu", request.GetProperty("menu").GetString());
            Assert.True(request.GetProperty("discardResult").GetBoolean());
            Assert.Equal("Ω", request.GetProperty("arguments")[0].GetString());
            Assert.Equal(42, request.GetProperty("arguments")[1].GetInt32());
            return true;
        });
        await new GameScaleform(fixture.Context).InvokeAsync("PauseMenu", "root.f4se.plugins.Probe.Apply", ["Ω", 42]);
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly IDisposable _gameThread;
        internal NativeChannel Channel { get; }
        internal PluginLifetime Lifetime { get; } = new();
        internal PluginContext Context { get; }

        internal Fixture(bool binary, Func<IMessageChannel, IMessageChannel>? wrapMessages = null)
        {
            Channel = binary ? new NativeChannel(CreateBinary(), new TaggedSerializer()) : new NativeChannel(Create());
            var messages = wrapMessages is null ? Channel : wrapMessages(Channel);
            Context = new PluginContext(Path.GetTempPath(), messages, Channel, Channel.Serializer, lifetime: Lifetime);
            _gameThread = Channel.Register<object?, bool>("threading.is_game_thread", _ => true);
        }

        public async ValueTask DisposeAsync()
        {
            Lifetime.Close();
            await Lifetime.Completion.WaitAsync(TimeSpan.FromSeconds(5));
            _gameThread.Dispose();
            Channel.DetachTransport();
            Destroy();
        }
    }

    private sealed class TaggedSerializer : IDataSerializer
    {
        private readonly JsonDataSerializer _json = new();
        public string Format => "test.binary";
        public byte[] Serialize<T>(T value) => [0, 255, .. _json.Serialize(value)];

        public T Deserialize<T>(ReadOnlySpan<byte> data)
        {
            if (data.Length < 2 || data[0] != 0 || data[1] != 255)
            {
                throw new InvalidDataException("Missing binary prefix.");
            }
            return _json.Deserialize<T>(data[2..]);
        }
    }
}
