using F4Forge.Net.Plugins;

namespace F4Forge.Net.UI;

/// <summary>Creates plugin-owned HTML views through the optional PrismaUI_F4 API.</summary>
public sealed class GamePrismaUi
{
    private readonly PluginContext _context;

    /// <summary>Creates a PrismaUI service for the given plugin.</summary>
    /// <param name="context">The plugin context that owns created views.</param>
    public GamePrismaUi(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <summary>Checks whether PrismaUI_F4 API v2 is installed.</summary>
    /// <param name="cancellationToken">Cancels the queued check.</param>
    /// <returns>Whether a compatible API is available.</returns>
    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default) =>
        _context.ThreadScheduler.RunAsync(() =>
            _context.Messages.Call<bool>("prisma.available", null), cancellationToken);

    /// <summary>Creates a hidden view using a path relative to PrismaUI_F4/views.</summary>
    /// <param name="path">Unique relative HTML path.</param>
    /// <param name="onMessage">Receives messages sent using window.f4forge(string).</param>
    /// <param name="cancellationToken">Cancels pending creation.</param>
    /// <returns>A plugin-owned view; wait for readiness before sending data.</returns>
    public async Task<PrismaView> CreateAsync(string path, Action<string> onMessage,
        CancellationToken cancellationToken = default)
    {
        using var operation = _context.Lifetime.Enter();
        var view = new PrismaView(_context, onMessage);
        try
        {
            await view.CreateAsync(path, cancellationToken).ConfigureAwait(false);
            view.AttachOwnership();
            return view;
        }
        catch (Exception creationFailure)
        {
            try
            {
                view.Dispose();
            }
            catch (Exception cleanupFailure)
            {
                throw new AggregateException("Prisma UI creation and rollback failed.", creationFailure, cleanupFailure);
            }
            throw;
        }
    }
}
