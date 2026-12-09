using F4Forge.Net.Plugins;

namespace F4Forge.Net.Threading;

/// <summary>Runs synchronous operations on the game thread for one plugin context.</summary>
public sealed class GameThread
{
    private readonly GameThreadScheduler _scheduler;

    /// <summary>Creates a game-thread service that tracks work with the plugin.</summary>
    /// <param name="context">The plugin context that owns the scheduled work.</param>
    public GameThread(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _scheduler = context.ThreadScheduler;
    }

    /// <summary>Runs a synchronous action on the game thread or queues it through F4SE.</summary>
    /// <param name="action">Synchronous engine operation; do not pass an async lambda.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    /// <returns>A task observing execution, cancellation, and exceptions.</returns>
    public Task RunAsync(Action action, CancellationToken cancellationToken = default)
    {
        return _scheduler.RunAsync(action, cancellationToken);
    }

    /// <summary>Runs a synchronous function on the game thread and returns its result.</summary>
    /// <typeparam name="TResult">Copied result type.</typeparam>
    /// <param name="action">Synchronous engine operation; do not pass an async lambda.</param>
    /// <param name="cancellationToken">Cancels work that has not started.</param>
    /// <returns>The operation's result or failure.</returns>
    public Task<TResult> RunAsync<TResult>(Func<TResult> action, CancellationToken cancellationToken = default)
    {
        return _scheduler.RunAsync(action, cancellationToken);
    }
}
