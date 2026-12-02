using ClangSharp.Interop;
using CppAst;
using F4Forge.Generator.Parser.Model;
using static ClangSharp.Interop.CXChildVisitResult;
using static ClangSharp.Interop.CXCursorKind;

namespace F4Forge.Generator.Parser;

public static class ClangArchiveDeclarations
{
    public static unsafe NativeLibraryModel Verify(
        NativeLibraryModel model,
        CppCompilation compilation,
        CppParserOptions options,
        IReadOnlySet<string> archiveSymbols)
    {
        var candidates = model.Methods
            .Where(method => method.Location.File is not null &&
                method.Kind is NativeMethodKind.FreeFunction or NativeMethodKind.MemberFunction &&
                !method.IsVirtual && !(method.IsInline && method.HasBody) && !method.IsDeleted)
            .Select(method => (method.Location, method.Name))
            .ToHashSet();
        if (candidates.Count == 0)
        {
            return model;
        }

        var arguments = GetArguments(options);
        using var index = CXIndex.Create();
        using var source = CXUnsavedFile.Create(CppParser.CppAstRootFileName, compilation.InputText);
        // CppAst disposes its translation unit and does not retain decorated symbols.
        // Reuse the same input and overlay to read the compiler's exact overload names.
        using var unit = CXTranslationUnit.Parse(index, CppParser.CppAstRootFileName, arguments, [source],
            CXTranslationUnit_Flags.CXTranslationUnit_SkipFunctionBodies);
        for (uint diagnosticIndex = 0; diagnosticIndex < unit.NumDiagnostics; diagnosticIndex++)
        {
            using var diagnostic = unit.GetDiagnostic(diagnosticIndex);
            if (diagnostic.Severity is >= CXDiagnosticSeverity.CXDiagnostic_Error)
            {
                throw new InvalidDataException($"Clang could not verify archive symbols: {diagnostic}");
            }
        }

        var verified = new Dictionary<(NativeSourceLocation Location, string Name), string>();
        unit.Cursor.VisitChildren((cursor, _, _) =>
        {
            if (!cursor.IsDeclaration || (!options.ParseSystemIncludes && cursor.Location.IsInSystemHeader))
            {
                return CXChildVisit_Continue;
            }

            if (cursor.Kind is not (CXCursor_FunctionDecl or CXCursor_CXXMethod or CXCursor_ConversionFunction))
            {
                return CXChildVisit_Recurse;
            }

            cursor.Extent.Start.GetFileLocation(out var file, out var line, out var column, out _);
            using var fileName = file.Name;
            using var spelling = cursor.Spelling;
            var location = new NativeSourceLocation(fileName.ToString(), (int)line, (int)column);
            var key = (location, spelling.ToString());
            if (candidates.Contains(key))
            {
                using var mangling = cursor.Mangling;
                var name = mangling.ToString();
                if (archiveSymbols.Contains(name))
                {
                    verified.TryAdd(key, name);
                }
            }

            return CXChildVisit_Continue;
        }, clientData: default);

        var methods = model.Methods.Select(method =>
            verified.TryGetValue((method.Location, method.Name), out var symbol)
                ? method with { ArchiveSymbol = symbol }
                : method).ToArray();
        return model with { Methods = methods };
    }

    private static string[] GetArguments(CppParserOptions options)
    {
        var arguments = new List<string>(options.AdditionalArguments);
        arguments.AddRange(options.IncludeFolders.Select(path => $"-I{Path.GetFullPath(path)}"));
        arguments.AddRange(options.SystemIncludeFolders.Select(path => $"-isystem{Path.GetFullPath(path)}"));
        arguments.AddRange(options.Defines.Select(define => $"-D{define}"));
        var language = options.ParserKind switch
        {
            CppParserKind.Cpp => "-xc++",
            CppParserKind.C => "-xc",
            CppParserKind.ObjC => "-xobjective-c",
            _ => null,
        };
        if (language is not null)
        {
            arguments.Add(language);
        }

        if (!arguments.Any(argument => argument.StartsWith("--target=", StringComparison.Ordinal)))
        {
            var cpu = options.TargetCpu switch
            {
                CppTargetCpu.X86 => "i686",
                CppTargetCpu.X86_64 => "x86_64",
                CppTargetCpu.ARM => "arm",
                CppTargetCpu.ARM64 => "aarch64",
                _ => throw new ArgumentOutOfRangeException(nameof(options), "Unsupported Clang target CPU."),
            };
            arguments.Add($"--target={cpu}{options.TargetCpuSub}-{options.TargetVendor}-{options.TargetSystem}-{options.TargetAbi}");
        }

        return arguments.ToArray();
    }
}
