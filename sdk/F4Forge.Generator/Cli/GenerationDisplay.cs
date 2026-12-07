using System.Diagnostics;
using Spectre.Console;

namespace F4Forge.Generator;

internal sealed class GenerationDisplay
{
    private readonly bool interactive = !Console.IsOutputRedirected && AnsiConsole.Profile.Capabilities.Ansi;
    private readonly List<string> diagnostics = [];
    private StatusContext? status;
    private string stage = "Starting generator";

    public int Run(Func<(int HeaderCount, int MethodCount, string OutputDirectory)> generate)
    {
        var timer = Stopwatch.StartNew();
        try
        {
            var (headerCount, methodCount, outputDirectory) = RunWithStatus(generate);
            var elapsed = $"{timer.Elapsed.TotalSeconds:F1} s";
            if (interactive)
            {
                AnsiConsole.Write(new Rule("[bold green]Bindings generated[/]").LeftJustified());
                var summary = new Grid().AddColumn().AddColumn();
                summary.AddRow(new Markup("[grey]Entry headers[/]"), new Text($"{headerCount:N0}"));
                summary.AddRow(new Markup("[grey]Bridge methods[/]"), new Text($"{methodCount:N0}"));
                summary.AddRow(new Markup("[grey]Elapsed[/]"), new Text(elapsed));
                summary.AddRow(new Markup("[grey]Output[/]"), new Text(outputDirectory));
                AnsiConsole.Write(summary);
            }
            else
            {
                Console.WriteLine($"Generated {methodCount} bridge methods in {outputDirectory}.");
                Console.WriteLine($"Processed {headerCount} entry headers in {elapsed}.");
            }
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine($"Generation failed during: {stage}");
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    public void ReportStage(int step, string description)
    {
        stage = description;
        if (status is not null)
        {
            status.Status($"[bold cyan]{step}/4[/] {Markup.Escape(description)}");
        }
        else
        {
            Console.WriteLine($"[{step}/4] {description}");
        }
    }

    public void ReportDiagnostic(string message)
    {
        if (status is not null)
        {
            // Write parser diagnostics after the live display releases the terminal.
            diagnostics.Add(message);
        }
        else
        {
            Console.Error.WriteLine(message);
        }
    }

    private T RunWithStatus<T>(Func<T> generate)
    {
        if (!interactive)
        {
            Console.WriteLine("F4Forge bindings");
            return generate();
        }

        AnsiConsole.Write(new Rule("[bold cyan]F4Forge bindings[/]").LeftJustified());
        try
        {
            return AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .SpinnerStyle(Style.Parse("cyan"))
                .Start(stage, context =>
                {
                    status = context;
                    return generate();
                });
        }
        finally
        {
            status = null;
            foreach (var diagnostic in diagnostics)
            {
                Console.Error.WriteLine(diagnostic);
            }
        }
    }
}
