using System.Text.Json;
using F4Forge.Testing.Results;

namespace F4Forge.Testing.Running;

/// <summary>
/// The contents of <c>run.json</c>, which the orchestration script writes next to the test
/// plugin. Without that file the test plugin stays idle.
/// </summary>
public sealed record GameTestRunSettings
{
    /// <summary>The settings file name in the plugin directory.</summary>
    public const string FileName = "run.json";

    /// <summary>Identifies the run in results and logs.</summary>
    public string RunId { get; init; } = DateTimeOffset.UtcNow.ToString("yyyy-MM-dd'T'HH-mm-ss");

    /// <summary>Where results are written; relative paths start at the plugin directory.</summary>
    public string OutputDirectory { get; init; } = "results";

    /// <summary>Test name patterns with <c>*</c> wildcards; empty runs every test.</summary>
    public IReadOnlyList<string> Filter { get; init; } = [];

    /// <summary>
    /// Console command that brings the player into the world when the run starts at the main
    /// menu, such as <c>load F4ForgeTests</c> or <c>coc QASmoke</c>. Null waits for a manual load.
    /// </summary>
    public string? StartCommand { get; init; }

    /// <summary>Quit the game with <c>qqq</c> after the run.</summary>
    public bool QuitWhenDone { get; init; } = true;

    /// <summary>Timeout of a test without its own <see cref="GameTestAttribute.TimeoutSeconds"/>.</summary>
    public double DefaultTimeoutSeconds { get; init; } = 5;

    /// <summary>How long to wait for game data and then for the player to enter the world.</summary>
    public double StartupTimeoutSeconds { get; init; } = 300;

    /// <summary>Pause after the world becomes ready, so cells finish loading.</summary>
    public double SettleSeconds { get; init; } = 3;

    /// <summary>
    /// Routes excluded from route coverage: <c>diagnostics.record</c> is called only by the SDK
    /// transport, and the runner calls <c>diagnostics.operations</c> between tests to attribute calls.
    /// </summary>
    public IReadOnlyList<string> IgnoredRoutes { get; init; } = ["diagnostics.record", "diagnostics.operations"];

    /// <summary>Reads <c>run.json</c> from <paramref name="pluginDirectory"/>, or returns null when it is absent.</summary>
    public static GameTestRunSettings? Load(string pluginDirectory)
    {
        var path = Path.Combine(pluginDirectory, FileName);
        if (!File.Exists(path))
        {
            return null;
        }
        return JsonSerializer.Deserialize<GameTestRunSettings>(File.ReadAllText(path), GameTestResultStore.JsonOptions)
               ?? throw new InvalidDataException($"{path} is empty.");
    }

    /// <summary>The output directory as an absolute path.</summary>
    public string ResolveOutputDirectory(string pluginDirectory)
    {
        return Path.GetFullPath(OutputDirectory, pluginDirectory);
    }
}
