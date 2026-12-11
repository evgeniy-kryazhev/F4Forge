using F4Forge.Net.Plugins;

namespace F4Forge.Configuration;

internal sealed class FrameworkConfiguration : IDisposable
{
    internal const string HotReloadDescription = "Reload managed plugin DLLs in development mode. Changes require restarting Fallout 4.";

    internal FrameworkConfiguration(string directory, Action<string> log, bool forceHotReload)
    {
        Lifetime = new PluginLifetime(log);
        try
        {
            Config = new FileConfigStore(Path.Combine(directory, "Framework.cfg"), log, Lifetime);
            Lifetime.Own(Config);
            var hotReload = Config.Bind("Development", "PluginHotReload", false, HotReloadDescription);
            HotReloadForced = forceHotReload;
            PluginHotReloadEnabled = forceHotReload || hotReload.Value;
            // The running loader keeps the launch setting. Read external edits on the next launch.
            if (!File.Exists(Config.ConfigFilePath))
            {
                Config.Save();
            }
        }
        catch
        {
            Lifetime.Close();
            throw;
        }
    }

    internal FileConfigStore Config { get; }
    internal PluginLifetime Lifetime { get; }
    internal bool HotReloadForced { get; }
    internal bool PluginHotReloadEnabled { get; }
    internal Task Completion => Lifetime.Completion;

    public void Dispose() => Lifetime.Close();
}
