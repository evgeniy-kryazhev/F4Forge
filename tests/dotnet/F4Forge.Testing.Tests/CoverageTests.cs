using F4Forge.Net.Actors.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Saves.Events;
using F4Forge.Testing.Coverage;
using F4Forge.Testing.Results;

namespace F4Forge.Testing.Tests;

public sealed class CoverageTests
{
    private static readonly IReadOnlyList<ContractInfo> Contracts = ContractCatalog.Load(typeof(IMessageChannel).Assembly);

    [Fact]
    public void ReadsRoutesOfSdkContracts()
    {
        Assert.Equal(new ContractInfo(ContractNames.Of(typeof(GetActorValue)), ContractKind.Query, "forms.actor_value"),
            Contracts.Single(contract => contract.Name == ContractNames.Of(typeof(GetActorValue))));
        Assert.Equal("forms.resolve", Contracts.Single(contract => contract.Name == ContractNames.Of(typeof(FormByEditorId<>))).Route);
        Assert.Equal(new ContractInfo(ContractNames.Of(typeof(SaveLoadedEvent)), ContractKind.Event, "game.save.loaded"),
            Contracts.Single(contract => contract.Name == ContractNames.Of(typeof(SaveLoadedEvent))));
    }

    [Fact]
    public void CountsAContractOnlyWhenItsPassingTestCalledTheRoute()
    {
        var getActorValue = ContractNames.Of(typeof(GetActorValue));
        var formByEditorId = ContractNames.Of(typeof(FormByEditorId<>));
        var results = new[]
        {
            Result("A", GameTestStatus.Passed, [getActorValue], ["forms.actor_value"]),
            Result("B", GameTestStatus.Passed, [formByEditorId], []),
        };

        var report = CoverageReport.Build(["forms.actor_value", "forms.resolve"], [], Contracts, results);

        Assert.Contains(getActorValue, report.Operations.Covered);
        Assert.Contains(formByEditorId, report.Operations.Missing);
        Assert.Equal(["forms.actor_value"], report.Routes.Covered);
        Assert.Equal(["forms.resolve"], report.Routes.Missing);
    }

    [Fact]
    public void IgnoresFailedTestsAndUsesTheLatestResult()
    {
        var results = new[]
        {
            Result("A", GameTestStatus.Passed, [], ["forms.player"]),
            Result("A", GameTestStatus.Crashed, [], []),
            Result("B", GameTestStatus.Failed, [], ["forms.reference"]),
        };

        var report = CoverageReport.Build(["forms.player", "forms.reference", "diagnostics.record"],
            ["diagnostics.record"], Contracts, results);

        Assert.Empty(report.Routes.Covered);
        Assert.Equal(2, report.Routes.Total);
    }

    [Fact]
    public void CountsDeclaredEvents()
    {
        var saveLoaded = ContractNames.Of(typeof(SaveLoadedEvent));
        var report = CoverageReport.Build([], [], Contracts, [Result("A", GameTestStatus.Passed, [saveLoaded], [])]);
        Assert.Contains(saveLoaded, report.Events.Covered);
        Assert.Equal(Contracts.Count(contract => contract.Kind == ContractKind.Event), report.Events.Total);
    }

    internal static GameTestResult Result(string test, GameTestStatus status, string[] covers, string[] routes)
    {
        return new GameTestResult(test, status, 1, null, null, covers, [],
            routes.ToDictionary(route => route, _ => 1), [], false);
    }
}
