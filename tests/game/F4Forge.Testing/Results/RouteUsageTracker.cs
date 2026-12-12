using F4Forge.Net.Diagnostics;
using F4Forge.Testing.Hosting;

namespace F4Forge.Testing.Results;

/// <summary>
/// Attributes recorded channel calls to the test that made them. The SDK records every call
/// of a plugin; the tracker remembers which records it has already seen and keeps the new
/// calls that started during the test.
/// </summary>
public sealed class RouteUsageTracker(IGameTestHost host)
{
    private const string CallKind = "message.call";
    private readonly HashSet<string> _seen = new(StringComparer.Ordinal);

    /// <summary>Marks all current history as seen. Call it right before a test starts.</summary>
    public void Reset()
    {
        foreach (var record in host.GetRecentOperations())
        {
            _seen.Add(record.Id);
        }
    }

    /// <summary>Returns the calls recorded since <see cref="Reset"/> that started at or after <paramref name="testStarted"/>.</summary>
    public RouteUsage Collect(DateTimeOffset testStarted)
    {
        var history = host.GetRecentOperations();
        var fresh = history.Where(record => _seen.Add(record.Id)).ToArray();
        // Every returned record being new means older calls may have dropped out of the history.
        var truncated = history.Count > 0 && fresh.Length == history.Count;
        var calls = fresh.Where(record => record.Kind == CallKind && record.StartedAt >= testStarted).ToArray();
        var succeeded = calls.Where(record => record.Success)
            .GroupBy(record => record.Name, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
        var failed = calls.Where(record => !record.Success).Select(record => record.Name)
            .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        return new RouteUsage(succeeded, failed, truncated);
    }
}
