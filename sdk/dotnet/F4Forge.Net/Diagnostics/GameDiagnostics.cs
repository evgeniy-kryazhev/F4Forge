using F4Forge.Net.Diagnostics.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;

namespace F4Forge.Net.Diagnostics;

/// <summary>Bounded diagnostic history for one plugin and the host's native hook statuses.</summary>
public sealed class GameDiagnostics
{
    private readonly IMessageChannel _messages;

    /// <summary>Creates a diagnostics service for the given plugin.</summary>
    /// <param name="context">The plugin context that owns the diagnostic history.</param>
    public GameDiagnostics(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        PluginId = context.PluginId;
        _messages = context.Messages;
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
