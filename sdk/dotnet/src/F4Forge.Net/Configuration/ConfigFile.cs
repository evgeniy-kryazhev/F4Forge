using System.Text;
using F4Forge.Net.Plugins;

namespace F4Forge.Configuration;

/// <summary>Holds the typed settings and persistent CFG file belonging to one plugin.</summary>
public sealed class ConfigFile : IDisposable
{
    private const int RevisionAttempts = 8;
    private static readonly ConfigDescription EmptyDescription = new("");
    private readonly object _gate = new();
    private readonly object _saveGate = new();
    private readonly Action<string> _report;
    private readonly PluginLifetime? _lifetime;
    private readonly Dictionary<ConfigDefinition, ConfigEntryBase> _entries = [];
    private Dictionary<ConfigDefinition, ConfigDocument.Value> _raw = [];
    private byte[]? _diskBytes;
    private long _revision;
    private bool _canSave = true;
    private bool _saveOnConfigSet = true;
    private bool _saveAtStart;
    private bool _started;
    private bool _disposed;
    private ConfigFileWatcher? _watcher;
    private EventHandler<SettingChangedEventArgs>? _settingChanged;
    private EventHandler<EventArgs>? _configReloaded;

    internal ConfigFile(string path, Action<string> report, PluginLifetime? lifetime = null)
    {
        ConfigFilePath = Path.GetFullPath(path);
        _report = report;
        _lifetime = lifetime;
        try
        {
            if (ConfigStorage.Read(ConfigFilePath) is { } bytes)
            {
                _raw = ConfigDocument.Parse(bytes);
                _diskBytes = bytes;
            }
        }
        catch (Exception exception) when (IsFileFailure(exception))
        {
            _canSave = false;
            Report($"Initial load failed: {exception.Message}");
        }
    }

    /// <summary>Gets the absolute path of the plugin's persistent configuration file.</summary>
    public string ConfigFilePath { get; }

    /// <summary>Gets or sets whether changing a setting in code also saves the file. The default is true.</summary>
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

    /// <summary>Occurs after a changed file snapshot or changed settings have been successfully applied by a reload.</summary>
    /// <remarks>Automatic reloads raise this event on a worker; use the game-thread dispatcher for game operations.</remarks>
    public event EventHandler<EventArgs> ConfigReloaded
    {
        add => AddHandler(ref _configReloaded, value);
        remove => RemoveHandler(ref _configReloaded, value);
    }

