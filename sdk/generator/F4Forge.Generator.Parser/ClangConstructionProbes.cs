using System.Text;
using ClangSharp.Interop;
using CppAst;
using F4Forge.Generator.Parser.Model;
using static ClangSharp.Interop.CXChildVisitResult;
using static ClangSharp.Interop.CXCursorKind;

namespace F4Forge.Generator.Parser;

/// <summary>Asks Clang which native records support owned bridge values.</summary>
public static class ClangConstructionProbes
{
    private const string ProbeNamespace = "F4ForgeConstructionProbes";

    public static bool IsProbeNamespace(CXCursor cursor)
    {
        if (cursor.Kind != CXCursor_Namespace || !cursor.Location.IsFromMainFile)
        {
            return false;
        }

        using var name = cursor.Spelling;
        return name.ToString() == ProbeNamespace;
    }

    /// <summary>Builds a compiler query for complete, accessible records.</summary>
    public static Probe[] FindCandidates(NativeLibraryModel model, CppParserOptions options)
    {
        if (options.ParserKind != CppParserKind.Cpp)
        {
            return [];
        }

        var types = model.Types.GroupBy(type => type.QualifiedName, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.FirstOrDefault(type => type.IsDefinition == true) ?? group.First(),
                StringComparer.Ordinal);
        var probes = types.Values
            .Where(type => type.IsDefinition == true && !type.IsAbstract &&
                type.Kind is NativeTypeKind.Class or NativeTypeKind.Struct or NativeTypeKind.Union &&
                BridgeMethodCatalog.IsAccessible(type.QualifiedName, types))
            .ToDictionary(type => type.QualifiedName, type => type.QualifiedName, StringComparer.Ordinal);
        foreach (var method in model.Methods.Where(method => method.IsVirtual || (method.IsInline && method.HasBody)))
        {
            var values = method.Parameters.Select(parameter => parameter.Type);
            if (method.ReturnType is { } result)
            {
                values = values.Prepend(result);
            }

            foreach (var value in values)
            {
                var type = BridgeValueTypes.Unwrap(value);
                if (type.Kind is not (NativeTypeKind.Class or NativeTypeKind.Struct or NativeTypeKind.Union) ||
                    type.DeclarationName is not { } name || probes.ContainsKey(name) ||
                    types.GetValueOrDefault(name) is { IsDefinition: not true } ||
                    BridgeMethodCatalog.FormatRecordProbe(type, types) is not { } spelling)
                {
                    continue;
                }

                probes.Add(name, spelling);
            }
        }

        return probes.OrderBy(entry => entry.Key, StringComparer.Ordinal)
            .Select(entry => new Probe(entry.Key, entry.Value)).ToArray();
    }

    /// <summary>Adds type-trait queries after the library includes in Clang's in-memory source.</summary>
    public static string AppendQueries(string input, IReadOnlyList<Probe> candidates)
    {
        if (candidates.Count == 0)
        {
            return input;
        }

        var source = new StringBuilder(input).AppendLine().AppendLine($"namespace {ProbeNamespace} {{");
        source.AppendLine("""
            template <class T>
            constexpr int Traits()
            {
                if constexpr (requires { sizeof(T); }) {
                    if constexpr (__is_abstract(T)) {
                        return 128;
                    }
                    return (__is_constructible(T) ? 1 : 0) |
                        (__is_trivially_destructible(T) ? 2 : 0) |
                        (__is_trivially_constructible(T, const T&) ? 4 : 0) |
                        (__is_trivially_constructible(T, T&&) ? 8 : 0) |
                        (__is_nothrow_constructible(T, const T&) && __is_nothrow_destructible(T) ? 16 : 0) |
                        (__is_nothrow_destructible(T) ? 32 : 0) |
                        (__is_constructible(T, const T&) ? 64 : 0);
                }
                return 0;
            }
            """);
        for (var index = 0; index < candidates.Count; index++)
        {
            var name = $"::{candidates[index].CppName}";
            source.AppendLine($"constexpr int Check{index} = Traits<{name}>();");
        }

        return source.AppendLine("}").ToString();
    }

    /// <summary>Reads the compiler-evaluated trait results into the existing record model.</summary>
    public static unsafe NativeLibraryModel Apply(NativeLibraryModel model, CXTranslationUnit unit, IReadOnlyList<Probe> candidates)
    {
        if (candidates.Count == 0)
        {
            return model;
        }

        var verified = new Dictionary<string, int>(StringComparer.Ordinal);
        unit.Cursor.VisitChildren((cursor, _, _) =>
        {
            if (!IsProbeNamespace(cursor))
            {
                return CXChildVisit_Continue;
            }

            cursor.VisitChildren((query, _, _) =>
            {
                using var spelling = query.Spelling;
                var name = spelling.ToString();
                if (name.StartsWith("Check", StringComparison.Ordinal) &&
                    int.TryParse(name.AsSpan("Check".Length), out var index) &&
                    index >= 0 && index < candidates.Count)
                {
                    using var value = query.Evaluate;
                    if (value.Handle != 0 && value.Kind == CXEvalResultKind.CXEval_Int)
                    {
                        verified.Add(candidates[index].DeclarationName, value.AsInt);
                    }
                }

                return CXChildVisit_Continue;
            }, clientData: default);
            return CXChildVisit_Break;
        }, clientData: default);

        var knownTypes = model.Types.Select(type => type.QualifiedName).ToHashSet(StringComparer.Ordinal);
        return model with
        {
            Types = model.Types.Select(type => verified.TryGetValue(type.QualifiedName, out var traits)
                ? type with
                {
                    IsAbstract = type.IsAbstract || (traits & 128) != 0,
                    HasVerifiedDefaultConstruction = (traits & 3) == 3,
                    HasTrivialDestruction = (traits & 2) != 0,
                    HasTrivialCopyConstruction = (traits & 4) != 0,
                    HasTrivialMoveConstruction = (traits & 8) != 0,
                    HasNothrowCopyAndDestruction = (traits & 16) != 0,
                    HasNothrowDestruction = (traits & 32) != 0,
                    HasCopyConstruction = (traits & 64) != 0,
                }
                : type).ToArray(),
            ExternalValueTypes = verified.Where(entry => !knownTypes.Contains(entry.Key) && (entry.Value & 32) != 0)
                .ToDictionary(entry => entry.Key, entry => new NativeValueTraits(true, (entry.Value & 64) != 0),
                    StringComparer.Ordinal),
        };
    }

    public sealed record Probe(string DeclarationName, string CppName);
}
