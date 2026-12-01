using static F4Forge.Generator.CppSharpDeclarations;
using CppSharp.Parser;
using ClangParser = CppSharp.ClangParser;

namespace F4Forge.Generator;

internal static class Program
{
    private const string Usage = """
        F4Forge.Generator <include-directory> <output-directory> [options]
          --header <path>         Public entry header, relative to the include directory. Repeatable.
          --include <directory>   Additional native include directory.
          --system <directory>    Dependency headers used for parsing only.
          --define <NAME[=value]> Preprocessor definition for this build.
          --parser-arg <option>   Additional CppSharp compiler argument. Repeatable.
          --archive <file.lib>    Compiled implementations available to the native host.
          --force-include <file>  Prefix header required by the library.
          --parts <count>         Split native registrations across this many compilation units.
        With no --header, all .h, .hh, .hpp and .hxx files below the include directory are inputs.
        """;

    private static int Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--help")
        {
            Console.WriteLine(Usage);
            return 0;
        }

        // CommonLib templates need substantially more native stack than the default CLI thread.
        var exitCode = 1;
        var worker = new Thread(() =>
        {
            try
            {
                Generate(args);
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

    private static void Generate(string[] args)
    {
        if (args.Length < 2 || (args.Length - 2) % 2 != 0)
        {
            throw new ArgumentException(Usage);
        }

        var root = Path.GetFullPath(args[0]);
        var output = Path.GetFullPath(args[1]);
        if (!Directory.Exists(root))
        {
            throw new DirectoryNotFoundException(root);
        }

        var headers = new SortedSet<string>(StringComparer.Ordinal);
        var prefixes = new List<string>();
        var includeDirectories = new List<string> { root };
        var parts = 1;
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
        options.AddArguments(Path.Combine(AppContext.BaseDirectory, "MsvcParserConfig.h"));
        foreach (var include in WindowsHeaders.Find())
        {
            options.AddSystemIncludeDirs(include);
        }

        for (var index = 2; index < args.Length; index += 2)
        {
            var value = args[index + 1];
            switch (args[index])
            {
                case "--header":
                    var header = Path.GetFullPath(value, root);
                    if (!File.Exists(header) || !IsInside(root, header))
                    {
                        throw new ArgumentException($"Public header must exist inside {root}: {value}");
                    }
                    headers.Add(header);
                    break;
                case "--include":
                    var includeDirectory = Path.GetFullPath(value);
                    options.AddIncludeDirs(includeDirectory);
                    includeDirectories.Add(includeDirectory);
                    break;
                case "--system":
                    options.AddSystemIncludeDirs(Path.GetFullPath(value));
                    break;
                case "--define":
                    options.AddDefines(value);
                    break;
                case "--parser-arg":
                    options.AddArguments(value);
                    break;
                case "--parts":
                    if (!int.TryParse(value, out parts) || parts is < 1 or > 128)
                    {
                        throw new ArgumentException("--parts must be between 1 and 128.");
                    }
                    break;
                case "--archive":
                    ReadSymbols(Path.GetFullPath(value), symbols);
                    break;
                case "--force-include":
                    var prefix = Path.GetFullPath(value);
                    options.AddArguments("-include");
                    options.AddArguments(prefix);
                    prefixes.Add(prefix);
                    break;
                default:
                    throw new ArgumentException($"Unknown option {args[index]}.\n{Usage}");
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

        var includes = prefixes.Concat(headers).Select(header =>
            IsInside(root, header) ? Path.GetRelativePath(root, header) : header);
        CppSharp.TextGenerator.SetLineEndingType(CppSharp.NewLineType.Host);
        var context = new CppSharp.Generators.BindingContext(new CppSharp.DriverOptions(), options)
        {
            TargetInfo = result.TargetInfo
        };
        context.TypeMaps = new CppSharp.Types.TypeMapDatabase(context);
        catalog.Write(output, includes, parts, context);
        Console.WriteLine($"Generated {catalog.MethodCount} bridge methods in {output}.");
    }

    private static bool IsInside(string root, string path)
    {
        if (!Path.IsPathFullyQualified(path))
        {
            return false;
        }
        var relative = Path.GetRelativePath(root, path);
        return !Path.IsPathRooted(relative) && relative != ".." &&
            !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal);
    }

    private static void ReadSymbols(string archive, HashSet<string> symbols)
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

    private static void CheckResult(ParserResult result)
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
}
