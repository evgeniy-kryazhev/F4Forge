using System.Runtime.ExceptionServices;
using ClangSharp.Interop;

namespace F4Forge.GeneratorApi;

internal sealed record ApiMethod(string Header, string Scope, string Name, string Signature);

internal static class ApiInventory
{
    internal static IReadOnlyList<ApiMethod> Read(CXCursor root, string includeDirectory)
    {
        var methods = new HashSet<ApiMethod>();
        var rootDirectory = Path.TrimEndingDirectorySeparator(Path.GetFullPath(includeDirectory));
        Visit(root, rootDirectory, "", inRecord: false, methods);
        return methods.OrderBy(method => method.Header, StringComparer.Ordinal)
            .ThenBy(method => method.Scope, StringComparer.Ordinal)
            .ThenBy(method => method.Name, StringComparer.Ordinal)
            .ThenBy(method => method.Signature, StringComparer.Ordinal)
            .ToArray();
    }

    private static void Visit(CXCursor parent, string includeDirectory, string scope, bool inRecord, HashSet<ApiMethod> methods)
    {
        foreach (var cursor in Children(parent))
        {
            if (inRecord && cursor.CXXAccessSpecifier != CX_CXXAccessSpecifier.CX_CXXPublic)
            {
                continue;
            }
            var header = FindHeader(cursor, includeDirectory);
            if (header is null)
            {
                continue;
            }

            var kind = cursor.Kind;
            if (kind == CXCursorKind.CXCursor_Namespace || (IsRecord(kind) && cursor.IsDefinition))
            {
                using var displayName = cursor.DisplayName;
                var name = displayName.ToString();
                if (name.Length > 0)
                {
                    var qualified = scope.Length == 0 ? name : $"{scope}::{name}";
                    Visit(cursor, includeDirectory, qualified, IsRecord(kind), methods);
                }
            }
            else if (kind == CXCursorKind.CXCursor_LinkageSpec)
            {
                Visit(cursor, includeDirectory, scope, inRecord, methods);
            }
            else if (IsCallable(cursor, inRecord))
            {
                using var name = cursor.Spelling;
                methods.Add(new ApiMethod(header, scope, name.ToString(), Signature(cursor)));
            }
        }
    }

    private static bool IsRecord(CXCursorKind kind)
    {
        return kind is CXCursorKind.CXCursor_ClassDecl or CXCursorKind.CXCursor_StructDecl
            or CXCursorKind.CXCursor_UnionDecl or CXCursorKind.CXCursor_ClassTemplate
            or CXCursorKind.CXCursor_ClassTemplatePartialSpecialization;
    }

    private static bool IsCallable(CXCursor cursor, bool inRecord)
    {
        return cursor.Kind switch
        {
            CXCursorKind.CXCursor_CXXMethod or CXCursorKind.CXCursor_ConversionFunction => inRecord,
            CXCursorKind.CXCursor_FunctionDecl => !inRecord,
            CXCursorKind.CXCursor_FunctionTemplate => inRecord || !IsRecord(cursor.SemanticParent.Kind),
            _ => false
        };
    }

    private static string? FindHeader(CXCursor cursor, string includeDirectory)
    {
        cursor.Location.GetSpellingLocation(out var file, out _, out _, out _);
        using var fileName = file.Name;
        var location = fileName.ToString();
        if (location.Length == 0)
        {
            return null;
        }

        var path = Path.GetFullPath(location);
        return path.StartsWith(includeDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            ? Path.GetRelativePath(includeDirectory, path).Replace('\\', '/')
            : null;
    }

    private static string Signature(CXCursor cursor)
    {
        using var spelling = cursor.Type.Spelling;
        var signature = spelling.ToString();
        if (cursor.Kind == CXCursorKind.CXCursor_FunctionTemplate)
        {
            return $"template: {signature}";
        }
        if (cursor.CXXMethod_IsStatic)
        {
            return $"static {signature}";
        }
        if (cursor.CXXMethod_IsVirtual)
        {
            return $"virtual {signature}";
        }
        return signature;
    }

    private static unsafe IReadOnlyList<CXCursor> Children(CXCursor cursor)
    {
        var children = new List<CXCursor>();
        Exception? failure = null;
        cursor.VisitChildren((child, _, _) =>
        {
            try
            {
                children.Add(child);
                return CXChildVisitResult.CXChildVisit_Continue;
            }
            catch (Exception exception)
            {
                // Never unwind a managed exception through libClang's native callback.
                failure = exception;
                return CXChildVisitResult.CXChildVisit_Break;
            }
        }, default);
        if (failure is not null)
        {
            ExceptionDispatchInfo.Capture(failure).Throw();
        }
        return children;
    }
}
