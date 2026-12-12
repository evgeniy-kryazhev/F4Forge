namespace F4Forge.Testing.Results;

/// <summary>The channel methods a test called, taken from the plugin's diagnostics history.</summary>
/// <param name="Succeeded">Successful calls by method name.</param>
/// <param name="Failed">Methods that returned an error.</param>
/// <param name="Truncated">True when older calls of the test were no longer in the history.</param>
public sealed record RouteUsage(IReadOnlyDictionary<string, int> Succeeded, IReadOnlyList<string> Failed, bool Truncated)
{
    /// <summary>Usage with no recorded calls.</summary>
    public static RouteUsage Empty { get; } = new(new Dictionary<string, int>(), [], false);
}
