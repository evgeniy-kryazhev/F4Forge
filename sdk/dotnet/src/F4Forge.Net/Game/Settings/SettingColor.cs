namespace F4Forge.Net.Game.Settings;

/// <summary>Copied engine color channels.</summary>
/// <param name="Red">The red channel.</param>
/// <param name="Green">The green channel.</param>
/// <param name="Blue">The blue channel.</param>
/// <param name="Alpha">The alpha channel for RGBA, absent for RGB.</param>
public sealed record SettingColor(byte Red, byte Green, byte Blue, byte? Alpha = null);
