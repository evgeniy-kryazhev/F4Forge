using F4Forge.Testing.Results;

namespace F4Forge.Testing.Coverage;

/// <summary>
/// What passing tests proved to work: channel routes called successfully, SDK queries and
/// commands declared and called, events declared, and native functions declared.
/// </summary>
public sealed record CoverageReport(
    CoverageSection Routes,
    CoverageSection Operations,
    CoverageSection Events,
    IReadOnlyList<string> NativeFunctions)
{
    /// <summary>Builds the report from the framework's routes, the SDK contracts and all results of a run.</summary>
    /// <param name="frameworkRoutes">Routes registered before any test ran, from <c>diagnostics.methods</c>.</param>
    /// <param name="ignoredRoutes">Routes that only the transport itself calls.</param>
    /// <param name="contracts">SDK contracts from <see cref="ContractCatalog"/>.</param>
    /// <param name="results">Every result line of the run.</param>
    public static CoverageReport Build(IEnumerable<string> frameworkRoutes, IEnumerable<string> ignoredRoutes,
        IReadOnlyList<ContractInfo> contracts, IEnumerable<GameTestResult> results)
    {
        var passed = results.GroupBy(result => result.Test, StringComparer.Ordinal)
            .Select(group => group.Last())
            .Where(result => result.Status == GameTestStatus.Passed)
            .ToArray();

        var calledRoutes = passed.SelectMany(result => result.Routes.Keys).ToHashSet(StringComparer.Ordinal);
        var ignored = ignoredRoutes.ToHashSet(StringComparer.Ordinal);
        var routes = CoverageSection.From(frameworkRoutes.Where(route => !ignored.Contains(route)), calledRoutes);

        var coveredContracts = new HashSet<string>(StringComparer.Ordinal);
        foreach (var result in passed)
        {
            foreach (var name in result.Covers)
            {
                var contract = contracts.FirstOrDefault(candidate => candidate.Name == name);
                if (contract is not null && IsProven(contract, result))
                {
                    coveredContracts.Add(name);
                }
            }
        }
        var operations = CoverageSection.From(
            contracts.Where(contract => contract.Kind != ContractKind.Event).Select(contract => contract.Name),
            coveredContracts);
        var events = CoverageSection.From(
            contracts.Where(contract => contract.Kind == ContractKind.Event).Select(contract => contract.Name),
            coveredContracts);
        var native = passed.SelectMany(result => result.CoversNative)
            .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        return new CoverageReport(routes, operations, events, native);
    }

    // A declared query or command counts only if the test really called its route.
    private static bool IsProven(ContractInfo contract, GameTestResult result)
    {
        return contract.Kind == ContractKind.Event || contract.Route is null || result.Routes.ContainsKey(contract.Route);
    }
}
