namespace F4Forge.Net.Game.Settings;

/// <summary>A copied engine value. Supply the field matching <paramref name="Kind"/>.</summary>
/// <param name="Kind">The setting's engine storage type.</param>
/// <param name="Binary">The Boolean value for <see cref="SettingKind.Binary"/>.</param>
/// <param name="Integer">The integer value for the four signed and unsigned integer kinds.</param>
/// <param name="Float">The finite value for <see cref="SettingKind.Float"/>.</param>
/// <param name="Text">The text for <see cref="SettingKind.String"/>.</param>
/// <param name="Color">The channels for <see cref="SettingKind.Rgb"/> or <see cref="SettingKind.Rgba"/>.</param>
public sealed record SettingValue(
    SettingKind Kind,
    bool? Binary = null,
    long? Integer = null,
    float? Float = null,
    string? Text = null,
    SettingColor? Color = null);
