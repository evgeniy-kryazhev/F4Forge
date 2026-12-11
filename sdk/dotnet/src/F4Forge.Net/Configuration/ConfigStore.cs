using System.Text;
using F4Forge.Net.Plugins;

namespace F4Forge.Configuration;

/// <summary>Holds the typed settings belonging to one plugin and coordinates their persistence.</summary>
public abstract class ConfigStore : IDisposable
{
    internal readonly record struct StoredValue(string Text, string Location);

    private const int RevisionAttempts = 8;
    private static readonly ConfigDescription EmptyDescription = new("");
    private readonly object _gate = new();
    private readonly object _saveGate = new();
    private readonly Action<string> _report;
    private readonly PluginLifetime? _lifetime;
    private readonly Dictionary<ConfigDefinition, ConfigEntryBase> _entries = [];
    private IReadOnlyDictionary<ConfigDefinition, StoredValue> _raw = new Dictionary<ConfigDefinition, StoredValue>();
    private byte[]? _snapshot;
    private long _revision;
    private bool _canSave = true;
    private bool _saveOnConfigSet = true;
    private bool _saveAtStart;
    private bool _started;
    private bool _disposed;
    private IDisposable? _changeMonitor;
    private EventHandler<SettingChangedEventArgs>? _settingChanged;
    private EventHandler<EventArgs>? _configReloaded;
    private EventHandler<EventArgs>? _settingBound;

    internal ConfigStore(string storageName, Action<string> report, PluginLifetime? lifetime = null)
    {
        StorageName = storageName;
        _report = report;
        _lifetime = lifetime;
    }

    internal string StorageName { get; }

    internal void Initialize()
    {
        try
        {
            if (ReadSnapshot() is { } bytes)
            {
                _raw = DecodeSnapshot(bytes);
                _snapshot = bytes;
            }
        }
        catch (Exception exception) when (IsStorageFailure(exception))
        {
            _canSave = false;
            Report($"Initial load failed: {exception.Message}");
        }
    }

    /// <summary>Gets or sets whether changing a setting in code also saves the configuration. The default is true.</summary>
    /// <remarks>Automatic saves during plugin startup are combined when startup completes.</remarks>
    public bool SaveOnConfigSet
    {
        get
        {
            lock (_gate)
            {
                ThrowIfDisposed();
                return _saveOnConfigSet;
            }
        }
        set
        {
            lock (_gate)
            {
                ThrowIfDisposed();
                _saveOnConfigSet = value;
            }
        }
    }

    /// <summary>Occurs for each setting whose value actually changed.</summary>
    /// <remarks>Handlers are synchronous and run on the caller's thread or the automatic reload worker.</remarks>
    public event EventHandler<SettingChangedEventArgs> SettingChanged
    {
        add => AddHandler(ref _settingChanged, value);
        remove => RemoveHandler(ref _settingChanged, value);
    }

    /// <summary>Occurs after a changed snapshot or changed settings have been successfully applied by a reload.</summary>
    /// <remarks>Automatic reloads raise this event on a worker; use the game-thread dispatcher for game operations.</remarks>
    public event EventHandler<EventArgs> ConfigReloaded
    {
        add => AddHandler(ref _configReloaded, value);
        remove => RemoveHandler(ref _configReloaded, value);
    }

    internal event EventHandler<EventArgs> SettingBound
    {
        add => AddHandler(ref _settingBound, value);
        remove => RemoveHandler(ref _settingBound, value);
    }

    internal ConfigEntryBase[] GetEntries()
    {
        lock (_gate)
        {
            ThrowIfDisposed();
            return _entries.Values.ToArray();
        }
    }

    /// <summary>Binds a setting with optional human-readable text.</summary>
    /// <typeparam name="T">The setting type.</typeparam>
    /// <param name="section">The case-sensitive section name.</param>
    /// <param name="key">The case-sensitive setting name.</param>
    /// <param name="defaultValue">The value used when the setting is absent.</param>
    /// <param name="description">Optional human-readable text for the setting.</param>
    /// <returns>The new entry, or the existing entry of the same type.</returns>
    public ConfigEntry<T> Bind<T>(string section, string key, T defaultValue, string description = "") =>
        Bind(new ConfigDefinition(section, key), defaultValue, new ConfigDescription(description));

