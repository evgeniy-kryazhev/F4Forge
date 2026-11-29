namespace F4Forge.Plugins;

using F4Forge.Logging;
using F4Forge.Configuration;

/// <summary>Information supplied by the host when starting a plugin.</summary>
public class PluginContext
{
    private readonly Func<string, bool>? _requestReload;

    /// <summary>Creates a standalone context that logs to standard error.</summary>
    public PluginContext() : this(string.Empty, new PluginLogger("Plugin", Console.Error.WriteLine))
    {
    }

    internal PluginContext(string directory, PluginLogger log, Func<string, bool>? requestReload = null)
    {
        Directory = directory;
        Log = log;
        _requestReload = requestReload;
    }

    /// <summary>Queues a loaded plugin for restart on the game thread after active handlers finish.</summary>
    /// <param name="relativePath">The plugin DLL path relative to Data/F4Forge.</param>
    /// <returns>True when the host accepted the request, including an already queued request.</returns>
    public bool RequestReload(string relativePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);
        return _requestReload?.Invoke(relativePath) ?? false;
    }

    /// <summary>Registers, reads and edits this plugin's live settings.</summary>
    public ConfigurationContext Configuration { get; internal init; } = new();

    /// <summary>The absolute path to the directory containing the plugin assembly.</summary>
    public string Directory { get; internal init; }

    /// <summary>The logger for this plugin. It can also be used from event handlers and worker threads.</summary>
    public PluginLogger Log { get; }
}
