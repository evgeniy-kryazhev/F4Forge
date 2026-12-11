namespace F4Forge.Net.Game.Settings;

/// <summary>Specifies which native INI synchronization operation to perform.</summary>
public enum SettingFileOperation
{
    /// <summary>Read persisted settings into memory.</summary>
    Read = 0,
    /// <summary>Write in-memory settings to the collection's file.</summary>
    Write = 1,
    /// <summary>Ask the collection to read settings from its profile.</summary>
    ReadFromProfile = 2
}
