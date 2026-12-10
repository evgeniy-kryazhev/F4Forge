using F4Forge.Net.SourceGenerator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

const string operation = """
    {"header":"A/Actor.h","scope":"RE::Actor","name":"SetSneaking","signature":"virtual bool (bool)",
    "module":"Actors","sdk":"SetActorSneaking","route":"actors.set_sneaking","kind":"command",
    "result":"bool","parameters":[{"name":"Sneaking","type":"bool"}],"isConst":false,"policy":"game-world-form"}
    """;
const string signal = """
    {"name":"RE::TerminalHacked::Event","header":"T/TerminalHacked.h","source":"RE::TerminalHacked::GetEventSource",
    "route":"game.terminal.hacked","implementation":"generated-signal","module":"Terminal","sdk":"TerminalHackedEvent"}
    """;
var valid = "{\"operations\":[" + operation + "],\"events\":[" + signal + "]}";
var run = Run(new ManifestFile(valid));
Require(run.Diagnostics.IsEmpty && run.GeneratedTrees.Length == 2, "Valid manifest was not generated.");
var sources = run.Results.Single().GeneratedSources;
var command = sources.Single(source => source.HintName == "Actors.Commands.SetActorSneaking.g.cs").SourceText.ToString();
Require(command.Contains("ICommand<bool>") && command.Contains("actors.set_sneaking") &&
    command.Contains("Target.FormId, Target.Session, Sneaking") &&
    command.Contains("ReferenceEquals(Form, Target)"), "Incorrect command contract.");
var notification = sources.Single(source => source.HintName == "Terminal.Events.TerminalHackedEvent.g.cs").SourceText.ToString();
Require(notification.Contains("IGameEvent") && notification.Contains("game.terminal.hacked"), "Incorrect event contract.");
Require(sources.Select(source => source.SourceText.ToString()).SequenceEqual(
    Run(new ManifestFile(valid)).Results.Single().GeneratedSources.Select(source => source.SourceText.ToString())),
    "Generation is not deterministic.");

Reject();
Reject(new ManifestFile("{"));
Reject(new ManifestFile(valid), new ManifestFile(valid));
Reject(new ManifestFile("{\"operations\":[" + operation + "," + operation + "],\"events\":[]}"));
Reject(new ManifestFile(valid.Replace("\"bool\",\"parameters\"", "\"void*\",\"parameters\"")));
Reject(new ManifestFile(valid.Replace("\"isConst\":false", "\"isConst\":true")));
Console.WriteLine("Roslyn binding generator tests passed.");

static GeneratorDriverRunResult Run(params AdditionalText[] files)
{
    GeneratorDriver driver = CSharpGeneratorDriver.Create(
        generators: [new BindingSourceGenerator().AsSourceGenerator()],
        additionalTexts: files);
    return driver.RunGenerators(CSharpCompilation.Create("BindingFixture")).GetRunResult();
}

static void Reject(params AdditionalText[] files)
{
    var run = Run(files);
    Require(run.GeneratedTrees.IsEmpty && run.Diagnostics.Any(diagnostic =>
        diagnostic.Id == "F4FB001" && diagnostic.Severity == DiagnosticSeverity.Error),
        "Invalid manifest did not fail atomically.");
}

static void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

sealed class ManifestFile(string content) : AdditionalText
{
    public override string Path => "api/bindings.json";
    public override SourceText GetText(CancellationToken cancellationToken = default) => SourceText.From(content);
}
