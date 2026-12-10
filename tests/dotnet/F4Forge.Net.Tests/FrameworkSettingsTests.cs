using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using F4Forge.Net.Hosting;
using F4Forge.Net.Interop;

namespace F4Forge.Net.Tests;

public sealed partial class FrameworkSettingsTests : IDisposable
{
    private readonly NativeChannel _channel = new(Create());
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "F4ForgeTests", Guid.NewGuid().ToString("N"));
    private readonly ConcurrentQueue<string> _messages = new();
    private string SettingsPath => Path.Combine(_directory, "Framework.cfg");

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    [Theory]
    [InlineData(null, false, false)]
    [InlineData(null, true, true)]
    [InlineData("true", false, true)]
    [InlineData("false", false, false)]
    [InlineData("invalid", false, false)]
    public void ReadsTheStartupSettingWithoutDearModdingUi(string? fileValue, bool force, bool enabled)
    {
        if (fileValue is not null)
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(SettingsPath, $"[Development]\nPluginHotReload = {fileValue}\n");
        }

        using var settings = Open(force);

        Assert.Equal(enabled, settings.PluginHotReloadEnabled);
        Assert.Contains($"PluginHotReload = {fileValue ?? "false"}", File.ReadAllText(SettingsPath));
        if (fileValue == "invalid")
        {
            Assert.Single(_messages);
        }
        else
        {
            Assert.Empty(_messages);
        }
    }

    [Fact]
    public async Task FrameworkPagePersistsEditsForTheNextLaunch()
    {
        using var ui = new TestUi(_channel);
        using var settings = Open();
        Assert.False(settings.PluginHotReloadEnabled);
        Assert.Equal(new[] { "client", "category", "page" }, ui.Calls.ToArray());
        var page = Assert.IsType<PageRequest>(ui.Page);
        Assert.Equal("f4forge", page.Owner);
        Assert.Equal("development", page.Category);
        Assert.Equal("hot-reload", page.Id);
        Assert.Contains("restarting Fallout 4", page.Summary);
        Assert.False(Assert.Single(page.Fields).Value);

        _channel.Publish("dmui.setting.changed", new { Owner = "other", Page = "hot-reload", Setting = "plugin-hot-reload", Value = "fast" });
        SetHotReload(true);
        await WaitForFileValueAsync("true");
        Assert.False(settings.PluginHotReloadEnabled);
        Assert.Empty(_messages);

        settings.Dispose();
        await settings.Completion.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Contains("release", ui.Calls);
        SetHotReload(false);

        using var restarted = Open();
        Assert.True(restarted.PluginHotReloadEnabled);
        Assert.True(Assert.Single(Assert.IsType<PageRequest>(ui.Page).Fields).Value);
    }

    [Fact]
    public async Task FailedSaveRestoresTheCheckboxWithoutOverwritingAnExternalEdit()
    {
        using var ui = new TestUi(_channel);
        using var settings = Open();
        const string external = "[Development]\nPluginHotReload = broken\n";
        File.WriteAllText(SettingsPath, external);

        SetHotReload(true);
        var corrected = await ui.Updated.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(Assert.Single(corrected.Fields).Value);
        Assert.Equal(external, File.ReadAllText(SettingsPath));
        Assert.Contains(_messages, message => message.Contains("Save failed", StringComparison.Ordinal));
    }

    private FrameworkSettings Open(bool force = false) => new(_directory, _channel, _messages.Enqueue, force);

    private void SetHotReload(bool value) => _channel.Publish("dmui.setting.changed",
        new { Owner = "f4forge", Page = "hot-reload", Setting = "plugin-hot-reload", Value = value });

    private async Task WaitForFileValueAsync(string value)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        while (true)
        {
            using (var stream = new FileStream(SettingsPath, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
            using (var reader = new StreamReader(stream))
            {
                if (reader.ReadToEnd().Contains($"PluginHotReload = {value}", StringComparison.Ordinal))
                {
                    return;
                }
            }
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
        private readonly IDisposable[] _registrations;

        internal TestUi(NativeChannel channel)
        {
            _registrations =
            [
                channel.Register<object?, object>("dmui.status", _ => new { State = "pending", RegistrationOpen = false }),
                channel.Register<object?, bool>("dmui.client.register", _ => Record("client")),
                channel.Register<object?, bool>("dmui.category.register", _ => Record("category")),
                channel.Register<PageRequest, bool>("dmui.page.register", request =>
                {
                    Page = request;
                    return Record("page");
                }),
                channel.Register<PageRequest, bool>("dmui.page.update", request =>
                {
                    Updated.TrySetResult(request);
                    return Record("update");
                }),
                channel.Register<object?, bool>("dmui.client.release", _ => Record("release"))
            ];
        }

        internal PageRequest? Page { get; private set; }
        internal ConcurrentQueue<string> Calls { get; } = new();
        internal TaskCompletionSource<PageRequest> Updated { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        private bool Record(string name)
        {
            Calls.Enqueue(name);
            return true;
        }

        public void Dispose()
        {
            foreach (var registration in _registrations)
            {
                registration.Dispose();
            }
        }
    }

    private sealed record PageRequest(string Owner, string Id, string Category, string Summary, Field[] Fields);
    private sealed record Field(string Id, string Label, string Type, bool Value);
}
