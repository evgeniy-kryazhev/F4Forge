namespace F4Forge.Configuration;

/// <summary>Identifies the configuration setting that changed.</summary>
public sealed class SettingChangedEventArgs : EventArgs
{
    internal SettingChangedEventArgs(ConfigEntryBase entry) => Entry = entry;

    /// <summary>Gets the changed setting.</summary>
    public ConfigEntryBase Entry { get; }
}
