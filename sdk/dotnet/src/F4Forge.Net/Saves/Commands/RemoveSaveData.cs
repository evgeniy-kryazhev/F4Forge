using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Saves.Commands;

/// <summary>Removes a key from the current game's co-save data. Returns false if the key did not exist.</summary>
/// <param name="PluginId">The owning plugin's save ID.</param>
/// <param name="Key">The key to remove.</param>
public sealed record RemoveSaveData(string PluginId, string Key) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "saves.remove_data";

    /// <inheritdoc />
    public object Arguments => new { PluginId, Key };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        SaveDataLimits.ValidateSaveId(PluginId, nameof(PluginId));
        SaveDataLimits.ValidateKey(Key, nameof(Key));
    }
}
