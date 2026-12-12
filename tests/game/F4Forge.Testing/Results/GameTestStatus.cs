namespace F4Forge.Testing.Results;

/// <summary>The outcome of one in-game test.</summary>
public enum GameTestStatus
{
    /// <summary>The test finished without a failed expectation.</summary>
    Passed,

    /// <summary>An expectation failed or the test threw.</summary>
    Failed,

    /// <summary>The test exceeded its timeout.</summary>
    Timeout,

    /// <summary>The test could not run in this environment.</summary>
    Skipped,

    /// <summary>The game process ended while the test was running; written by the orchestration script.</summary>
    Crashed
}
