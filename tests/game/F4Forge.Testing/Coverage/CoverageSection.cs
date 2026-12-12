namespace F4Forge.Testing.Coverage;

/// <summary>Covered and missing items of one coverage level.</summary>
public sealed record CoverageSection(int Total, IReadOnlyList<string> Covered, IReadOnlyList<string> Missing)
{
    internal static CoverageSection From(IEnumerable<string> required, ISet<string> covered)
    {
        var all = required.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        return new CoverageSection(all.Length, all.Where(covered.Contains).ToArray(),
            all.Where(item => !covered.Contains(item)).ToArray());
    }
}
