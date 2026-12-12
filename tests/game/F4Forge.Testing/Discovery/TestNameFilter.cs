using System.Text.RegularExpressions;

namespace F4Forge.Testing.Discovery;

/// <summary>
/// Selects tests by name with <c>*</c> wildcards, ignoring case. An empty
/// pattern list selects every test.
/// </summary>
public sealed class TestNameFilter
{
    private readonly Regex[] _patterns;

    /// <summary>Creates a filter from patterns such as <c>Actors.*</c>.</summary>
    public TestNameFilter(IEnumerable<string>? patterns)
    {
        _patterns = (patterns ?? [])
            .Where(pattern => !string.IsNullOrWhiteSpace(pattern))
            .Select(pattern => new Regex("^" + Regex.Escape(pattern.Trim()).Replace(@"\*", ".*") + "$",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            .ToArray();
    }

    /// <summary>True when the name matches any pattern or no pattern was given.</summary>
    public bool Matches(string name)
    {
        return _patterns.Length == 0 || _patterns.Any(pattern => pattern.IsMatch(name));
    }
}
