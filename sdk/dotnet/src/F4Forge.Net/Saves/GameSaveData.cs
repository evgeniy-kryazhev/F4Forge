using System.Text;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.Saves.Commands;
using F4Forge.Net.Saves.Queries;

namespace F4Forge.Net.Saves;

/// <summary>A plugin's data stored with the current game in the F4SE co-save, never in the
/// game's own save. Read it after <c>SaveLoadedEvent</c>; it is cleared when another save
/// is loaded or a new game starts, and written when the game is saved.</summary>
/// <remarks>Each plugin uses its own save ID. Isolation is by convention: it prevents
/// accidents, but code running in the game process can bypass it.</remarks>
public sealed class GameSaveData
{
    private readonly IMessageChannel _messages;

    /// <summary>Creates the save data facade for a plugin.</summary>
    /// <param name="context">The plugin context.</param>
    /// <param name="saveId">A stable save ID. Defaults to the plugin's assembly file name;
    /// pass one so that renaming the assembly keeps the plugin's data.</param>
    public GameSaveData(PluginContext context, string? saveId = null)
    {
        ArgumentNullException.ThrowIfNull(context);
        SaveId = saveId ?? Path.GetFileNameWithoutExtension(context.PluginId);
        SaveDataLimits.ValidateSaveId(SaveId, nameof(saveId));
        _messages = context.Messages;
    }

    /// <summary>The ID that owns this plugin's data in every save.</summary>
    public string SaveId { get; }

    /// <summary>Reads the bytes stored under a key, or null when there are none.</summary>
    public byte[]? Get(string key)
    {
        return _messages.Query(new GetSaveData(SaveId, key));
    }

    /// <summary>Stores bytes under a key; they are written to the co-save on the next save.</summary>
    public void Set(string key, byte[] data)
    {
        _messages.Execute(new SetSaveData(SaveId, key, data));
    }

    /// <summary>Reads UTF-8 text stored under a key, or null when there is none.</summary>
    public string? GetString(string key)
    {
        var data = Get(key);
        return data is null ? null : Encoding.UTF8.GetString(data);
    }

    /// <summary>Stores text under a key as UTF-8.</summary>
    public void SetString(string key, string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        Set(key, Encoding.UTF8.GetBytes(value));
    }

    /// <summary>Removes a key. Returns false if it had no data.</summary>
    public bool Remove(string key)
    {
        return _messages.Execute(new RemoveSaveData(SaveId, key));
    }

    /// <summary>Lists this plugin's keys in the current game.</summary>
    public IReadOnlyList<string> GetKeys()
    {
        return _messages.Query(new ListSaveDataKeys(SaveId));
    }

    /// <summary>Converts a form ID stored in this data to the current load order, or returns
    /// null when its plugin is no longer loaded. Form IDs in saved data are the plugin's
    /// responsibility; resolve them after every load.</summary>
    public uint? ResolveFormId(uint savedFormId)
    {
        return _messages.Query(new ResolveSavedFormId(savedFormId));
    }
}
