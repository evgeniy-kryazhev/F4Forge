using F4Forge.Net.Saves.Events;
using F4Forge.Testing.Discovery;
using F4Forge.Testing.Results;
using F4Forge.Testing.Running;

namespace F4Forge.Testing.Tests;

public sealed class RunnerTests
{
    private static readonly IReadOnlyList<GameTestCase> Tests =
        GameTestCatalog.Discover(typeof(RunnerTests).Assembly, TimeSpan.FromSeconds(5));

    private static Task<GameTestResult> Run(string name, FakeGameTestHost? host = null)
    {
        var runner = new GameTestRunner(host ?? new FakeGameTestHost());
        return runner.RunAsync(Tests.Single(test => test.Name == name), CancellationToken.None);
    }

    [Fact]
    public async Task RunsASynchronousTestOnTheGameThread()
    {
        var result = await Run("Sample.Passes");
        Assert.Equal(GameTestStatus.Passed, result.Status);
        Assert.True(SampleGameTests.RanOnGameThread);
    }

    [Fact]
    public async Task ReportsAFailedExpectation()
    {
        var result = await Run("Sample.FailsAnExpectation");
        Assert.Equal(GameTestStatus.Failed, result.Status);
        Assert.Contains("to be 3, but it was 2", result.Message);
    }

    [Fact]
    public async Task ReportsAnException()
    {
        var result = await Run("Sample.Throws");
        Assert.Equal(GameTestStatus.Failed, result.Status);
        Assert.Equal("InvalidOperationException: Boom", result.Message);
    }

    [Fact]
    public async Task ReportsASkip()
    {
        var result = await Run("Sample.Skips");
        Assert.Equal(GameTestStatus.Skipped, result.Status);
        Assert.Equal("Optional mod missing", result.Message);
    }

    [Theory]
    [InlineData("Sample.NeverFinishes")]
    [InlineData("Sample.WaitsForAnEventThatNeverComes")]
    public async Task StopsATestAtItsTimeout(string name)
    {
        var result = await Run(name);
        Assert.Equal(GameTestStatus.Timeout, result.Status);
    }

    [Fact]
    public async Task DeliversAnExpectedEvent()
    {
        var host = new FakeGameTestHost();
        var running = Run("Sample.ReceivesAnEvent", host);
        await WaitFor(() => host.Commands.Contains("load Test"));
        host.Publish(SaveLoadedEvent.EventName, new SaveLoadedEvent("Other", false));
        host.Publish(SaveLoadedEvent.EventName, new SaveLoadedEvent("Test", true));
        Assert.Equal(GameTestStatus.Passed, (await running).Status);
    }

    [Fact]
    public async Task RunsCleanupsInReverseOrder()
    {
        SampleGameTests.Cleanups.Clear();
        var result = await Run("Sample.CleansUpInReverseOrder");
        Assert.Equal(GameTestStatus.Passed, result.Status);
        Assert.Equal(["second", "first"], SampleGameTests.Cleanups);
    }

    [Fact]
    public async Task FailsATestWhoseCleanupFails()
    {
        var result = await Run("Sample.FailsInCleanup");
        Assert.Equal(GameTestStatus.Failed, result.Status);
        Assert.Contains("Cannot restore", result.Details);
    }

    [Fact]
    public async Task ReportsAnInvalidTestWithoutRunningIt()
    {
        var result = await Run("Invalid.WrongParameters");
        Assert.Equal(GameTestStatus.Failed, result.Status);
        Assert.Contains("GameTestContext", result.Message);
    }

    [Fact]
    public async Task AttributesCallsMadeDuringTheTest()
    {
        var host = new FakeGameTestHost();
        host.RecordCall("forms.player");
        var tracker = new RouteUsageTracker(host);
        tracker.Reset();
        var started = DateTimeOffset.UtcNow;
        host.RecordCall("forms.actor_value");
        host.RecordCall("forms.actor_value");
        host.RecordCall("forms.resolve", success: false);

        var usage = tracker.Collect(started);

        Assert.Equal(new Dictionary<string, int> { ["forms.actor_value"] = 2 }, usage.Succeeded);
        Assert.Equal(["forms.resolve"], usage.Failed);
        Assert.False(usage.Truncated);
    }

    private static async Task WaitFor(Func<bool> condition)
    {
        for (var attempt = 0; attempt < 200 && !condition(); attempt++)
        {
            await Task.Delay(10);
        }
        Assert.True(condition());
    }
}
