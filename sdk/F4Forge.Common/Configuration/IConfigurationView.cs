namespace F4Forge.Configuration;

/// <summary>Settings published by a successfully started plugin.</summary>
/// <param name="PluginName">Assembly name used for display.</param>
/// <param name="Context">The plugin's live context.</param>
public sealed record PluginConfiguration(string PluginName, ConfigurationContext Context);

/// <summary>Optional service implemented by a UI plugin alongside IPlugin.</summary>
public interface IConfigurationView
{
    /// <summary>Replaces the current settings list after discovery or reload. Release references to superseded contexts.</summary>
    void Attach(IReadOnlyList<PluginConfiguration> plugins);
}
