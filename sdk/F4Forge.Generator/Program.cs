using System.CommandLine;
using System.CommandLine.Parsing;
using CppSharp.Parser;
using F4Forge.Generator;
using static F4Forge.Generator.CppSharpDeclarations;
using ClangParser = CppSharp.ClangParser;

var includeDirectory = new Argument<string>("include-directory")
{
    Description = "Root directory containing the public headers."
};
var outputDirectory = new Argument<string>("output-directory")
{
    Description = "Directory for generated bindings."
};
var header = RepeatableOption("--header", "path", "Public entry header, relative to the include directory.");
var include = RepeatableOption("--include", "directory", "Additional native include directory.");
var system = RepeatableOption("--system", "directory", "Dependency headers used for parsing only.");
var define = RepeatableOption("--define", "NAME[=value]", "Preprocessor definition for this build.");
var parserArgument = RepeatableOption("--parser-arg", "option", "Additional CppSharp compiler argument.");
var archive = RepeatableOption("--archive", "file.lib", "Compiled implementations available to the native host.");
var forceInclude = RepeatableOption("--force-include", "file", "Prefix header required by the library.");

var command = new RootCommand(
    "Generate bridge bindings from native headers. Without --header, all .h, .hh, .hpp and .hxx files under the include directory are inputs.")
{
    includeDirectory,
    outputDirectory,
    header,
    include,
    system,
    define,
    parserArgument,
    archive,
    forceInclude
};
command.SetAction(RunGenerator);

// Pass @ arguments through to the native parser instead of expanding response files here.
return command.Parse(args, new ParserConfiguration { ResponseFileTokenReplacer = null }).Invoke();

static Option<string[]> RepeatableOption(string name, string helpName, string description)
{
    var option = new Option<string[]>(name)
    {
        Description = description + " Repeatable.",
        HelpName = helpName,
        Arity = ArgumentArity.OneOrMore,
        AllowMultipleArgumentsPerToken = false
    };
    option.Validators.Add(result =>
    {
        if (result.Tokens.Count < result.IdentifierTokenCount)
        {
            result.AddError($"Each use of {name} requires a value.");
        }
    });
    return option;
}

int RunGenerator(ParseResult arguments)
{
    // CommonLib templates need substantially more native stack than the default CLI thread.
    var exitCode = 1;
    var worker = new Thread(() =>
    {
        try
        {
            Generate(arguments);
            exitCode = 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
        }
    }, 64 * 1024 * 1024);
    worker.Start();
    worker.Join();
    return exitCode;
}

