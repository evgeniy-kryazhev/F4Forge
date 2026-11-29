namespace F4Forge.Plugins;

/// <summary>Entry point for a managed Fallout 4 plugin.</summary>
public interface IPlugin
{
    /// <summary>Starts the plugin with its host-provided context.</summary>
    void Start(PluginContext context);

    /// <summary>
    /// Releases timers, background work and external registrations before replacement.
    /// The host may call this after a partial Start or retry it after an exception.
    /// </summary>
    void Stop()
    {
    }
}
