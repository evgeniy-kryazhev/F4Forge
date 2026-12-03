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
                if (type is { TemplateName: not null, DeclarationName: { } name } &&
                    types.GetValueOrDefault(name) is { IsDefinition: true, SizeInBytes: > 0 } &&
                    !probes.ContainsKey(name) &&
                    BridgeMethodCatalog.FormatRecordProbe(type, types) is { } spelling)
                {
                    probes.Add(name, spelling);
                }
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
        for (var index = 0; index < candidates.Count; index++)
        {
            var name = $"::{candidates[index].CppName}";
            source.AppendLine($"constexpr int Check{index} = (__is_constructible({name}) ? 1 : 0) |");
            source.AppendLine($"    (__is_trivially_destructible({name}) ? 2 : 0) |");
            source.AppendLine($"    (__is_trivially_constructible({name}, const {name}&) ? 4 : 0) |");
            source.AppendLine($"    (__is_trivially_constructible({name}, {name}&&) ? 8 : 0) |");
            source.AppendLine($"    (__is_nothrow_constructible({name}, const {name}&) && __is_nothrow_destructible({name}) ? 16 : 0);");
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
            if (!cursor.Location.IsFromMainFile || cursor.Kind != CXCursor_Namespace)
            {
                return CXChildVisit_Continue;
            }

            using var name = cursor.Spelling;
            if (name.ToString() != ProbeNamespace)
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

        return model with
        {
            Types = model.Types.Select(type => verified.TryGetValue(type.QualifiedName, out var traits)
                ? type with
                {
                    HasVerifiedDefaultConstruction = (traits & 3) == 3,
                    HasTrivialDestruction = (traits & 2) != 0,
                    HasTrivialCopyConstruction = (traits & 4) != 0,
                    HasTrivialMoveConstruction = (traits & 8) != 0,
                    HasNothrowCopyAndDestruction = (traits & 16) != 0,
                }
                : type).ToArray(),
        };
    }

    public sealed record Probe(string DeclarationName, string CppName);
}
