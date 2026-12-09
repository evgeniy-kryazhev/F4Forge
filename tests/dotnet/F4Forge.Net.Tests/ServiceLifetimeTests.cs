using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Net.Console;
using F4Forge.Net.Diagnostics;
using F4Forge.Net.Events;
using F4Forge.Net.Interception;
using F4Forge.Net.Interop;
using F4Forge.Net.Messaging;
using F4Forge.Net.Plugins;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Papyrus;

namespace F4Forge.Net.Tests;

public sealed partial class ServiceLifetimeTests : IAsyncLifetime
{
    private readonly NativeChannel _channel = new(Create());
    private readonly List<PluginLifetime> _lifetimes = [];

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public void ExplicitlyCreatedServicesUseTheSuppliedPluginContext()
    {
        var first = CreateContext("First.dll");
        var second = CreateContext("Second.dll");

        var firstDiagnostics = new GameDiagnostics(first);
        Assert.NotSame(firstDiagnostics, new GameDiagnostics(first));
        Assert.Equal(Path.GetFullPath(@"C:\plugins\Services\First.dll"), firstDiagnostics.PluginId);
        Assert.Equal(Path.GetFullPath(@"C:\plugins\Services\Second.dll"), new GameDiagnostics(second).PluginId);
    }

    [Fact]
    public async Task MultiplePapyrusClientsReleaseTheirOwnScopesAfterPluginShutdown()
    {
        var context = CreateContext("Cleanup.dll");
        var openedScopes = new List<string>();
        var releasedScopes = new List<string>();
        using var begin = _channel.Register<JsonElement, bool>("papyrus.begin", request =>
        {
            openedScopes.Add(request.GetProperty("scope").GetString()!);
            return true;
        });
        using var release = _channel.Register<JsonElement, bool>("papyrus.release", request =>
        {
            Assert.Throws<ObjectDisposedException>(() => context.Messages.Call<bool>("probe.closed", null));
            releasedScopes.Add(request.GetProperty("scope").GetString()!);
            return true;
        });
        var first = new GamePapyrus(context);
        var second = new GamePapyrus(context);
        var firstPending = first.CallStaticAsync("Probe", "Wait");
        var secondPending = second.CallStaticAsync("Probe", "Wait");
        Assert.Equal(2, openedScopes.Count);
        Assert.NotEqual(openedScopes[0], openedScopes[1]);

        context.Lifetime.Close();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => firstPending.WaitAsync(TimeSpan.FromSeconds(5)));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => secondPending.WaitAsync(TimeSpan.FromSeconds(5)));
        await context.Lifetime.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(openedScopes.Order(), releasedScopes.Order());
    }

    [Fact]
    public async Task ExplicitConstructionAfterShutdownCannotCreateAnIndependentScope()
    {
        var context = CreateContext("Closed.dll");
        context.Lifetime.Close();
        await context.Lifetime.Completion.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Throws<ObjectDisposedException>(() => new GamePapyrus(context));
        Assert.Throws<ObjectDisposedException>(() => new GameConsole(context.Messages).AddHandler("closed", _ => { }));
        Assert.Throws<ObjectDisposedException>(() => new GameDiagnostics(context).GetHooks());
        Assert.Throws<ObjectDisposedException>(() => new GameObjects(context.Messages).Query(new FormById<Form>(1)));
        Assert.Throws<ObjectDisposedException>(() => new GameInterception(context).Register<int, int>("closed", value => value));
    }

    private PluginContext CreateContext(string pluginName)
    {
        var lifetime = new PluginLifetime();
        _lifetimes.Add(lifetime);
        var messages = new ScopedChannel(_channel, lifetime);
        var events = new ScopedEvents(_channel, lifetime);
        return new PluginContext(@"C:\plugins\Services", messages, events, _channel.Serializer,
            Path.Combine(@"C:\plugins\Services", pluginName), lifetime);
    }

    public Task InitializeAsync()
    {
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        try
        {
            foreach (var lifetime in _lifetimes)
            {
                lifetime.Close();
                await lifetime.Completion.WaitAsync(TimeSpan.FromSeconds(5));
            }
        }
        finally
        {
            Destroy();
        }
    }
}
