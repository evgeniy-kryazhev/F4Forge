using ClangSharp.Interop;

namespace F4Forge.GeneratorApi;

internal static class Program
{
    private static int Main(string[] arguments)
    {
        try
        {
            var root = Path.GetFullPath(arguments.Length == 0 ? "." : arguments[0]);
            if (arguments.Length == 2 && arguments[1] == "--self-test")
            {
                GeneratorTests.Run(root);
                EventGeneratorTests.Run(root);
                return 0;
            }
            var options = ParserEnvironment.Create(root);
            var includeDirectory = Path.Combine(root, "native/lib/commonlibf4/include/RE");
            var (methods, nativeEvents) = ReadApi(options.Source, options.Arguments, includeDirectory);
            var sdkEvents = SdkEventInventory.Read();
            var outputPath = Path.Combine(root, "docs/api.md");
            MarkdownWriter.Write(methods, outputPath, "../native/lib/commonlibf4/include/RE/",
                new ApiEvents(nativeEvents, sdkEvents));
            Console.WriteLine($"Documented {methods.Count} methods and functions, {nativeEvents.Count} native event candidates, "
                + $"and {sdkEvents.Count} SDK events in {outputPath}.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }
    }

    internal static IReadOnlyList<ApiMethod> ReadMethods(string source, string[] arguments, string includeDirectory)
    {
        return ReadApi(source, arguments, includeDirectory).Methods;
    }

    internal static (IReadOnlyList<ApiMethod> Methods, IReadOnlyList<NativeApiEvent> NativeEvents)
        ReadApi(string source, string[] arguments, string includeDirectory)
    {
        using var index = CXIndex.Create();
        using var translationUnit = CXTranslationUnit.Parse(index, source, arguments, [],
            CXTranslationUnit_Flags.CXTranslationUnit_SkipFunctionBodies);
        var errors = new List<string>();
        for (uint diagnosticIndex = 0; diagnosticIndex < translationUnit.NumDiagnostics; diagnosticIndex++)
        {
            using var diagnostic = translationUnit.GetDiagnostic(diagnosticIndex);
            if (diagnostic.Severity >= CXDiagnosticSeverity.CXDiagnostic_Error)
            {
                using var message = diagnostic.Format(CXDiagnostic.DefaultDisplayOptions);
                errors.Add(message.ToString());
            }
        }
        if (errors.Count > 0)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine, errors));
        }
        var methods = ApiInventory.Read(translationUnit.Cursor, includeDirectory);
        if (methods.Count == 0)
        {
            throw new InvalidOperationException("No API declarations were discovered in the target headers.");
        }
        return (methods, NativeEventInventory.Read(translationUnit.Cursor, includeDirectory));
    }
}
