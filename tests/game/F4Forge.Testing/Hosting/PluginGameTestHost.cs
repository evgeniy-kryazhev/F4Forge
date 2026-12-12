using F4Forge.Net.Console;
using F4Forge.Net.Diagnostics;
using F4Forge.Net.Events;
using F4Forge.Net.Logging;
using F4Forge.Net.Messaging;
using F4Forge.Net.Plugins;
using F4Forge.Net.Threading;

namespace F4Forge.Testing.Hosting;

/// <summary>Connects the runner to a plugin's scoped channels and the shared game-thread dispatcher.</summary>
public sealed class PluginGameTestHost : IGameTestHost
{
    // The diagnostics store keeps at most this many operations.
    private const int DiagnosticCapacity = 256;

    private readonly PluginContext _context;
    private readonly GameThread _gameThread;
    private readonly GameDiagnostics _diagnostics;

    /// <summary>Creates a host for the plugin that owns <paramref name="context"/>.</summary>
    public PluginGameTestHost(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
        _gameThread = new GameThread(context);
        _diagnostics = new GameDiagnostics(context);
    }

    /// <inheritdoc />
    public IMessageChannel Messages => _context.Messages;

    /// <inheritdoc />
    public IEventChannel Events => _context.Events;

    /// <inheritdoc />
    public Task RunOnGameThreadAsync(Action action, CancellationToken cancellationToken)
    {
        return _gameThread.RunAsync(action, cancellationToken);
    }

    /// <inheritdoc />
    public Task<TResult> RunOnGameThreadAsync<TResult>(Func<TResult> action, CancellationToken cancellationToken)
    {
        return _gameThread.RunAsync(action, cancellationToken);
    }

    /// <inheritdoc />
    public Task ExecuteConsoleCommandAsync(string command, CancellationToken cancellationToken)
    {
        return _context.ExecuteConsoleCommandAsync(command, cancellationToken);
    }

    /// <inheritdoc />
    public IReadOnlyList<DiagnosticRecord> GetRecentOperations()
    {
        return _diagnostics.GetOperations(DiagnosticCapacity);
    }

    /// <inheritdoc />
    public void Log(string message)
    {
        _context.LogInfo(message);
    }
}
