using F4Forge.Net.Diagnostics.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Diagnostics;

/// <summary>Bounded diagnostic history for one plugin and the host's native hook statuses.</summary>
public sealed partial class GameDiagnostics
{
    private readonly IMessageChannel _messages;

    internal GameDiagnostics(string pluginId, IMessageChannel messages)
    {
        PluginId = pluginId;
        _messages = messages;
    }

    /// <summary>The plugin DLL path, independent of its containing directory.</summary>
    public string PluginId { get; }

    /// <summary>Returns this plugin's newest operations first; history is bounded to 256 operations across the host.</summary>
    public IReadOnlyList<DiagnosticRecord> GetOperations(int maximum = 64)
    {
        return _messages.Query(new GetDiagnosticOperations(PluginId, maximum));
    }

    /// <summary>Returns statuses for hooks that register with the native diagnostics service.</summary>
    public IReadOnlyList<HookStatus> GetHooks()
    {
        return _messages.Query(new GetHookStatuses());
    }
}
