using System.Text;

namespace F4Forge.Net.Saves;

/// <summary>Limits enforced on plugin data stored in the F4SE co-save.</summary>
public static class SaveDataLimits
{
    /// <summary>Maximum UTF-8 length of a save ID; allowed characters are letters, digits, '.', '_' and '-'.</summary>
    public const int MaxSaveIdBytes = 128;

    /// <summary>Maximum UTF-8 length of a key.</summary>
    public const int MaxKeyBytes = 256;

    /// <summary>Maximum size of the data stored under one key (256 KiB).</summary>
    public const int MaxDataBytes = 256 * 1024;

    /// <summary>Maximum size of all plugin data in one save, including plugins that are not installed (16 MiB).</summary>
    public const int MaxTotalBytes = 16 * 1024 * 1024;

    /// <summary>Whether the text can identify a plugin's saved data.</summary>
    public static bool IsValidSaveId(string? saveId)
    {
        return !string.IsNullOrEmpty(saveId) && saveId.Length <= MaxSaveIdBytes && saveId.All(IsIdCharacter);
    }

    internal static void ValidateSaveId(string saveId, string parameterName)
    {
        if (!IsValidSaveId(saveId))
        {
            throw new ArgumentException(
                $"A save ID must be 1 to {MaxSaveIdBytes} letters, digits, '.', '_' or '-'.", parameterName);
        }
    }

    internal static void ValidateKey(string key, string parameterName)
    {
        ArgumentException.ThrowIfNullOrEmpty(key, parameterName);
        if (key.Contains('\0') || Encoding.UTF8.GetByteCount(key) > MaxKeyBytes)
        {
            throw new ArgumentException($"A key must be at most {MaxKeyBytes} UTF-8 bytes without NUL characters.", parameterName);
        }
    }

    private static bool IsIdCharacter(char character)
    {
        return char.IsAsciiLetterOrDigit(character) || character is '.' or '_' or '-';
    }
}
