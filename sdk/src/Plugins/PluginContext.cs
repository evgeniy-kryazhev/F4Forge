namespace F4Forge.Plugins;

using F4Forge.Logging;
using F4Forge.Configuration;

/// <summary>Information supplied by the host when starting a plugin.</summary>
public class PluginContext
{
    /// <summary>Creates a standalone context that logs to standard error.</summary>
    public PluginContext() : this(string.Empty, new PluginLogger("Plugin", Console.Error.WriteLine))
    {
    }

    internal PluginContext(string directory, PluginLogger log)
    {
        Directory = directory;
        Log = log;
    }

    /// <summary>Registers, reads and edits this plugin's live settings.</summary>
    public ConfigurationContext Configuration { get; internal init; } = new();

    /// <summary>The absolute path to the directory containing the plugin assembly.</summary>
    public string Directory { get; internal init; }

    /// <summary>The logger for this plugin. It can also be used from event handlers and worker threads.</summary>
    public PluginLogger Log { get; }
}
