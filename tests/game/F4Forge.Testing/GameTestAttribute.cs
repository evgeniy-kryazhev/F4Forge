namespace F4Forge.Testing;

/// <summary>
/// Marks a public instance method as an in-game test. The method takes one
/// <see cref="GameTestContext"/> and returns <c>void</c> or <see cref="Task"/>.
/// A synchronous test runs on the game thread. An asynchronous test runs on the
/// thread pool and reaches the game thread through <see cref="GameTestContext.Game(Action)"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class GameTestAttribute : Attribute
{
    /// <summary>Maximum test duration in seconds; zero uses the run's default.</summary>
    public double TimeoutSeconds { get; init; }
}
