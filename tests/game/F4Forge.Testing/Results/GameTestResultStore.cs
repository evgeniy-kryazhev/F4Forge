using System.Text.Json;
using System.Text.Json.Serialization;
using F4Forge.Testing.Coverage;

namespace F4Forge.Testing.Results;

/// <summary>
/// The files shared with the orchestration script. Results are appended one line per test so
/// a crash loses at most the running test; <c>progress.json</c> names that test.
/// </summary>
public sealed class GameTestResultStore
{
    /// <summary>Serializer options for every file of a run.</summary>
    public static JsonSerializerOptions JsonOptions { get; } = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        WriteIndented = false
    };

    private static readonly JsonSerializerOptions IndentedOptions = new(JsonOptions) { WriteIndented = true };

    /// <summary>Creates the store and its directory.</summary>
    public GameTestResultStore(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        Directory = System.IO.Directory.CreateDirectory(directory).FullName;
    }

    /// <summary>The run's output directory.</summary>
    public string Directory { get; }

    private string ResultsPath => Path.Combine(Directory, "results.jsonl");
    private string ProgressPath => Path.Combine(Directory, "progress.json");
    private string CoveragePath => Path.Combine(Directory, "coverage.json");
    private string DonePath => Path.Combine(Directory, "done.json");

    /// <summary>Reads all results, including lines from earlier game sessions of the same run.</summary>
    public IReadOnlyList<GameTestResult> ReadResults()
    {
        if (!File.Exists(ResultsPath))
        {
            return [];
        }
        var results = new List<GameTestResult>();
        foreach (var line in File.ReadAllLines(ResultsPath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }
            try
            {
                var result = JsonSerializer.Deserialize<GameTestResult>(line, JsonOptions);
                if (result is not null)
                {
                    results.Add(result);
                }
            }
            catch (JsonException)
            {
                // A crash can leave a partial last line; the test then runs again.
            }
        }
        return results;
    }

    /// <summary>Appends one result line.</summary>
    public void AppendResult(GameTestResult result)
    {
        File.AppendAllText(ResultsPath, JsonSerializer.Serialize(result, JsonOptions) + "\n");
    }

    /// <summary>Records the test that is about to run, or <c>null</c> between tests.</summary>
    public void WriteProgress(string? currentTest, int completed, int total)
    {
        WriteAtomically(ProgressPath, new { currentTest, completed, total, updatedAt = DateTimeOffset.UtcNow });
    }

    /// <summary>Writes the coverage report.</summary>
    public void WriteCoverage(CoverageReport coverage)
    {
        WriteAtomically(CoveragePath, coverage);
    }

    /// <summary>Marks the run as finished.</summary>
    public void WriteDone(GameTestRunSummary summary)
    {
        WriteAtomically(DonePath, summary);
    }

    // Readers never see a half-written file.
    private static void WriteAtomically<T>(string path, T value)
    {
        var temporary = path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(value, IndentedOptions));
        File.Move(temporary, path, overwrite: true);
    }
}
