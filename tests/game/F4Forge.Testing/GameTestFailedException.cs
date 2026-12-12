namespace F4Forge.Testing;

/// <summary>Reports a failed expectation in an in-game test.</summary>
/// <param name="message">What was expected and what happened.</param>
public sealed class GameTestFailedException(string message) : Exception(message);
