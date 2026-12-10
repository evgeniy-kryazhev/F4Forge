using F4Forge.Net.Plugins;

namespace F4Forge.Net.Objects;

/// <summary>Queries active data plugins, including light plugins.</summary>
public sealed class GamePluginFiles
{
    private readonly PluginContext _context;

    /// <summary>Creates a data plugin lookup service.</summary>
    /// <param name="context">The plugin context that owns lookup requests.</param>
    public GamePluginFiles(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <summary>Checks whether an ESP, ESM, or ESL is active in the current load order.</summary>
    /// <param name="name">Plugin filename.</param>
    /// <param name="cancellationToken">Cancels queued work.</param>
    /// <returns>Whether the plugin is loaded.</returns>
    public Task<bool> IsActiveAsync(string name, CancellationToken cancellationToken = default) =>
        _context.ThreadScheduler.RunAsync(() =>
            _context.Messages.Call<bool>("forms.plugin_active", new { Name = name }), cancellationToken);
}
