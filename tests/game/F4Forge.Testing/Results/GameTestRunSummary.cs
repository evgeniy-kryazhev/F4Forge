namespace F4Forge.Testing.Results;

/// <summary>Counts of test outcomes, written to <c>done.json</c> when a run finishes.</summary>
public sealed record GameTestRunSummary(
    string RunId,
    DateTimeOffset FinishedAt,
    int Passed,
    int Failed,
    int Timeout,
    int Skipped,
    int Crashed,
    string? Error)
{
    /// <summary>Counts the latest result of each test.</summary>
    public static GameTestRunSummary From(string runId, IEnumerable<GameTestResult> results, string? error = null)
    {
        var latest = results.GroupBy(result => result.Test, StringComparer.Ordinal).Select(group => group.Last()).ToArray();
        int Count(GameTestStatus status) => latest.Count(result => result.Status == status);
        return new GameTestRunSummary(runId, DateTimeOffset.UtcNow, Count(GameTestStatus.Passed),
            Count(GameTestStatus.Failed), Count(GameTestStatus.Timeout), Count(GameTestStatus.Skipped),
            Count(GameTestStatus.Crashed), error);
    }
}
