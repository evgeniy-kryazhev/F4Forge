using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Saves.Queries;

/// <summary>Reads the bytes stored under a key, or null when the key has no data.</summary>
/// <param name="PluginId">The owning plugin's save ID.</param>
/// <param name="Key">The key to read.</param>
public sealed record GetSaveData(string PluginId, string Key) : IQuery<byte[]?>
{
    /// <inheritdoc />
    public string MethodName => "saves.get_data";

    /// <inheritdoc />
    public object Arguments => new { PluginId, Key };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        SaveDataLimits.ValidateSaveId(PluginId, nameof(PluginId));
        SaveDataLimits.ValidateKey(Key, nameof(Key));
    }
}
