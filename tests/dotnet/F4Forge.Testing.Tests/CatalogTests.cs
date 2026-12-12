using F4Forge.Testing.Discovery;

namespace F4Forge.Testing.Tests;

public sealed class CatalogTests
{
    private static readonly IReadOnlyList<GameTestCase> Tests =
        GameTestCatalog.Discover(typeof(CatalogTests).Assembly, TimeSpan.FromSeconds(5));

    [Fact]
    public void NamesTestsBySuiteAndMethod()
    {
        var test = Tests.Single(candidate => candidate.Name == "Sample.Passes");
        Assert.Null(test.Problem);
        Assert.False(test.IsAsync);
        Assert.Equal(TimeSpan.FromSeconds(5), test.Timeout);
        Assert.Equal(["F4Forge.Net.Actors.Queries.GetActorValue"], test.Covers);
        Assert.Equal(["RE::Actor::GetActorValue"], test.CoversNative);
    }

    [Fact]
    public void ReadsTheTimeoutAndAsyncShape()
    {
        var test = Tests.Single(candidate => candidate.Name == "Sample.NeverFinishes");
        Assert.True(test.IsAsync);
        Assert.Equal(TimeSpan.FromSeconds(0.2), test.Timeout);
    }

    [Theory]
    [InlineData("Invalid.WrongParameters")]
    [InlineData("Invalid.WrongReturnType")]
    public void ReportsInvalidSignatures(string name)
    {
        Assert.NotNull(Tests.Single(candidate => candidate.Name == name).Problem);
    }

    [Fact]
    public void ReportsDuplicateNames()
    {
        var duplicates = Tests.Where(candidate => candidate.Name == "Duplicate.Same").ToArray();
        Assert.Equal(2, duplicates.Length);
        Assert.All(duplicates, test => Assert.Contains("same name", test.Problem));
    }

    [Theory]
    [InlineData("Sample.Passes", true)]
    [InlineData("sample.passes", true)]
    [InlineData("Actors.Health", false)]
    [InlineData("UI.Barter.CompleteTrade", true)]
    public void FiltersByWildcards(string name, bool expected)
    {
        var filter = new TestNameFilter(["Sample.*", "UI.*.CompleteTrade"]);
        Assert.Equal(expected, filter.Matches(name));
    }

    [Fact]
    public void EmptyFilterSelectsEverything()
    {
        Assert.True(new TestNameFilter([]).Matches("Anything"));
    }
}
