namespace F4Forge.Net.Game.Settings;

/// <summary>One update in a batch of floating-point settings.</summary>
/// <param name="Name">The engine setting key.</param>
/// <param name="Value">The finite value to store.</param>
public sealed record FloatSettingUpdate(string Name, float Value);
