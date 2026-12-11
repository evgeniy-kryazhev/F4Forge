using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Text.Json;
using F4Forge.Configuration;
using F4Forge.Configuration.DearModdingUi;
using F4Forge.Net.Hosting;
using F4Forge.Net.Interop;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Tests;

public sealed partial class ConfigurationMenuTests : IDisposable
{
    private readonly NativeChannel _channel = new(Create());
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "F4ForgeTests", Guid.NewGuid().ToString("N"));
    private readonly ConcurrentQueue<string> _errors = new();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Fact]
    public async Task PagePicksUpLaterBindingsAndSynchronizesWithTheFile()
    {
        using var ui = new TestUi(_channel);
        var menu = new ConfigurationMenu(_channel, _errors.Enqueue);
        var lifetime = new PluginLifetime();
        try
        {
            var config = new FileConfigStore(Path.Combine(_directory, "Plugin.cfg"), _errors.Enqueue, lifetime);
            lifetime.Own(config);
            menu.Attach("First/Example.dll", config, lifetime);
            var page = Assert.Single(ui.Pages.Values);
            Assert.Empty(page.Fields!);
            Assert.Equal("First/Example", ui.Labels[page.Owner]);

            var otherConfig = new FileConfigStore(Path.Combine(_directory, "Other.cfg"), _errors.Enqueue, lifetime);
            lifetime.Own(otherConfig);
            menu.Attach("Second/Example.dll", otherConfig, lifetime);
            Assert.Equal(2, ui.Pages.Count);
            Assert.Contains("Second/Example", ui.Labels.Values);

            ui.RegistrationClosed = true;
            var lateConfig = new FileConfigStore(Path.Combine(_directory, "Late.cfg"), _errors.Enqueue, lifetime);
            lifetime.Own(lateConfig);
            menu.Attach("Late/Example.dll", lateConfig, lifetime);
            Assert.Equal(2, ui.Pages.Count);

            await Task.Yield();
            var toggle = config.Bind("General", "Enabled", false, "Enable the feature.");
            config.Bind("General", "Limit", (short)2, new ConfigDescription("", new AcceptableValueRange<short>(1, 4)));
            config.Bind("General", "Scale", 1.0f, new ConfigDescription("", new AcceptableValueRange<float>(0.5f, 2.0f)));
            config.Bind("General", "Profile", "normal", new ConfigDescription("", new AcceptableValueList<string>("normal", "fast")));
            config.Bind("General", "FreeText", "");
            config.Start();
            await WaitAsync(() => ui.Pages[page.Owner].Fields is { Length: 4 });
            var fields = ui.Pages[page.Owner].Fields!;
            Assert.Equal(new[] { "bool", "int", "choice", "float" }, fields.Select(field => field.Type));
            Assert.Contains("Enable the feature.", fields[0].Label);
            Assert.False(fields[0].Value.GetBoolean());
            Assert.Equal(1, fields[1].Min!.Value.GetInt32());

            ui.Edit(page, fields[0], true);
            await WaitAsync(() => toggle.Value);
            Assert.Contains("Enabled = true", ReadConfig(config.ConfigFilePath));

            File.WriteAllText(config.ConfigFilePath, "[General]\nEnabled = false\nLimit = 3\n");
            await WaitAsync(() => ui.Pages[page.Owner].Fields is { } updated &&
                !updated[0].Value.GetBoolean() && updated[1].Value.GetInt32() == 3);
            Assert.False(toggle.Value);
            Assert.Empty(_errors);
        }
        finally
        {
            lifetime.Close();
            await lifetime.Completion;
        }
        Assert.Empty(ui.Pages);
    }

    [Fact]
    public async Task FailedMenuSaveLeavesThePluginValueAndTheExternalFileIntact()
    {
        using var ui = new TestUi(_channel);
        var lifetime = new PluginLifetime();
        try
        {
            var config = new FileConfigStore(Path.Combine(_directory, "Settings.cfg"), _errors.Enqueue, lifetime);
            lifetime.Own(config);
            new ConfigurationMenu(_channel, _errors.Enqueue).Attach("Example.dll", config, lifetime);
            var entry = config.Bind("General", "Enabled", false);
            var notifications = 0;
            entry.SettingChanged += (_, _) => Interlocked.Increment(ref notifications);
            Assert.True(config.Save());
            await WaitAsync(() => ui.Pages.Values.Any(page => page.Fields is { Length: 1 }));
            var page = Assert.Single(ui.Pages.Values);
            var field = Assert.Single(page.Fields!);
            const string external = "[General]\nEnabled = broken\n";
            File.WriteAllText(config.ConfigFilePath, external);

            ui.Edit(page, field, true);
            await WaitAsync(() => ui.Updates.Count >= 2);

            Assert.False(Assert.Single(ui.Updates.Last().Fields!).Value.GetBoolean());
            Assert.False(entry.Value);
            Assert.Equal(0, Volatile.Read(ref notifications));
            Assert.Equal(external, ReadConfig(config.ConfigFilePath));
            Assert.Contains(_errors, error => error.Contains("Save failed", StringComparison.Ordinal));
        }
        finally
        {
            lifetime.Close();
            await lifetime.Completion;
        }
    }

    [Fact]
    public async Task LoaderReusesThePageAndIgnoresPreviousGenerationEditsAfterHotReload()
    {
        using var ui = new TestUi(_channel);
        var root = Path.Combine(_directory, "F4ForgeNet");
        Directory.CreateDirectory(root);
        foreach (var assembly in new[] { "Fixture.dll", "FixtureDependency.dll" })
        {
            File.Copy(Path.Combine(AppContext.BaseDirectory, assembly), Path.Combine(root, assembly));
        }
        File.WriteAllText(Path.Combine(root, "config-test"), "");
        File.WriteAllText(Path.Combine(root, "hot-reload-test"), "");

        var menu = new ConfigurationMenu(_channel, _errors.Enqueue);
        await using var loader = new PluginLoader(_channel, _channel, _channel.Serializer, _errors.Enqueue,
            hotReload: true, configurationMenu: menu);
        loader.LoadDirectory(root);
        var registered = Assert.Single(ui.Pages.Values);
        Assert.Equal("Fixture", ui.Labels[registered.Owner]);
        await WaitAsync(() => ui.Pages[registered.Owner].Fields is { Length: 1 });
        var first = Assert.Single(ui.Pages.Values);
        var old = Assert.Single(first.Fields!);
        Assert.Equal("choice", old.Type);
        ui.RegistrationClosed = true;

        File.WriteAllText(Path.Combine(root, "Fixture.pdb"), "New deployment.");
        await WaitAsync(() => ui.Pages.TryGetValue(first.Owner, out var page) &&
            page.Fields is { Length: 1 } && page.Fields[0].Id != old.Id);
        var replacement = Assert.Single(ui.Pages.Values);
        var current = Assert.Single(replacement.Fields!);
        var configPath = _channel.Call<string>("fixture.config-path", null);

        ui.Edit(first, old, "1");
        ui.Edit(replacement, current, "0");
        ui.Edit(replacement, current, "1");
        await WaitAsync(() => _channel.Call<string>("fixture.config-changes", null) == "1/1");
        Assert.Equal("Read, Write", _channel.Call<string>("fixture.config-mode", null));
        Assert.Contains("Mode = Read, Write", ReadConfig(configPath));
        Assert.Equal(new[] { first.Owner }, ui.Released.ToArray());
        Assert.Empty(_errors);
    }

    private static string ReadConfig(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static async Task WaitAsync(Func<bool> condition)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while (!condition())
        {
            await Task.Delay(25, timeout.Token);
        }
    }

    public void Dispose()
    {
        try
        {
            _channel.DetachTransport();
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, recursive: true);
            }
        }
        finally
        {
            Destroy();
        }
    }

    private sealed class TestUi : IDisposable
    {
        private readonly NativeChannel _channel;
        private readonly IDisposable[] _registrations;
        private readonly HashSet<string> _registered = new(StringComparer.Ordinal);
        internal volatile bool RegistrationClosed;
        internal ConcurrentDictionary<string, string> Labels { get; } = new();
        internal ConcurrentDictionary<string, PageRequest> Pages { get; } = new();
        internal ConcurrentQueue<PageRequest> Updates { get; } = new();
        internal ConcurrentQueue<string> Released { get; } = new();

        internal TestUi(NativeChannel channel)
        {
            _channel = channel;
            _registrations =
            [
                channel.Register<object?, object>("dmui.status", _ => RegistrationClosed
                    ? new { State = "connected", RegistrationOpen = false }
                    : new { State = "pending", RegistrationOpen = false }),
                channel.Register<ClientRequest, bool>("dmui.client.register", client =>
                    Labels.GetOrAdd(client.Owner, client.Label) == client.Label),
                channel.Register<PageRequest, bool>("dmui.page.register", page =>
                {
                    if (RegistrationClosed && !_registered.Contains(page.Owner))
                    {
                        return false;
                    }
                    _registered.Add(page.Owner);
                    Pages[page.Owner] = page;
                    return true;
                }),
                channel.Register<PageRequest, bool>("dmui.page.update", page =>
                {
                    Pages[page.Owner] = page;
                    Updates.Enqueue(page);
                    return true;
                }),
                channel.Register<ClientRequest, bool>("dmui.client.release", client =>
                {
                    Pages.TryRemove(client.Owner, out _);
                    Released.Enqueue(client.Owner);
                    return true;
                })
            ];
        }

        internal void Edit(PageRequest page, Field field, object value) =>
            _channel.Publish("dmui.setting.changed", new { page.Owner, Page = page.Id, Setting = field.Id, Value = value });

        public void Dispose()
        {
            foreach (var registration in _registrations)
            {
                registration.Dispose();
            }
        }
    }

    private sealed record ClientRequest(string Owner, string Label);
    private sealed record PageRequest(string Owner, string Id, Field[]? Fields);
    private sealed record Field(string Id, string Label, string Type, JsonElement Value, JsonElement? Min);
}