void Generate(ParseResult arguments)
{
    var root = Path.GetFullPath(arguments.GetRequiredValue(includeDirectory));
    var output = Path.GetFullPath(arguments.GetRequiredValue(outputDirectory));
    if (!Directory.Exists(root))
    {
        throw new DirectoryNotFoundException(root);
    }

    var headers = new SortedSet<string>(StringComparer.Ordinal);
    var prefixes = new List<string>();
    var includeDirectories = new List<string> { root };
    var symbols = new HashSet<string>(StringComparer.Ordinal);
    using var options = new ParserOptions
    {
        LanguageVersion = LanguageVersion.CPP23,
        TargetTriple = "x86_64-pc-windows-msvc",
        EnableRTTI = true,
        SkipPrivateDeclarations = false,
        SkipFunctionBodies = true,
        SkipLayoutInfo = false,
        UnityBuild = true,
    };
    options.Setup(CppSharp.TargetPlatform.Windows);
    options.AddArguments("-fcxx-exceptions");
    options.AddArguments("-fexceptions");
    options.AddIncludeDirs(root);
    options.AddSystemIncludeDirs(options.BuiltinsDir);
    options.AddArguments("-include");
    options.AddArguments(Path.Combine(AppContext.BaseDirectory, "Parsing", "MsvcParserConfig.h"));
    foreach (var directory in WindowsHeaders.Find())
    {
        options.AddSystemIncludeDirs(directory);
    }

    foreach (var value in arguments.GetValue(header) ?? [])
    {
        var path = Path.GetFullPath(value, root);
        if (!File.Exists(path) || !IsInside(root, path))
        {
            throw new ArgumentException($"Public header must exist inside {root}: {value}");
        }
        headers.Add(path);
    }
    foreach (var value in arguments.GetValue(include) ?? [])
    {
        var path = Path.GetFullPath(value);
        options.AddIncludeDirs(path);
        includeDirectories.Add(path);
    }
    foreach (var value in arguments.GetValue(system) ?? [])
    {
        options.AddSystemIncludeDirs(Path.GetFullPath(value));
    }
    foreach (var value in arguments.GetValue(define) ?? [])
    {
        options.AddDefines(value);
    }
    foreach (var value in arguments.GetValue(archive) ?? [])
    {
        ReadSymbols(Path.GetFullPath(value), symbols);
    }

    // Use parsed values and retain the ordering between raw compiler flags and forced includes.
    var compilerArguments = new Queue<string>(arguments.GetValue(parserArgument) ?? []);
    var forcedIncludes = new Queue<string>(arguments.GetValue(forceInclude) ?? []);
    foreach (var token in arguments.Tokens)
    {
        if (token.Type != TokenType.Option)
        {
            continue;
        }
        if (token.Value == parserArgument.Name)
        {
            options.AddArguments(compilerArguments.Dequeue());
        }
        else if (token.Value == forceInclude.Name)
        {
            var prefix = Path.GetFullPath(forcedIncludes.Dequeue());
            options.AddArguments("-include");
            options.AddArguments(prefix);
            prefixes.Add(prefix);
        }
    }

    if (headers.Count == 0)
    {
        foreach (var path in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            if (Path.GetExtension(path).ToLowerInvariant() is ".h" or ".hh" or ".hpp" or ".hxx")
            {
                headers.Add(path);
            }
        }
    }
    if (headers.Count == 0)
    {
        throw new InvalidDataException($"No public headers found in {root}.");
    }

    using var compatibilityHeaders = new CppSharpHeaderOverlay();
    compatibilityHeaders.Configure(options, includeDirectories);
    using var result = ClangParser.ParseSourceFiles(headers, options);
    CheckResult(result);
    using var nativeContext = options.ASTContext;
    var declarations = new BridgeDeclarationVisitor();
    var catalog = new BridgeCatalog(symbols);
    foreach (var unit in Elements(nativeContext.TranslationUnitsCount, nativeContext.GetTranslationUnits))
    {
        if (!unit.IsSystemHeader && IsInside(root, unit.FileName))
        {
            catalog.Read(unit, declarations);
        }
    }

    var includes = prefixes.Concat(headers).Select(path =>
        IsInside(root, path) ? Path.GetRelativePath(root, path) : path);
    CppSharp.TextGenerator.SetLineEndingType(CppSharp.NewLineType.Host);
    var context = new CppSharp.Generators.BindingContext(new CppSharp.DriverOptions(), options)
    {
        TargetInfo = result.TargetInfo
    };
    context.TypeMaps = new CppSharp.Types.TypeMapDatabase(context);
    catalog.Write(output, includes, context);
    Console.WriteLine($"Generated {catalog.MethodCount} bridge methods in {output}.");
}

static bool IsInside(string root, string path)
{
    if (!Path.IsPathFullyQualified(path))
    {
        return false;
    }
    var relative = Path.GetRelativePath(root, path);
    return !Path.IsPathRooted(relative) && relative != ".." &&
        !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal);
}

static void ReadSymbols(string archive, HashSet<string> symbols)
{
    using var options = new LinkerOptions();
    options.AddLibraryDirs(Path.GetDirectoryName(archive)!);
    options.AddLibraries(Path.GetFileName(archive));
    using var result = ClangParser.ParseLibrary(options);
    CheckResult(result);
    for (uint index = 0; index < result.LibrariesCount; index++)
    {
        var library = result.GetLibraries(index);
        for (uint symbol = 0; symbol < library.SymbolsCount; symbol++)
        {
            symbols.Add(library.GetSymbols(symbol));
        }
    }
}

static void CheckResult(ParserResult result)
{
    for (uint index = 0; index < result.DiagnosticsCount; index++)
    {
        var diagnostic = result.GetDiagnostics(index);
        Console.Error.WriteLine($"{diagnostic.FileName}({diagnostic.LineNumber},{diagnostic.ColumnNumber}): {diagnostic.Level}: {diagnostic.Message}");
    }
    if (result.Kind != ParserResultKind.Success)
    {
        throw new InvalidDataException($"CppSharp returned {result.Kind}.");
    }
}
