using F4Forge.Net.Diagnostics;
using F4Forge.Net.Events;
using F4Forge.Net.Messaging;

namespace F4Forge.Testing.Hosting;

/// <summary>
/// The game services the runner needs. <see cref="PluginGameTestHost"/> implements it
/// for a running plugin; unit tests of the runner supply a fake.
/// </summary>
public interface IGameTestHost
{
    /// <summary>The test plugin's message channel.</summary>
    IMessageChannel Messages { get; }

    /// <summary>The test plugin's event channel.</summary>
    IEventChannel Events { get; }

    /// <summary>Runs a synchronous block on the game thread.</summary>
    Task RunOnGameThreadAsync(Action action, CancellationToken cancellationToken);

    /// <summary>Runs a synchronous block on the game thread and returns its result.</summary>
    Task<TResult> RunOnGameThreadAsync<TResult>(Func<TResult> action, CancellationToken cancellationToken);

    /// <summary>Executes a console command on the game thread.</summary>
    Task ExecuteConsoleCommandAsync(string command, CancellationToken cancellationToken);

    /// <summary>Returns the plugin's most recent recorded channel operations, newest first.</summary>
    IReadOnlyList<DiagnosticRecord> GetRecentOperations();

    /// <summary>Writes a line to the framework log.</summary>
    void Log(string message);
}
