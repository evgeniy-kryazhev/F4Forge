namespace F4Forge.Testing;

/// <summary>Ends a test as skipped, for example when an optional mod is not installed.</summary>
/// <param name="reason">Why the test cannot run.</param>
public sealed class GameTestSkippedException(string reason) : Exception(reason);