    /// <summary>Binds a setting with metadata and optional validation.</summary>
    /// <typeparam name="T">The setting type.</typeparam>
    /// <param name="section">The case-sensitive section name.</param>
    /// <param name="key">The case-sensitive setting name.</param>
    /// <param name="defaultValue">The value used when the setting is absent.</param>
    /// <param name="description">The metadata for the setting.</param>
    /// <returns>The new entry, or the existing entry of the same type.</returns>
    public ConfigEntry<T> Bind<T>(string section, string key, T defaultValue, ConfigDescription description) =>
        Bind(new ConfigDefinition(section, key), defaultValue, description);

    /// <summary>Binds a setting by its definition.</summary>
    /// <typeparam name="T">The setting type.</typeparam>
    /// <param name="definition">The section and key.</param>
    /// <param name="defaultValue">The value used when the setting is absent.</param>
    /// <param name="description">The optional metadata for the setting.</param>
    /// <returns>The new entry, or the existing entry of the same type.</returns>
    /// <exception cref="InvalidOperationException">The definition is already bound to another type.</exception>
    /// <exception cref="NotSupportedException">The type is not supported by the configuration API.</exception>
    /// <exception cref="ArgumentException">The validator has the wrong type or rejects the default value.</exception>
    public ConfigEntry<T> Bind<T>(ConfigDefinition definition, T defaultValue, ConfigDescription? description = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        using var operation = _lifetime?.Enter();
        lock (_gate)
        {
            ThrowIfDisposed();
            if (Find<T>(definition) is { } existing)
            {
                return existing;
            }
        }
        if (!ConfigValue.Supports(typeof(T)))
        {
            throw new NotSupportedException($"Configuration settings do not support {typeof(T)}.");
        }
        description ??= EmptyDescription;
        var rule = description.AcceptableValues;
        if (rule is not null && rule.ValueType != typeof(T))
        {
            throw new ArgumentException($"The validator for {definition} must accept {typeof(T)}, not {rule.ValueType}.", nameof(description));
        }
        var entry = new ConfigEntry<T>(this, definition, defaultValue, description, rule?.GetDescription());
        if (entry.Validate(defaultValue) is { } defaultError)
        {
            throw new ArgumentException($"Invalid default for {definition}: {defaultError}", nameof(defaultValue));
        }
        while (true)
        {
            IReadOnlyDictionary<ConfigDefinition, StoredValue> raw;
            lock (_gate)
            {
                ThrowIfDisposed();
                if (Find<T>(definition) is { } existing)
                {
                    return existing;
                }
                raw = _raw;
            }
            string? loadError = null;
            if (raw.TryGetValue(definition, out var saved))
            {
                try
                {
                    entry.CurrentValue = ReadEntry(entry, saved);
                }
                catch (FormatException exception)
                {
                    loadError = exception.Message;
                }
            }
            lock (_gate)
            {
                ThrowIfDisposed();
                if (Find<T>(definition) is { } existing)
                {
                    return existing;
                }
                if (!ReferenceEquals(raw, _raw))
                {
                    entry.CurrentValue = defaultValue;
                    continue;
                }
                _entries.Add(definition, entry);
                _revision++;
                _canSave &= loadError is null;
            }
            if (loadError is not null)
            {
                Report($"Using the default for {definition}. {loadError}");
            }
            Publish(this, EventArgs.Empty, ref _settingBound);
            return entry;
        }
    }

    /// <summary>Atomically saves the current settings and any previously loaded unbound values.</summary>
    /// <returns>True if saved or already up to date; false if a storage error or external edit prevents saving.</returns>
    /// <remarks>A snapshot that has failed validation is left untouched until it can be reloaded successfully.</remarks>
    public bool Save()
    {
        using var operation = _lifetime?.Enter();
        lock (_gate)
        {
            ThrowIfDisposed();
        }
        return SaveSafely();
    }

