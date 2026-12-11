namespace F4Forge.Net.Game.Settings;

/// <summary>The storage type of an engine setting.</summary>
public enum SettingKind
{
    /// <summary>A Boolean value.</summary>
    Binary = 0,
    /// <summary>A signed 8-bit integer.</summary>
    Char = 1,
    /// <summary>An unsigned 8-bit integer.</summary>
    UnsignedChar = 2,
    /// <summary>A signed 32-bit integer.</summary>
    Int = 3,
    /// <summary>An unsigned 32-bit integer.</summary>
    UnsignedInt = 4,
    /// <summary>A single-precision number.</summary>
    Float = 5,
    /// <summary>A string.</summary>
    String = 6,
    /// <summary>Three byte-sized color channels.</summary>
    Rgb = 7,
    /// <summary>Four byte-sized color channels, including alpha.</summary>
    Rgba = 8,
    /// <summary>The engine does not recognize the setting's type prefix.</summary>
    None = 9
}
