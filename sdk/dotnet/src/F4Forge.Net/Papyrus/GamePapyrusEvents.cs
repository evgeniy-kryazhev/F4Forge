using F4Forge.Net.Plugins;

namespace F4Forge.Net.Papyrus;

/// <summary>Dispatches external F4SE events to registered Papyrus scripts.</summary>
public sealed class GamePapyrusEvents
{
    private readonly PluginContext _context;

    /// <summary>Creates a Papyrus event service for the given plugin.</summary>
    /// <param name="context">The plugin context that owns dispatch requests.</param>
    public GamePapyrusEvents(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <summary>Copies primitive arguments and schedules the registered Papyrus callbacks.</summary>
    /// <param name="name">Event name used by RegisterForExternalEvent.</param>
    /// <param name="arguments">Ordered primitive arguments.</param>
    /// <param name="cancellationToken">Cancels pending dispatch.</param>
    /// <returns>Completes when the VM has been asked to dispatch; script execution is asynchronous.</returns>
    public Task SendExternalAsync(string name, object?[] arguments, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return _context.ThreadScheduler.RunAsync(() =>
        {
            _context.Messages.Call<bool>("papyrus.external.send", new { Name = name, Arguments = arguments });
        }, cancellationToken);
    }
}
