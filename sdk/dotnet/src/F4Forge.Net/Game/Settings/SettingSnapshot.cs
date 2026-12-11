namespace F4Forge.Net.Game.Settings;

/// <summary>The current state of a setting copied from the engine.</summary>
/// <param name="Name">The key returned by the engine.</param>
/// <param name="Collection">The concrete collection containing the key.</param>
/// <param name="IsPreference">The value reported by the setting's native preference flag.</param>
/// <param name="Value">The setting's type and value.</param>
public sealed record SettingSnapshot(string Name, SettingCollection Collection, bool IsPreference, SettingValue Value);
