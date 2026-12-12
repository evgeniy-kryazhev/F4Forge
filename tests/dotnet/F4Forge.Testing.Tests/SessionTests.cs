using System.Text.Json;
using F4Forge.Net.Objects;
using F4Forge.Testing.Results;
using F4Forge.Testing.Running;

namespace F4Forge.Testing.Tests;

public sealed class SessionTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "F4Forge.Testing.Tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void StoreSurvivesAPartialLastLine()
    {
        var store = new GameTestResultStore(_directory);
        store.AppendResult(CoverageTests.Result("A", GameTestStatus.Passed, [], ["forms.player"]));
        File.AppendAllText(Path.Combine(_directory, "results.jsonl"), "{\"test\":\"B\",\"sta");

        var results = store.ReadResults();

        Assert.Equal("A", Assert.Single(results).Test);
        Assert.Equal(1, results[0].Routes["forms.player"]);
    }

    [Fact]
    public void WritesStatusesAsCamelCaseText()
    {
        var store = new GameTestResultStore(_directory);
        store.AppendResult(CoverageTests.Result("A", GameTestStatus.Timeout, [], []));
        Assert.Contains("\"status\":\"timeout\"", File.ReadAllText(Path.Combine(_directory, "results.jsonl")));
    }

    [Fact]
    public async Task StartsTheWorldRunsPendingTestsAndQuits()
    {
        var worldStarted = false;
        var host = new FakeGameTestHost((method, _) => method switch
        {
            "runtime.data_ready" => true,
            "forms.player" => worldStarted ? new FormSnapshot(0x14, 1, "NPC_", "Player", "Player", true, true, false) : null,
            "forms.reference" => new ReferenceSnapshot(7, 0x1234, 0, new Position(0, 0, 0)),
            "diagnostics.methods" => new[] { "forms.player", "forms.reference" },
            _ => throw new InvalidOperationException($"Unexpected call {method}")
        });
        var store = new GameTestResultStore(_directory);
        store.AppendResult(CoverageTests.Result("Sample.Passes", GameTestStatus.Crashed, [], []));
        var settings = new GameTestRunSettings
        {
            RunId = "unit",
            Filter = ["Sample.Passes", "Sample.Skips"],
            StartCommand = "coc QASmoke",
            SettleSeconds = 0,
            StartupTimeoutSeconds = 10
        };
        var session = new GameTestSession(host, settings, store);

        var running = session.RunAsync(typeof(SessionTests).Assembly, CancellationToken.None);
        while (!host.Commands.Contains("coc QASmoke"))
        {
            await Task.Delay(10);
        }
        worldStarted = true;
        await running.WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(["coc QASmoke", "qqq"], host.Commands);
        // The crashed test already has a result in this run and is not repeated.
        Assert.Equal(["Sample.Passes", "Sample.Skips"], store.ReadResults().Select(result => result.Test));
        using var done = JsonDocument.Parse(File.ReadAllText(Path.Combine(_directory, "done.json")));
        Assert.Equal(1, done.RootElement.GetProperty("skipped").GetInt32());
        Assert.Equal(1, done.RootElement.GetProperty("crashed").GetInt32());
        Assert.True(File.Exists(Path.Combine(_directory, "coverage.json")));
    }
}
