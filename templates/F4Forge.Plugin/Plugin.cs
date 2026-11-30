using F4Forge.Game;
using F4Forge.Plugins;

namespace F4ForgePlugin;

/// <summary>Entry point for the Fallout 4 plugin.</summary>
public sealed class Plugin : IPlugin
{
    /// <inheritdoc />
    public void Start(PluginContext context)
    {
        context.Log.Info("Plugin started.");

        // F4Forge removes this handler when it unloads the plugin.
        GameEvents.OnGameLoaded += (_, _) =>
        {
            context.Log.Info("Game loaded.");
        };
    }
}
