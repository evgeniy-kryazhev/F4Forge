using System.CommandLine;
using F4Forge.Generator.Cli;
using F4Forge.Generator.Formatters;
using F4Forge.Generator.Formatters.Cpp;
using F4Forge.Generator.Formatters.CSharp;
using F4Forge.Generator.Formatters.Json;

var defaultFormatter = new JsonModelFormatter();
var cppFormatter = new CppModelFormatter();
var csharpFormatter = new CSharpModelFormatter();
var formatters = new Dictionary<string, IModelFormatter>(StringComparer.Ordinal)
{
    [defaultFormatter.Format] = defaultFormatter,
    [cppFormatter.Format] = cppFormatter,
    [csharpFormatter.Format] = csharpFormatter,
};

var libraryArgument = new Argument<DirectoryInfo>("library")
{
    Description = "Library root or directory containing the public headers.",
    Arity = ArgumentArity.ExactlyOne,
};
var outputOption = new Option<DirectoryInfo>("--output", "-o")
{
    Description = "Output directory. Defaults to 'output' next to the executable.",
    DefaultValueFactory = _ => new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, "output")),
};
var formatOption = new Option<string>("--format", "-f")
{
    Description = "Output format.",
    DefaultValueFactory = _ => defaultFormatter.Format,
};
formatOption.AcceptOnlyFromAmong(formatters.Keys.ToArray());
var archiveOption = new Option<FileInfo[]>("--archive")
{
    Description = "Native COFF library used to verify out-of-line definitions. Repeat for additional libraries.",
};

var command = new RootCommand("Parse a C++ library and export its declaration model. Use INCLUDE for additional header paths.");
command.Arguments.Add(libraryArgument);
command.Options.Add(outputOption);
command.Options.Add(formatOption);
command.Options.Add(archiveOption);
command.SetAction(result => Export(
    result.GetRequiredValue(libraryArgument),
    result.GetRequiredValue(outputOption),
    formatters[result.GetRequiredValue(formatOption)],
    result.GetValue(archiveOption) ?? []));

return command.Parse(args).Invoke();

static int Export(DirectoryInfo library, DirectoryInfo output, IModelFormatter formatter, FileInfo[] archives)
{
    try
    {
        var model = LibraryInput.ParseModel(library, formatter.RequiresFunctionBodies, archives);
        output.Create();
        var outputPath = Path.Combine(output.FullName, $"model.{formatter.Format}");
        formatter.Write(outputPath, model);
        Console.WriteLine(outputPath);
        return 0;
    }
    catch (Exception error) when (error is IOException or InvalidDataException or
        UnauthorizedAccessException or ArgumentException)
    {
        Console.Error.WriteLine(error.Message);
        return 1;
    }
}
