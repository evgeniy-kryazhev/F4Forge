using ClangSharp.Interop;

namespace F4Forge.GeneratorApi;

// Reuse the inventory readers without depending on the SDK or its generated
// contracts: the manifest must be recoverable even when it is missing.
internal static class BindingAstReader
{
    internal static (IReadOnlyList<ApiMethod> Methods, IReadOnlyList<NativeApiEvent> Events)
        Read(string source, string[] arguments, string includeDirectory)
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
        if (errors.Count != 0)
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
