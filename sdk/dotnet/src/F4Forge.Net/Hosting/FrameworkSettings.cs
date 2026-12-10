using F4Forge.Configuration;
using F4Forge.Net.Interop;
using F4Forge.Net.Messaging;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Hosting;

internal sealed class FrameworkSettings : IDisposable
{
    private const string Owner = "f4forge";
    private const string Category = "development";
    private const string Page = "hot-reload";
    private const string Control = "plugin-hot-reload";
    private const string Description = "Reload managed plugin DLLs in development mode. Changes require restarting Fallout 4.";

    private readonly NativeChannel _channel;
    private readonly Action<string> _log;
    private readonly PluginLifetime _lifetime;
    private readonly FileConfigStore _config;
    private readonly ConfigEntry<bool> _hotReload;
    private readonly bool _forceHotReload;
    private readonly object _saveGate = new();
    private Task _pendingSave = Task.CompletedTask;

    internal FrameworkSettings(string directory, NativeChannel channel, Action<string> log, bool forceHotReload)
    {
        _channel = channel;
        _log = log;
        _forceHotReload = forceHotReload;
        _lifetime = new PluginLifetime(log);
        _config = new FileConfigStore(Path.Combine(directory, "Framework.cfg"), log, _lifetime)
        {
            SaveOnConfigSet = false
        };
        try
        {
            _lifetime.Own(_config);
            _hotReload = _config.Bind("Development", "PluginHotReload", false, Description);
            PluginHotReloadEnabled = forceHotReload || _hotReload.Value;
            // This is a startup setting. Read external file edits on the next launch.
            if (!File.Exists(_config.ConfigFilePath))
            {
                _config.Save();
            }
            RegisterPage();
        }
        catch
        {
            _lifetime.Close();
            throw;
        }
    }

    internal bool PluginHotReloadEnabled { get; }
    internal Task Completion => _lifetime.Completion;

    private void RegisterPage()
    {
        IDisposable? release = null;
        try
        {
            var status = _channel.Call<UiStatus>("dmui.status", null);
            // During SDK startup the native module accepts declarations before DMUI connects.
            if (status.State != "pending" && !status.RegistrationOpen)
            {
                return;
            }

            CallUi("dmui.client.register", new { Owner, Label = "F4Forge" });
            release = _lifetime.Own(ReleasePage);
            CallUi("dmui.category.register", new { Owner, Id = Category, Label = "Development" });
            CallUi("dmui.page.register", new
            {
                Owner,
                Id = Page,
                Category,
                Label = "Hot Reload",
                Summary = _forceHotReload ? Description + " F4FORGE_HOT_RELOAD=1 currently forces this option on." : Description,
                Fields = Fields()
            });
            _lifetime.Own(_channel.Subscribe<UiChange>("dmui.setting.changed", OnSettingChanged));
        }
        catch (MessageException exception) when (exception.Code == "method_not_found" && release is null)
        {
            // Some hosts do not include the optional native UI component.
        }
        catch (Exception exception)
        {
            release?.Dispose();
            _log($"Could not register the F4Forge settings page: {exception.Message}");
        }
    }

    private HotReloadField[] Fields() =>
    [
        new(Control, _forceHotReload
            ? "Managed plugin hot reload (forced on by environment)"
            : "Managed plugin hot reload (restart required)", "bool", _hotReload.Value)
    ];

    private void OnSettingChanged(UiChange change)
    {
        if (change.Owner != Owner || change.Page != Page || change.Setting != Control)
        {
            return;
        }

        // Preserve click order and keep file I/O off the game thread.
        lock (_saveGate)
        {
            var previous = _pendingSave;
            try
            {
                _pendingSave = _lifetime.Run(() => Task.Run(() => SaveAsync(previous, change.Value)));
            }
            catch (ObjectDisposedException)
            {
                // Shutdown won the race with the notification.
            }
        }
    }

    private async Task SaveAsync(Task previous, object? value)
    {
        await previous.ConfigureAwait(false);
        try
        {
            _lifetime.Token.ThrowIfCancellationRequested();
            var serializer = _channel.Serializer;
            var requested = serializer.Deserialize<bool>(serializer.Serialize(value));
            var saved = _hotReload.Value;
            _hotReload.Value = requested;
            if (!_config.Save())
            {
                _hotReload.Value = saved;
                CallUi("dmui.page.update", new { Owner, Id = Page, Fields = Fields() });
            }
        }
        catch (OperationCanceledException) when (_lifetime.Token.IsCancellationRequested)
        {
        }
        catch (ObjectDisposedException) when (_lifetime.Token.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            _log($"Could not update the F4Forge hot reload setting: {exception.Message}");
        }
    }

    private void ReleasePage()
    {
        try
        {
            CallUi("dmui.client.release", new { Owner });
        }
        catch (Exception exception)
        {
            _log($"Could not release the F4Forge settings page: {exception.Message}");
        }
    }

    private void CallUi(string method, object arguments)
    {
        if (!_channel.Call<bool>(method, arguments))
        {
            throw new InvalidOperationException($"Dear Modding UI declined '{method}'.");
        }
    }

    public void Dispose() => _lifetime.Close();

    private sealed record UiStatus(string State, bool RegistrationOpen);
    private sealed record UiChange(string Owner, string Page, string Setting, object? Value);
    private sealed record HotReloadField(string Id, string Label, string Type, bool Value);
}
