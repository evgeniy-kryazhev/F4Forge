using F4Forge.Net.Plugins;

namespace F4Forge.Net.UI;

/// <summary>Adds independent, plugin-owned entries to the standard pause menu.</summary>
public sealed class GamePauseMenu
{
    private readonly PluginContext _context;

    /// <summary>Creates a pause menu service for the given plugin.</summary>
    /// <param name="context">The plugin context that owns menu entries.</param>
    public GamePauseMenu(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <summary>Registers a pause menu entry until disposal or plugin shutdown.</summary>
    /// <param name="label">Player-visible label.</param>
    /// <param name="onSelected">Asynchronous action tracked by the plugin lifetime.</param>
    /// <returns>An owned registration.</returns>
    public IDisposable Register(string label, Func<Task> onSelected)
    {
        using var operation = _context.Lifetime.Enter();
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        ArgumentNullException.ThrowIfNull(onSelected);
        var scope = Guid.NewGuid().ToString("N");
        var subscription = _context.Subscribe<SelectionNotification>("ui.pause.selected", async notification =>
        {
            if (notification.Scope == scope)
            {
                await onSelected().ConfigureAwait(false);
            }
        });
        try
        {
            _context.Messages.Call<bool>("ui.pause.register", new { Scope = scope, Label = label });
            return _context.Lifetime.Own(new Registration(_context, scope, subscription));
        }
        catch
        {
            subscription.Dispose();
            throw;
        }
    }

    private sealed record SelectionNotification(string Scope);

    private sealed class Registration(PluginContext context, string scope, IDisposable subscription) : IDisposable
    {
        private int _closed;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _closed, 1) != 0)
            {
                return;
            }
            try
            {
                context.CleanupMessages.Call<bool>("ui.pause.release", new { Scope = scope });
            }
            finally
            {
                subscription.Dispose();
            }
        }
    }
}
