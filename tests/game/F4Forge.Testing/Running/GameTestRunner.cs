using System.Diagnostics;
using System.Reflection;
using F4Forge.Testing.Discovery;
using F4Forge.Testing.Hosting;
using F4Forge.Testing.Results;

namespace F4Forge.Testing.Running;

/// <summary>Runs one test at a time: body, timeout, cleanup and route attribution.</summary>
public sealed class GameTestRunner
{
    private readonly IGameTestHost _host;
    private readonly RouteUsageTracker _tracker;

    /// <summary>Creates a runner for the given host.</summary>
    public GameTestRunner(IGameTestHost host)
    {
        ArgumentNullException.ThrowIfNull(host);
        _host = host;
        _tracker = new RouteUsageTracker(host);
    }

    /// <summary>Runs <paramref name="test"/> and returns its result. Cancelling the run stops before the next step.</summary>
    public async Task<GameTestResult> RunAsync(GameTestCase test, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(test);
        if (test.Problem is not null)
        {
            return Result(test, new Outcome(GameTestStatus.Failed, test.Problem, null), 0, RouteUsage.Empty);
        }

        _tracker.Reset();
        var started = DateTimeOffset.UtcNow;
        var stopwatch = Stopwatch.StartNew();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(test.Timeout);
        var context = new GameTestContext(_host, test.Name, timeout.Token);

        var outcome = await ExecuteAsync(test, context, cancellationToken);
        var cleanupErrors = await context.RunCleanupAsync(cancellationToken);
        if (cleanupErrors.Count > 0)
        {
            var details = string.Join(Environment.NewLine, cleanupErrors);
            outcome = outcome.Status == GameTestStatus.Passed
                ? new Outcome(GameTestStatus.Failed, "Cleanup failed.", details)
                : outcome with { Details = string.Join(Environment.NewLine, outcome.Details, details).Trim() };
        }
        return Result(test, outcome, stopwatch.Elapsed.TotalMilliseconds, _tracker.Collect(started));
    }

    private async Task<Outcome> ExecuteAsync(GameTestCase test, GameTestContext context, CancellationToken run)
    {
        try
        {
            await Invoke(test, context).WaitAsync(context.CancellationToken);
            return new Outcome(GameTestStatus.Passed, null, null);
        }
        catch (OperationCanceledException) when (run.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
        {
            return new Outcome(GameTestStatus.Timeout, $"The test did not finish within {test.Timeout.TotalSeconds:0.##} s.", null);
        }
        catch (Exception exception)
        {
            var error = exception is TargetInvocationException { InnerException: { } inner } ? inner : exception;
            return error switch
            {
                GameTestSkippedException skipped => new Outcome(GameTestStatus.Skipped, skipped.Message, null),
                TimeoutException timedOut => new Outcome(GameTestStatus.Timeout, timedOut.Message, null),
                GameTestFailedException failed => new Outcome(GameTestStatus.Failed, failed.Message, failed.StackTrace),
                _ => new Outcome(GameTestStatus.Failed, $"{error.GetType().Name}: {error.Message}", error.ToString())
            };
        }
    }

    // A synchronous test runs on the game thread; an asynchronous test runs on the thread
    // pool and returns to the game thread through GameTestContext.Game.
    private Task Invoke(GameTestCase test, GameTestContext context)
    {
        var instance = Activator.CreateInstance(test.Method.DeclaringType!)!;
        if (test.IsAsync)
        {
            var body = test.Method.CreateDelegate<Func<GameTestContext, Task>>(instance);
            return Task.Run(() => body(context), context.CancellationToken);
        }
        var action = test.Method.CreateDelegate<Action<GameTestContext>>(instance);
        return _host.RunOnGameThreadAsync(() => action(context), context.CancellationToken);
    }

    private static GameTestResult Result(GameTestCase test, Outcome outcome, double milliseconds, RouteUsage usage)
    {
        return new GameTestResult(test.Name, outcome.Status, Math.Round(milliseconds, 1), outcome.Message,
            outcome.Details, test.Covers, test.CoversNative, usage.Succeeded, usage.Failed, usage.Truncated);
    }

    private sealed record Outcome(GameTestStatus Status, string? Message, string? Details);
}
