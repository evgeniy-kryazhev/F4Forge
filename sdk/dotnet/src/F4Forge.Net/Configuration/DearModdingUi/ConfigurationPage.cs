using F4Forge.Net.Interop;
using F4Forge.Net.Plugins;
using F4Forge.Net.UI.DearModdingUi;
using F4Forge.Net.UI.DearModdingUi.Commands;
using F4Forge.Net.UI.DearModdingUi.Events;

namespace F4Forge.Configuration.DearModdingUi;

internal sealed class ConfigurationPage(ConfigurationMenu menu, NativeChannel channel, ConfigStore config,
    PluginLifetime lifetime, ConfigurationMenu.PageRegistration registration, Action<string> report) : IDisposable
{
    private const int MaximumFields = 128;
    private const int MaximumFieldBytes = 900 * 1024;
    private readonly string _generation = Guid.NewGuid().ToString("N");
    private readonly object _gate = new();
    private readonly Queue<SettingChangedEvent> _edits = new();
    private ConfigurationControl[] _displayed = [];
    private IDisposable? _subscription;
    private bool _registered;
    private bool _refresh;
    private bool _scheduled;
    private int _disposed;

    internal void Register()
    {
        menu.Execute(new RegisterClient(registration.Owner, registration.ClientLabel));
        _registered = true;
        if (registration.Category is { } category)
        {
            menu.Execute(new RegisterCategory(registration.Owner, category.Id, category.Label));
        }
        _displayed = ReadControls();
        menu.Execute(new RegisterPage(registration.Owner, registration.Id, registration.Label, registration.Summary,
            registration.Category?.Id ?? "", ReadFields(_displayed)));
        config.SettingBound += OnConfigChanged;
        config.SettingChanged += OnConfigChanged;
        _subscription = channel.Subscribe<SettingChangedEvent>(SettingChangedEvent.EventName, OnUiChanged);
    }

    internal void Refresh()
    {
        lock (_gate)
        {
            _refresh = true;
            Schedule();
        }
    }

    private void OnConfigChanged(object? sender, EventArgs args) => Refresh();

    private void OnUiChanged(SettingChangedEvent change)
    {
        if (change.Owner != registration.Owner || change.Page != registration.Id ||
            !change.Setting.StartsWith(_generation, StringComparison.Ordinal))
        {
            return;
        }
        lock (_gate)
        {
            if (_disposed != 0)
            {
                return;
            }
            _edits.Enqueue(change);
            Schedule();
        }
    }

    private void Schedule()
    {
        if (_scheduled || _disposed != 0)
        {
            return;
        }
        try
        {
            _scheduled = true;
            _ = lifetime.Run(() => Task.Run(ProcessUpdates));
        }
        catch (ObjectDisposedException)
        {
            _scheduled = false;
        }
    }

    private void ProcessUpdates()
    {
        while (!lifetime.Token.IsCancellationRequested)
        {
            SettingChangedEvent[] edits;
            lock (_gate)
            {
                if (_edits.Count == 0 && !_refresh)
                {
                    _scheduled = false;
                    return;
                }
                edits = _edits.ToArray();
                _edits.Clear();
                _refresh = false;
            }

            try
            {
                var forceRefresh = false;
                foreach (var edit in edits)
                {
                    lifetime.Token.ThrowIfCancellationRequested();
                    forceRefresh |= ApplyEdit(edit);
                }
                PublishFields(forceRefresh);
            }
            catch (Exception) when (lifetime.Token.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                report($"Could not update settings page for '{config.StorageName}': {exception.Message}");
            }
        }
    }

    private bool ApplyEdit(SettingChangedEvent edit)
    {
        var control = Array.Find(_displayed, item => item.Field.Id == edit.Setting);
        if (control is null)
        {
            return false;
        }
        try
        {
            var value = control.ReadEdit(edit.Value, channel.Serializer);
            // DMUI already displays accepted edits. Publishing identical fields
            // would invalidate any other input still pending in the renderer.
            if (config.TrySaveValue(control.Entry, control.Current, value))
            {
                control.Current = value;
                return false;
            }
            return true;
        }
        catch (Exception exception) when (!lifetime.Token.IsCancellationRequested)
        {
            report($"Could not edit {control.Entry.Definition}: {exception.Message}");
            return true;
        }
    }

    private void PublishFields(bool force)
    {
        if (!menu.ReadStatus().CanUpdate)
        {
            return;
        }

        var controls = ReadControls();
        if (force || FieldsChanged(controls))
        {
            lifetime.Token.ThrowIfCancellationRequested();
            menu.Execute(new UpdatePage(registration.Owner, registration.Id, ReadFields(controls)));
            _displayed = controls;
        }
    }

    private ConfigurationControl[] ReadControls()
    {
        var controls = new List<ConfigurationControl>();
        var bytes = 0;
        foreach (var entry in config.GetEntries().OrderBy(entry => entry.Definition.Section, StringComparer.Ordinal)
                     .ThenBy(entry => entry.Definition.Key, StringComparer.Ordinal))
        {
            var control = ConfigurationControl.Create(entry, _generation);
            if (control is null)
            {
                continue;
            }
            bytes += channel.Serializer.Serialize(control.Field).Length;
            if (controls.Count == MaximumFields || bytes > MaximumFieldBytes)
            {
                break;
            }
            controls.Add(control);
        }

        return controls.ToArray();
    }

    private static DearModdingUiField[] ReadFields(ConfigurationControl[] controls) =>
        controls.Select(control => control.Field).ToArray();

    private bool FieldsChanged(ConfigurationControl[] controls)
    {
        if (controls.Length != _displayed.Length)
        {
            return true;
        }
        for (var index = 0; index < controls.Length; index++)
        {
            if (!controls[index].HasSameField(_displayed[index]))
            {
                return true;
            }
        }
        return false;
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }
        config.SettingChanged -= OnConfigChanged;
        config.SettingBound -= OnConfigChanged;
        try
        {
            _subscription?.Dispose();
        }
        finally
        {
            if (_registered)
            {
                try
                {
                    menu.Execute(new ReleaseClient(registration.Owner));
                }
                catch (Exception exception)
                {
                    report($"Could not release settings page for '{config.StorageName}': {exception.Message}");
                }
            }
        }
    }
}