    /// <summary>Reads and validates the whole snapshot before replacing the values of any bound settings.</summary>
    /// <returns>True if the snapshot was accepted; false if the previous state was retained after an error.</returns>
    /// <remarks>Missing settings use their defaults. A missing snapshot leaves the current settings in place.</remarks>
    public bool Reload()
    {
        using var operation = _lifetime?.Enter();
        lock (_gate)
        {
            ThrowIfDisposed();
        }
        try
        {
            return ReloadSnapshot(null, default);
        }
        catch (Exception exception) when (IsStorageFailure(exception))
        {
            Report($"Reload failed: {exception.Message}");
            return false;
        }
    }

    /// <summary>Stops automatic reload and releases settings and event subscriptions. Already started handlers may finish.</summary>
    public void Dispose()
    {
        IDisposable? monitor;
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            monitor = _changeMonitor;
            _changeMonitor = null;
            foreach (var entry in _entries.Values)
            {
                entry.ChangedHandlers = null;
            }
            _entries.Clear();
            _settingChanged = null;
            _configReloaded = null;
            _settingBound = null;
        }
        monitor?.Dispose();
    }

    internal void Start()
    {
        using var operation = _lifetime?.Enter();
        bool save;
        lock (_gate)
        {
            if (_disposed || _started)
            {
                return;
            }
            _started = true;
            save = _canSave && (_snapshot is null || _saveAtStart || _entries.Keys.Any(key => !_raw.ContainsKey(key)));
        }
        if (save)
        {
            SaveSafely();
        }
        IDisposable? monitor = null;
        try
        {
            monitor = StartChangeMonitor(_lifetime);
            lock (_gate)
            {
                if (!_disposed)
                {
                    _changeMonitor = monitor;
                    monitor = null;
                }
            }
        }
        catch (Exception exception) when (IsStorageFailure(exception))
        {
            Report($"Could not start automatic reload: {exception.Message}");
        }
        finally
        {
            monitor?.Dispose();
        }
    }

    internal abstract byte[]? ReadSnapshot();

    internal abstract IReadOnlyDictionary<ConfigDefinition, StoredValue> DecodeSnapshot(byte[] bytes);

    internal abstract byte[] EncodeSnapshot(IReadOnlyDictionary<ConfigDefinition, StoredValue> raw,
        IEnumerable<ConfigEntryBase> entries);

    // The backend stages the write, then invokes commit to verify and publish it.
    internal abstract bool WriteSnapshot(byte[] bytes, byte[]? expected, Func<Action, bool> commit);

    internal virtual IDisposable? StartChangeMonitor(PluginLifetime? lifetime) => null;

    internal void AddHandler<T>(ref EventHandler<T>? handlers, EventHandler<T>? handler)
    {
        lock (_gate)
        {
            ThrowIfDisposed();
            handlers += handler;
        }
    }

    internal void RemoveHandler<T>(ref EventHandler<T>? handlers, EventHandler<T>? handler)
    {
        lock (_gate)
        {
            handlers -= handler;
        }
    }

    internal object? GetValue(ConfigEntryBase entry)
    {
        lock (_gate)
        {
            ThrowIfDisposed();
            return entry.CurrentValue;
        }
    }

    internal void SetValue(ConfigEntryBase entry, object? value)
    {
        using var operation = _lifetime?.Enter();
        lock (_gate)
        {
            ThrowIfDisposed();
            if (ConfigValue.Equal(entry.CurrentValue, value))
            {
                return;
            }
        }
        if (entry.Validate(value) is { } error)
        {
            Report($"{entry.Definition}: {error}");
            return;
        }
        bool save;
        lock (_gate)
        {
            ThrowIfDisposed();
            if (ConfigValue.Equal(entry.CurrentValue, value))
            {
                return;
            }
            entry.CurrentValue = value;
            _revision++;
            save = _saveOnConfigSet && _started;
            _saveAtStart |= _saveOnConfigSet && !_started;
        }
        if (save)
        {
            SaveSafely();
        }
        PublishChange(entry);
    }

    // Menu edits are explicit saves, even when the plugin disables automatic saves.
    // On failure the plugin keeps its previous value and receives no change event.
    internal bool TrySaveValue(ConfigEntryBase entry, object? previous, object? value)
    {
        using var operation = _lifetime?.Enter();
        if (!ConfigValue.Equal(previous, GetValue(entry)))
        {
            return false;
        }
        if (ConfigValue.Equal(previous, value))
        {
            return true;
        }
        if (entry.Validate(value) is { } error)
        {
            Report($"{entry.Definition}: {error}");
            return false;
        }
        if (!SaveSafely(new PendingEdit(entry, previous, value)))
        {
            return false;
        }
        PublishChange(entry);
        return true;
    }

    private ConfigEntry<T>? Find<T>(ConfigDefinition definition)
    {
        if (!_entries.TryGetValue(definition, out var entry))
        {
            return null;
        }
        return entry as ConfigEntry<T> ?? throw new InvalidOperationException(
            $"Setting {definition} is already bound as {entry.SettingType}; it cannot be bound as {typeof(T)}.");
    }

    private bool SaveSafely(PendingEdit? edit = null)
    {
        try
        {
            lock (_saveGate)
            {
                for (var attempt = 0; attempt < RevisionAttempts; attempt++)
                {
                    if (TrySave(edit))
                    {
                        return true;
                    }
                }
            }
            Report("Save skipped because settings kept changing.");
        }
        catch (Exception exception) when (IsStorageFailure(exception))
        {
            Report($"Save failed: {exception.Message}");
        }
        catch (ObjectDisposedException)
        {
            // Disposal won the race with a save already in progress.
        }
        return false;
    }

    private bool TrySave(PendingEdit? edit)
    {
        const string changed = "The configuration source changed; reload it before saving.";
        byte[] bytes;
        byte[]? expected;
        long revision;
        lock (_gate)
        {
            ThrowIfDisposed();
            if (!_canSave)
            {
                throw new FormatException("The configuration source must be corrected and reloaded before it can be saved.");
            }
            expected = _snapshot;
            revision = _revision;
            bytes = EncodeForSave(edit);
        }
        VerifySnapshot(expected, changed);
        if (SnapshotsEqual(bytes, expected))
        {
            return edit is null || Commit(static () => { });
        }
        return WriteSnapshot(bytes, expected, Commit);

        bool Commit(Action publish)
        {
            VerifySnapshot(expected, changed);
            lock (_gate)
            {
                ThrowIfDisposed();
                if (revision != _revision)
                {
                    return false;
                }
                if (edit is not null)
                {
                    _lifetime?.Token.ThrowIfCancellationRequested();
                }
                publish();
                if (edit is not null)
                {
                    edit.Entry.CurrentValue = edit.Value;
                }
                _snapshot = bytes;
                _revision++;
                return true;
            }
        }
    }

    private byte[] EncodeForSave(PendingEdit? edit)
    {
        if (edit is null)
        {
            return EncodeSnapshot(_raw, _entries.Values);
        }

        var entry = edit.Entry;
        if (!ConfigValue.Equal(entry.CurrentValue, edit.Previous))
        {
            throw new IOException($"Setting {entry.Definition} changed before the menu edit could be saved.");
        }
        // Only the encoder sees the pending value; the live value is committed after publication.
        entry.CurrentValue = edit.Value;
        try
        {
            return EncodeSnapshot(_raw, _entries.Values);
        }
        finally
        {
            entry.CurrentValue = edit.Previous;
        }
    }

    private void VerifySnapshot(byte[]? expected, string message)
    {
        if (!SnapshotsEqual(expected, ReadSnapshot()))
        {
            throw new IOException(message);
        }
    }

    internal bool ReloadSnapshot(byte[]? observed, CancellationToken token)
    {
        for (var attempt = 0; attempt < RevisionAttempts; attempt++)
        {
            long revision;
            byte[]? previous;
            ConfigEntryBase[] entries;
            lock (_gate)
            {
                if (_disposed)
                {
                    return false;
                }
                revision = _revision;
                previous = _snapshot;
                entries = _entries.Values.ToArray();
            }
            var bytes = ReadSnapshot() ?? throw new IOException("The configuration source is missing.");
            if (observed is not null)
            {
                if (!SnapshotsEqual(observed, bytes))
                {
                    throw new IOException("The configuration source is still changing.");
                }
                if (SnapshotsEqual(previous, bytes))
                {
                    return true; // Own saves and duplicate watcher events.
                }
            }
            var raw = DecodeSnapshot(bytes);
            var values = new object?[entries.Length];
            for (var index = 0; index < entries.Length; index++)
            {
                token.ThrowIfCancellationRequested();
                var entry = entries[index];
                values[index] = raw.TryGetValue(entry.Definition, out var value)
                    ? ReadEntry(entry, value) : entry.DefaultValue;
            }
            VerifySnapshot(bytes, "The configuration source changed while it was being validated.");
            token.ThrowIfCancellationRequested();
            List<ConfigEntryBase> changed = [];
            lock (_gate)
            {
                if (_disposed)
                {
                    return false;
                }
                if (revision != _revision)
                {
                    continue; // A concurrent bind, assignment, reload or save invalidated the snapshot.
                }
                for (var index = 0; index < entries.Length; index++)
                {
                    var entry = entries[index];
                    if (!ConfigValue.Equal(entry.CurrentValue, values[index]))
                    {
                        entry.CurrentValue = values[index];
                        changed.Add(entry);
                    }
                }
                _snapshot = bytes;
                _raw = raw;
                _canSave = true;
                _revision++;
            }
            foreach (var entry in changed)
            {
                PublishChange(entry);
            }
            if (changed.Count != 0 || !SnapshotsEqual(previous, bytes))
            {
                Publish(this, EventArgs.Empty, ref _configReloaded);
            }
            return true;
        }
        throw new IOException("Reload skipped because settings kept changing.");
    }

    private static object? ReadEntry(ConfigEntryBase entry, StoredValue saved)
    {
        object? value;
        try
        {
            value = ConfigValue.Parse(entry.SettingType, saved.Text);
        }
        catch (Exception exception) when (exception is FormatException or ArgumentException or OverflowException)
        {
            throw new FormatException($"{saved.Location}, {entry.Definition}: expected {entry.SettingType.Name}. {exception.Message}", exception);
        }
        if (entry.Validate(value) is { } error)
        {
            throw new FormatException($"{saved.Location}, {entry.Definition}: {error}");
        }
        return value;
    }

    private void PublishChange(ConfigEntryBase entry)
    {
        var args = new SettingChangedEventArgs(entry);
        Publish(entry, args, ref entry.ChangedHandlers);
        Publish(this, args, ref _settingChanged);
    }

    private void Publish<T>(object sender, T args, ref EventHandler<T>? handlers)
    {
        EventHandler<T>? snapshot;
        lock (_gate)
        {
            snapshot = handlers;
        }
        if (snapshot is null)
        {
            return;
        }
        foreach (var handler in snapshot.GetInvocationList())
        {
            lock (_gate)
            {
                if (_disposed)
                {
                    return;
                }
            }
            try
            {
                ((EventHandler<T>)handler)(sender, args);
            }
            catch (Exception exception)
            {
                Report($"Configuration event handler failed: {exception}");
            }
        }
    }

    internal void Report(string message)
    {
        try
        {
            _report($"Configuration '{StorageName}': {message}");
        }
        catch
        {
            // Diagnostics must not interrupt settings or shutdown.
        }
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);

    private static bool SnapshotsEqual(byte[]? first, byte[]? second) =>
        first is null ? second is null : second is not null && first.AsSpan().SequenceEqual(second);

    internal static bool IsStorageFailure(Exception exception) => exception is IOException or UnauthorizedAccessException
        or FormatException or DecoderFallbackException or EncoderFallbackException;

    private sealed record PendingEdit(ConfigEntryBase Entry, object? Previous, object? Value);
}
