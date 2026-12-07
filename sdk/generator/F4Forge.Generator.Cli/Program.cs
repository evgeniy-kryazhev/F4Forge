using System.CommandLine;
using F4Forge.Generator.Cli;
using F4Forge.Generator.Formatters;
using F4Forge.Generator.Formatters.Cpp;
using F4Forge.Generator.Formatters.CSharp;
using F4Forge.Generator.Formatters.Json;
using F4Forge.Generator.Formatters.Sdk;

var jsonFormatter = new JsonModelFormatter();
var cppFormatter = new CppModelFormatter();
var csharpFormatter = new CSharpModelFormatter();
var formatters = new Dictionary<string, IModelFormatter>(StringComparer.Ordinal)
{
    [jsonFormatter.Format] = jsonFormatter,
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
    Description = "Output format. Defaults to sdk.",
    DefaultValueFactory = _ => SdkCompatibilityFormatter.Format,
};
formatOption.AcceptOnlyFromAmong(formatters.Keys.Append(SdkCompatibilityFormatter.Format).ToArray());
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
    result.GetRequiredValue(formatOption),
    formatters,
    result.GetValue(archiveOption) ?? []));

return command.Parse(args).Invoke();

static int Export(
    DirectoryInfo library,
    DirectoryInfo output,
    string format,
    IReadOnlyDictionary<string, IModelFormatter> formatters,
    FileInfo[] archives)
{
    try
    {
        if (format == SdkCompatibilityFormatter.Format)
        {
            var sdkModel = LibraryInput.ParseSdkModel(library, archives);
            using var contract = typeof(LibraryInput).Assembly.GetManifestResourceStream("F4Forge.SdkContract.json.gz")
                ?? throw new InvalidDataException("The published SDK contract is missing.");
            SdkCompatibilityFormatter.Write(output, sdkModel, contract);
            Console.WriteLine(output.FullName);
            return 0;
        }

        var formatter = formatters[format];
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
