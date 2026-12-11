namespace F4Forge.Net.Game.Settings;

/// <summary>Identifies the engine collection used to resolve a setting.</summary>
public enum SettingCollection
{
    /// <summary>Game settings (GMST).</summary>
    Game = 0,
    /// <summary>The regular INI collection.</summary>
    Ini = 1,
    /// <summary>The INI preferences collection.</summary>
    IniPreferences = 2,
    /// <summary>Lookup only: search preferences first, then the regular INI.</summary>
    EffectiveIni = 3
}
