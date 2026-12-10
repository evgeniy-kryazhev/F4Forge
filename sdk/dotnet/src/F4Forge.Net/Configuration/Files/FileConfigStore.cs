using F4Forge.Net.Plugins;

namespace F4Forge.Configuration;

/// <summary>Persists plugin settings in a UTF-8 CFG file and monitors it for external edits.</summary>
public sealed class FileConfigStore : ConfigStore
{
    internal FileConfigStore(string path, Action<string> report, PluginLifetime? lifetime = null)
        : base(Path.GetFullPath(path), report, lifetime)
    {
        Initialize();
    }

    /// <summary>Gets the absolute path of the plugin's persistent configuration file.</summary>
    public string ConfigFilePath => StorageName;

    internal Task WatcherCompletion { get; private set; } = Task.CompletedTask;

    internal override byte[]? ReadSnapshot() => ConfigStorage.Read(ConfigFilePath);

    internal override IReadOnlyDictionary<ConfigDefinition, StoredValue> DecodeSnapshot(byte[] bytes) =>
        ConfigDocument.Parse(bytes);

    internal override byte[] EncodeSnapshot(IReadOnlyDictionary<ConfigDefinition, StoredValue> raw,
        IEnumerable<ConfigEntryBase> entries) => ConfigDocument.Write(raw, entries);

    internal override bool WriteSnapshot(byte[] bytes, byte[]? expected, Func<Action, bool> commit)
    {
        var directory = ConfigStorage.EnsureDirectory(ConfigFilePath);
        var staged = ConfigStorage.Stage(directory, bytes);
        var published = false;
        try
        {
            published = commit(() => ConfigStorage.Publish(staged, ConfigFilePath, replace: expected is not null));
            return published;
        }
        finally
        {
            if (!published)
            {
                File.Delete(staged);
            }
        }
    }

    internal override IDisposable StartChangeMonitor(PluginLifetime? lifetime)
    {
        var watcher = new ConfigFileWatcher(ConfigFilePath, WatchReloadAsync, lifetime);
        WatcherCompletion = watcher.Completion;
        return watcher;
    }

    private async Task WatchReloadAsync(CancellationToken token)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                token.ThrowIfCancellationRequested();
                var observed = ReadSnapshot() ?? throw new FileNotFoundException("The configuration file is missing.");
                await Task.Delay(TimeSpan.FromMilliseconds(125), token).ConfigureAwait(false);
                ReloadSnapshot(observed, token);
                return;
            }
            catch (Exception exception) when (IsStorageFailure(exception))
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
}
