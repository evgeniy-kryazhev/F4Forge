using System.Runtime.ExceptionServices;
using ClangSharp.Interop;

namespace F4Forge.GeneratorApi;

internal sealed record NativeEventSource(string Declaration, string Header);
internal sealed record NativeApiEvent(string Name, string Header, IReadOnlyList<NativeEventSource> Sources);

internal static class NativeEventInventory
{
    internal static unsafe IReadOnlyList<NativeApiEvent> Read(CXCursor root, string includeDirectory)
    {
        var headerRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(includeDirectory)) + Path.DirectorySeparatorChar;
        var events = new Dictionary<(string Name, string Header), HashSet<NativeEventSource>>();
        ExceptionDispatchInfo? failure = null;
        root.VisitChildren((cursor, parent, _) =>
        {
            try
            {
                if (FindHeader(cursor, headerRoot) is not { } header)
                {
                    return CXChildVisitResult.CXChildVisit_Continue;
                }
                if (cursor.Kind is CXCursorKind.CXCursor_Namespace or CXCursorKind.CXCursor_LinkageSpec
                    || (IsRecord(cursor.Kind) && cursor.IsDefinition))
                {
                    return CXChildVisitResult.CXChildVisit_Recurse;
                }

                AddEvent(cursor, parent, header, headerRoot, events);
                return CXChildVisitResult.CXChildVisit_Continue;
            }
            catch (Exception exception)
            {
                // Do not unwind through libClang.
                failure = ExceptionDispatchInfo.Capture(exception);
                return CXChildVisitResult.CXChildVisit_Break;
            }
        }, default);
        failure?.Throw();

        return events.OrderBy(entry => entry.Key.Name, StringComparer.Ordinal)
            .ThenBy(entry => entry.Key.Header, StringComparer.Ordinal)
            .Select(entry => new NativeApiEvent(entry.Key.Name, entry.Key.Header,
                entry.Value.OrderBy(source => source.Declaration, StringComparer.Ordinal)
                    .ThenBy(source => source.Header, StringComparer.Ordinal).ToArray()))
            .ToArray();
    }

    private static void AddEvent(CXCursor cursor, CXCursor parent, string header, string headerRoot,
        Dictionary<(string Name, string Header), HashSet<NativeEventSource>> events)
    {
        var type = cursor.Kind switch
        {
            CXCursorKind.CXCursor_CXXBaseSpecifier or CXCursorKind.CXCursor_FieldDecl or CXCursorKind.CXCursor_VarDecl => cursor.Type,
            CXCursorKind.CXCursor_CXXMethod or CXCursorKind.CXCursor_FunctionDecl or CXCursorKind.CXCursor_FunctionTemplate => cursor.ResultType,
            _ => default
        };
        if (type.kind == CXTypeKind.CXType_Invalid)
        {
            return;
        }

        type = type.CanonicalType;
        if (type.kind is CXTypeKind.CXType_Pointer or CXTypeKind.CXType_LValueReference or CXTypeKind.CXType_RValueReference)
        {
            type = type.PointeeType.CanonicalType;
        }
        if (type.NumTemplateArguments != 1)
        {
            return;
        }

        var template = type.Declaration.SpecializedCursorTemplate;
        var templateName = QualifiedName(template.IsNull ? type.Declaration : template);
        var isSource = templateName is "RE::BSTEventSource" or "RE::BSTGlobalEvent::EventSource" or "RE::BSTValueEventSource";
        if (!isSource && !(templateName == "RE::BSTEventSink" && cursor.Kind == CXCursorKind.CXCursor_CXXBaseSpecifier))
        {
            return;
        }

        var payloadType = clang.Type_getTemplateArgumentAsType(type, 0).CanonicalType;
        if (payloadType.kind is not (CXTypeKind.CXType_Record or CXTypeKind.CXType_Enum))
        {
            return;
        }
        var payload = payloadType.Declaration;
        var definition = payload.Definition;
        var payloadHeader = (definition.IsNull ? null : FindHeader(definition, headerRoot)) ?? FindHeader(payload, headerRoot);
        using var spelling = payloadType.Spelling;
        var name = payloadType.NumTemplateArguments > 0 ? spelling.ToString() : QualifiedName(payload);
        if (payloadHeader is null || name.Length == 0)
        {
            return;
        }
        if (!events.TryGetValue((name, payloadHeader), out var sources))
        {
            sources = [];
            events.Add((name, payloadHeader), sources);
        }
        if (isSource)
        {
            var declaration = cursor.Kind == CXCursorKind.CXCursor_CXXBaseSpecifier
                ? $"{QualifiedName(parent)} (base)"
                : QualifiedName(cursor);
            sources.Add(new NativeEventSource(declaration, header));
        }
    }

    private static bool IsRecord(CXCursorKind kind) =>
        kind is CXCursorKind.CXCursor_ClassDecl or CXCursorKind.CXCursor_StructDecl
            or CXCursorKind.CXCursor_UnionDecl or CXCursorKind.CXCursor_ClassTemplate
            or CXCursorKind.CXCursor_ClassTemplatePartialSpecialization;

    private static string QualifiedName(CXCursor cursor)
    {
        var parts = new Stack<string>();
        for (var scope = cursor; !scope.IsNull && scope.Kind != CXCursorKind.CXCursor_TranslationUnit;
            scope = scope.SemanticParent)
        {
            using var spelling = scope.Spelling;
            var part = spelling.ToString();
            if (part.Length != 0)
            {
                parts.Push(part);
            }
        }
        return string.Join("::", parts);
    }

    private static string? FindHeader(CXCursor cursor, string headerRoot)
    {
        cursor.Location.GetSpellingLocation(out var file, out _, out _, out _);
        using var fileName = file.Name;
        var location = fileName.ToString();
        if (location.Length == 0)
        {
            return null;
        }
        var path = Path.GetFullPath(location);
        return path.StartsWith(headerRoot, StringComparison.OrdinalIgnoreCase)
            ? path[headerRoot.Length..].Replace('\\', '/')
            : null;
    }
}
