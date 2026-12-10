using ClangSharp.Interop;
using System.Runtime.ExceptionServices;

namespace F4Forge.GeneratorApi;

// Reuse the inventory readers without depending on the SDK or its generated
// contracts: the manifest must be recoverable even when it is missing.
internal static class BindingAstReader
{
    internal static (IReadOnlyList<ApiMethod> Methods, IReadOnlyList<NativeApiEvent> Events, IReadOnlyCollection<string> FreeScopes)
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
        return (methods, NativeEventInventory.Read(translationUnit.Cursor, includeDirectory),
            ReadNamespaces(translationUnit.Cursor, includeDirectory));
    }

    private static unsafe IReadOnlyCollection<string> ReadNamespaces(CXCursor root, string includeDirectory)
    {
        var scopes = new HashSet<string>(StringComparer.Ordinal);
        var prefix = Path.TrimEndingDirectorySeparator(Path.GetFullPath(includeDirectory)) + Path.DirectorySeparatorChar;
        ExceptionDispatchInfo? failure = null;
        root.VisitChildren((cursor, _, _) =>
        {
            try
            {
                if (cursor.Kind is not (CXCursorKind.CXCursor_Namespace or CXCursorKind.CXCursor_LinkageSpec))
                    return CXChildVisitResult.CXChildVisit_Continue;
                cursor.Location.GetSpellingLocation(out var file, out _, out _, out _);
                using var fileName = file.Name;
                var path = fileName.ToString();
                if (path.Length == 0 || !Path.GetFullPath(path).StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return CXChildVisitResult.CXChildVisit_Continue;
                if (cursor.Kind == CXCursorKind.CXCursor_Namespace)
                {
                    var parts = new Stack<string>();
                    for (var current = cursor; !current.IsNull && current.Kind == CXCursorKind.CXCursor_Namespace;
                        current = current.SemanticParent)
                    {
                        using var spelling = current.Spelling;
                        var name = spelling.ToString();
                        if (name.Length == 0)
                            return CXChildVisitResult.CXChildVisit_Continue;
                        parts.Push(name);
                    }
                    scopes.Add(string.Join("::", parts));
                }
                return CXChildVisitResult.CXChildVisit_Recurse;
            }
            catch (Exception exception)
            {
                failure = ExceptionDispatchInfo.Capture(exception);
                return CXChildVisitResult.CXChildVisit_Break;
            }
        }, default);
        failure?.Throw();
        return scopes;
    }
}
