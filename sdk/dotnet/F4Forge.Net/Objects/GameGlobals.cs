using F4Forge.Net.Plugins;

namespace F4Forge.Net.Objects;

/// <summary>Reads and updates global variables using load-order-independent identifiers.</summary>
public sealed class GameGlobals
{
    private readonly PluginContext _context;

    /// <summary>Creates a global variable service for the given plugin.</summary>
    /// <param name="context">The plugin context that owns requests.</param>
    public GameGlobals(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <summary>Reads a global variable on the game thread.</summary>
    /// <param name="plugin">Plugin filename.</param>
    /// <param name="localId">Plugin-local form identifier.</param>
    /// <param name="cancellationToken">Cancels queued work.</param>
    /// <returns>The current value.</returns>
    public Task<float> ReadAsync(string plugin, uint localId, CancellationToken cancellationToken = default) =>
        _context.ThreadScheduler.RunAsync(() =>
            _context.Messages.Call<float>("forms.global.read", new { Plugin = plugin, LocalId = localId }), cancellationToken);

    /// <summary>Writes a finite global value on the game thread.</summary>
    /// <param name="plugin">Plugin filename.</param>
    /// <param name="localId">Plugin-local form identifier.</param>
    /// <param name="value">New finite value.</param>
    /// <param name="cancellationToken">Cancels queued work.</param>
    /// <returns>Completes after the write.</returns>
    public Task WriteAsync(string plugin, uint localId, float value, CancellationToken cancellationToken = default) =>
        _context.ThreadScheduler.RunAsync(() =>
        {
            _context.Messages.Call<bool>("forms.global.write", new { Plugin = plugin, LocalId = localId, Value = value });
        }, cancellationToken);
}
