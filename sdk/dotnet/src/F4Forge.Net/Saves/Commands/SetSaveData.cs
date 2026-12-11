using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Saves.Commands;

/// <summary>Stores bytes under a key in the current game's co-save data. The data is written
/// to the F4SE co-save on the next save. Prefer <see cref="GameSaveData"/>, which supplies the save ID.</summary>
/// <param name="PluginId">The owning plugin's save ID.</param>
/// <param name="Key">The key, unique within the plugin.</param>
/// <param name="Data">The bytes to store, at most <see cref="SaveDataLimits.MaxDataBytes"/>; sent as base64.</param>
public sealed record SetSaveData(string PluginId, string Key, byte[] Data) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "saves.set_data";

    /// <inheritdoc />
    public object Arguments => new { PluginId, Key, Data };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        SaveDataLimits.ValidateSaveId(PluginId, nameof(PluginId));
        SaveDataLimits.ValidateKey(Key, nameof(Key));
        ArgumentNullException.ThrowIfNull(Data);
        if (Data.Length > SaveDataLimits.MaxDataBytes)
        {
            throw new ArgumentException($"Data exceeds {SaveDataLimits.MaxDataBytes} bytes.", nameof(Data));
        }
    }
}
