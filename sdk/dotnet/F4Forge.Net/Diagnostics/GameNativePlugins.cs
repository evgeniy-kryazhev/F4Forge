using F4Forge.Net.Messaging;

namespace F4Forge.Net.Diagnostics;

/// <summary>Inspects native DLL dependencies already loaded into the game process.</summary>
public sealed class GameNativePlugins
{
    private readonly IMessageChannel _messages;

    /// <summary>Creates a service for checking loaded native plugins.</summary>
    /// <param name="messages">The plugin's message channel.</param>
    public GameNativePlugins(IMessageChannel messages)
    {
        ArgumentNullException.ThrowIfNull(messages);
        _messages = messages;
    }

    /// <summary>Checks a loaded module by filename without loading it.</summary>
    /// <param name="name">DLL filename, without directory components.</param>
    /// <returns>Whether that native module is loaded.</returns>
    public bool IsLoaded(string name) => _messages.Call<bool>("runtime.native_plugin_loaded", new { Name = name });
}
