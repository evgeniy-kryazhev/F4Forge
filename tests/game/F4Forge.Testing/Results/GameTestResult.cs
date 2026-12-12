namespace F4Forge.Testing.Results;

/// <summary>One line of <c>results.jsonl</c>.</summary>
/// <param name="Test">Full test name.</param>
/// <param name="Status">Outcome.</param>
/// <param name="DurationMilliseconds">Time spent in the test body and cleanup.</param>
/// <param name="Message">Failure, timeout or skip reason.</param>
/// <param name="Details">Exception details or cleanup errors.</param>
/// <param name="Covers">Declared SDK contracts.</param>
/// <param name="CoversNative">Declared native functions.</param>
/// <param name="Routes">Successful channel calls made during the test, by method name.</param>
/// <param name="FailedRoutes">Channel methods that returned an error during the test.</param>
/// <param name="RoutesTruncated">True when the test made more calls than the diagnostics history keeps.</param>
public sealed record GameTestResult(
    string Test,
    GameTestStatus Status,
    double DurationMilliseconds,
    string? Message,
    string? Details,
    IReadOnlyList<string> Covers,
    IReadOnlyList<string> CoversNative,
    IReadOnlyDictionary<string, int> Routes,
    IReadOnlyList<string> FailedRoutes,
    bool RoutesTruncated);
