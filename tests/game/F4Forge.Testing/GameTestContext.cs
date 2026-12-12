using System.Diagnostics.CodeAnalysis;
using F4Forge.Net.Events;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Testing.Hosting;

namespace F4Forge.Testing;

/// <summary>Services and helpers available to one in-game test.</summary>
public sealed class GameTestContext
{
    private readonly IGameTestHost _host;
    private readonly List<Action> _cleanups = [];
    private readonly List<IDisposable> _subscriptions = [];
    private readonly Lock _gate = new();

    internal GameTestContext(IGameTestHost host, string testName, CancellationToken cancellationToken)
    {
        _host = host;
        TestName = testName;
        CancellationToken = cancellationToken;
        Objects = new GameObjects(host.Messages);
    }

    /// <summary>The full name of the running test.</summary>
    public string TestName { get; }

    /// <summary>Cancelled when the test exceeds its timeout or the run stops.</summary>
    public CancellationToken CancellationToken { get; }

    /// <summary>The test plugin's message channel, used with <c>Query</c> and <c>Execute</c>.</summary>
    public IMessageChannel Messages => _host.Messages;

    /// <summary>The test plugin's event channel.</summary>
    public IEventChannel Events => _host.Events;

    /// <summary>Typed game object lookups.</summary>
    public GameObjects Objects { get; }

    /// <summary>Expectations that fail the test.</summary>
    public GameAssert Assert { get; } = new();

    /// <summary>Runs a block on the game thread. Use it from asynchronous tests.</summary>
    public Task Game(Action action)
    {
        return _host.RunOnGameThreadAsync(action, CancellationToken);
    }

    /// <summary>Runs a block on the game thread and returns its result. Use it from asynchronous tests.</summary>
    public Task<TResult> Game<TResult>(Func<TResult> action)
    {
        return _host.RunOnGameThreadAsync(action, CancellationToken);
    }

    /// <summary>Executes console commands one after another on the game thread.</summary>
    public async Task RunConsoleAsync(params string[] commands)
    {
        foreach (var command in commands)
        {
            await _host.ExecuteConsoleCommandAsync(command, CancellationToken);
        }
    }

    /// <summary>
    /// Starts waiting for a notification before the action that causes it. The returned task
    /// completes with the first matching notification and fails with <see cref="TimeoutException"/>
    /// if the test times out first.
    /// </summary>
    public Task<TEvent> ExpectEvent<TEvent>(Func<TEvent, bool>? match = null) where TEvent : IGameEvent
    {
        var arrival = new TaskCompletionSource<TEvent>(TaskCreationOptions.RunContinuationsAsynchronously);
        var subscription = _host.Events.Subscribe<TEvent>(TEvent.EventName, notification =>
        {
            if (match is null || match(notification))
            {
                arrival.TrySetResult(notification);
            }
        });
        lock (_gate)
        {
            _subscriptions.Add(subscription);
        }
        CancellationToken.Register(() => arrival.TrySetException(
            new TimeoutException($"Event '{TEvent.EventName}' did not arrive before the test timed out.")));
        return arrival.Task;
    }

    /// <summary>
    /// Registers an action that undoes a change made by the test. Cleanups run on the game
    /// thread in reverse order after the test ends, whatever its outcome.
    /// </summary>
    public void OnCleanup(Action cleanup)
    {
        ArgumentNullException.ThrowIfNull(cleanup);
        lock (_gate)
        {
            _cleanups.Add(cleanup);
        }
    }

    /// <summary>Ends the test as skipped.</summary>
    [DoesNotReturn]
    public void Skip(string reason)
    {
        throw new GameTestSkippedException(reason);
    }

    /// <summary>Ends the test as failed.</summary>
    [DoesNotReturn]
    public void Fail(string message)
    {
        throw new GameTestFailedException(message);
    }

    // Returns one message per failed cleanup. Cleanup ignores the test timeout so
    // a slow test still restores the world before the next test starts.
    internal async Task<IReadOnlyList<string>> RunCleanupAsync(CancellationToken cancellationToken)
    {
        IDisposable[] subscriptions;
        Action[] cleanups;
        lock (_gate)
        {
            subscriptions = [.. _subscriptions];
            cleanups = [.. _cleanups];
            _subscriptions.Clear();
            _cleanups.Clear();
        }

        var errors = new List<string>();
        foreach (var subscription in subscriptions)
        {
            try
            {
                subscription.Dispose();
            }
            catch (Exception exception)
            {
                errors.Add($"Unsubscribe failed: {exception.Message}");
            }
        }
        for (var index = cleanups.Length - 1; index >= 0; index--)
        {
            try
            {
                await _host.RunOnGameThreadAsync(cleanups[index], cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                errors.Add($"Cleanup failed: {exception.Message}");
            }
        }
        return errors;
    }
}
