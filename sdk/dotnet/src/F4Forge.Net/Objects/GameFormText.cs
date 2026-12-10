using F4Forge.Net.Plugins;

namespace F4Forge.Net.Objects;

/// <summary>Reads localized description text from game forms.</summary>
public sealed class GameFormText
{
    private readonly PluginContext _context;

    /// <summary>Creates a form text service for the given plugin.</summary>
    /// <param name="context">The plugin context that owns form requests.</param>
    public GameFormText(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <summary>Reads a form description using a plugin-local or runtime identifier.</summary>
    /// <param name="plugin">Plugin filename, or empty for a runtime form ID.</param>
    /// <param name="localId">Plugin-local form ID, or runtime ID if plugin is empty.</param>
    /// <param name="cancellationToken">Cancels queued work.</param>
    /// <returns>Localized description, or empty if the form has no description.</returns>
    public Task<string> ReadDescriptionAsync(string plugin, uint localId, CancellationToken cancellationToken = default) =>
        _context.ThreadScheduler.RunAsync(() =>
            _context.Messages.Call<string>("forms.description", new { Plugin = plugin, LocalId = localId }), cancellationToken);
}