    /// <summary>Binds a setting with optional human-readable text.</summary>
    /// <typeparam name="T">The setting type.</typeparam>
    /// <param name="section">The case-sensitive section name.</param>
    /// <param name="key">The case-sensitive setting name.</param>
    /// <param name="defaultValue">The value used when the setting is absent.</param>
    /// <param name="description">Optional text for the generated CFG comments.</param>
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
    /// <exception cref="NotSupportedException">The type cannot be stored in a CFG file.</exception>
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
            Dictionary<ConfigDefinition, ConfigDocument.Value> raw;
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
            return entry;
        }
    }

    /// <summary>Atomically saves the current settings and any unbound values from the file.</summary>
    /// <returns>True if saved or already up to date; false if a file error or external edit prevents saving.</returns>
    /// <remarks>A file that has failed validation is left untouched until it can be reloaded successfully.</remarks>
    public bool Save()
    {
        using var operation = _lifetime?.Enter();
        lock (_gate)
        {
            ThrowIfDisposed();
        }
        return SaveSafely();
    }

    /// <summary>Reads and validates the whole CFG before replacing the values of any bound settings.</summary>
    /// <returns>True if the snapshot was accepted; false if the previous state was retained after an error.</returns>
    /// <remarks>Missing settings use their defaults. A missing file leaves the current settings in place.</remarks>
    public bool Reload()
    {
        using var operation = _lifetime?.Enter();
        lock (_gate)
        {
            ThrowIfDisposed();
        }
        try
        {
            return ReloadCore(null, default);
        }
        catch (Exception exception) when (IsFileFailure(exception))
        {
            Report($"Reload failed: {exception.Message}");
            return false;
        }
    }

    /// <summary>Stops automatic reload and releases settings and event subscriptions. Already started handlers may finish.</summary>
    public void Dispose()
    {
        ConfigFileWatcher? watcher;
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            watcher = _watcher;
            _watcher = null;
            foreach (var entry in _entries.Values)
            {
                entry.ChangedHandlers = null;
            }
            _entries.Clear();
            _settingChanged = null;
            _configReloaded = null;
        }
        watcher?.Dispose();
    }

    internal Task WatcherCompletion { get; private set; } = Task.CompletedTask;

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
            save = _canSave && (_diskBytes is null || _saveAtStart || _entries.Keys.Any(key => !_raw.ContainsKey(key)));
        }
        if (save)
        {
            SaveSafely();
        }
        ConfigFileWatcher? watcher = null;
        try
        {
            watcher = new ConfigFileWatcher(ConfigFilePath, WatchReloadAsync, _lifetime);
            lock (_gate)
            {
                if (!_disposed)
                {
                    _watcher = watcher;
                    WatcherCompletion = watcher.Completion;
                    watcher = null;
                }
            }
        }
        catch (Exception exception) when (IsFileFailure(exception))
        {
            Report($"Could not start automatic reload: {exception.Message}");
        }
        finally
        {
            watcher?.Dispose();
        }
    }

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

    private ConfigEntry<T>? Find<T>(ConfigDefinition definition)
    {
        if (!_entries.TryGetValue(definition, out var entry))
        {
            return null;
        }
        return entry as ConfigEntry<T> ?? throw new InvalidOperationException(
            $"Setting {definition} is already bound as {entry.SettingType}; it cannot be bound as {typeof(T)}.");
    }

    private bool SaveSafely()
    {
        try
        {
            lock (_saveGate)
            {
                for (var attempt = 0; attempt < RevisionAttempts; attempt++)
                {
                    if (TrySave())
                    {
                        return true;
                    }
                }
            }
            Report("Save skipped because settings kept changing.");
        }
        catch (Exception exception) when (IsFileFailure(exception))
        {
            Report($"Save failed: {exception.Message}");
        }
        catch (ObjectDisposedException)
        {
            // Disposal won the race with a save already in progress.
        }
        return false;
    }

    private bool TrySave()
    {
        byte[] bytes;
        byte[]? knownDisk;
        long revision;
        lock (_gate)
        {
            ThrowIfDisposed();
            if (!_canSave)
            {
                throw new FormatException("The file must be corrected and reloaded before it can be saved.");
            }
            knownDisk = _diskBytes;
            revision = _revision;
            bytes = ConfigDocument.Write(_raw, _entries.Values);
        }
        VerifyDisk(knownDisk, "The file changed on disk; reload it before saving.");
        if (ConfigStorage.Same(bytes, knownDisk))
        {
            return true;
        }
        var directory = ConfigStorage.EnsureDirectory(ConfigFilePath);
        string? staged = ConfigStorage.Stage(directory, bytes);
        try
        {
            VerifyDisk(knownDisk, "The file changed on disk; reload it before saving.");
            lock (_gate)
            {
                ThrowIfDisposed();
                if (revision != _revision)
                {
                    return false;
                }
                ConfigStorage.Publish(staged, ConfigFilePath, replace: knownDisk is not null);
                staged = null;
                _diskBytes = bytes;
                _revision++;
                return true;
            }
        }
        finally
        {
            if (staged is not null)
            {
                File.Delete(staged);
            }
        }
    }

    private void VerifyDisk(byte[]? knownDisk, string message)
    {
        if (!ConfigStorage.Same(knownDisk, ConfigStorage.Read(ConfigFilePath)))
        {
            throw new IOException(message);
        }
    }

    private async Task WatchReloadAsync(CancellationToken token)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                token.ThrowIfCancellationRequested();
                var observed = ConfigStorage.Read(ConfigFilePath) ?? throw new FileNotFoundException("The configuration file is missing.");
                await Task.Delay(TimeSpan.FromMilliseconds(125), token).ConfigureAwait(false);
                ReloadCore(observed, token);
                return;
            }
            catch (Exception exception) when (IsFileFailure(exception))
            {
                if (attempt == 4)
                {
                    Report($"Automatic reload failed: {exception.Message}");
                    return;
                }
                await Task.Delay(TimeSpan.FromMilliseconds(200), token).ConfigureAwait(false);
            }
        }
    }

    private bool ReloadCore(byte[]? observed, CancellationToken token)
    {
        for (var attempt = 0; attempt < RevisionAttempts; attempt++)
        {
            long revision;
            byte[]? knownDisk;
            ConfigEntryBase[] entries;
            lock (_gate)
            {
                if (_disposed)
                {
                    return false;
                }
                revision = _revision;
                knownDisk = _diskBytes;
                entries = _entries.Values.ToArray();
            }
            var bytes = ConfigStorage.Read(ConfigFilePath) ?? throw new FileNotFoundException("The configuration file is missing.");
            if (observed is not null)
            {
                if (!ConfigStorage.Same(observed, bytes))
                {
                    throw new IOException("The file is still changing.");
                }
                if (ConfigStorage.Same(knownDisk, bytes))
                {
                    return true; // Own saves and duplicate watcher events.
                }
            }
            var raw = ConfigDocument.Parse(bytes);
            var values = new object?[entries.Length];
            for (var index = 0; index < entries.Length; index++)
            {
                token.ThrowIfCancellationRequested();
                var entry = entries[index];
                values[index] = raw.TryGetValue(entry.Definition, out var value)
                    ? ReadEntry(entry, value) : entry.DefaultValue;
            }
            VerifyDisk(bytes, "The file changed while it was being validated.");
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
                _diskBytes = bytes;
                _raw = raw;
                _canSave = true;
                _revision++;
            }
            foreach (var entry in changed)
            {
                PublishChange(entry);
            }
            if (changed.Count != 0 || !ConfigStorage.Same(knownDisk, bytes))
            {
                Publish(this, EventArgs.Empty, ref _configReloaded);
            }
            return true;
        }
        throw new IOException("Reload skipped because settings kept changing.");
    }

    private static object? ReadEntry(ConfigEntryBase entry, ConfigDocument.Value saved)
    {
        object? value;
        try
        {
            value = ConfigValue.Parse(entry.SettingType, saved.Text);
        }
        catch (Exception exception) when (exception is FormatException or ArgumentException or OverflowException)
        {
            throw new FormatException($"Line {saved.Line}, {entry.Definition}: expected {entry.SettingType.Name}. {exception.Message}", exception);
        }
        if (entry.Validate(value) is { } error)
        {
            throw new FormatException($"Line {saved.Line}, {entry.Definition}: {error}");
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

    private void Report(string message)
    {
        try
        {
            _report($"Configuration '{ConfigFilePath}': {message}");
        }
        catch
        {
            // Diagnostics must not interrupt settings or shutdown.
        }
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);

    private static bool IsFileFailure(Exception exception) => exception is IOException or UnauthorizedAccessException
        or FormatException or DecoderFallbackException or EncoderFallbackException;
}
