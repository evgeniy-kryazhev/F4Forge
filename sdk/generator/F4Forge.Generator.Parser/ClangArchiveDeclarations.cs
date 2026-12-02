using ClangSharp.Interop;
using CppAst;
using F4Forge.Generator.Parser.Model;
using static ClangSharp.Interop.CXChildVisitResult;
using static ClangSharp.Interop.CXCursorKind;
using static ClangSharp.Interop.CXTranslationUnit_Flags;

namespace F4Forge.Generator.Parser;

public static class ClangArchiveDeclarations
{
    /// <summary>Completes the CppAst model and verifies named symbols in the supplied archives.</summary>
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
        var arguments = GetArguments(options);
        using var index = CXIndex.Create();
        using var source = CXUnsavedFile.Create(CppParser.CppAstRootFileName, compilation.InputText);
        // Use the same input and overlay, including bodies when they can instantiate templates.
        var flags = CXTranslationUnit_IncludeAttributedTypes;
        if (!options.ParseFunctionBodies)
        {
            flags |= CXTranslationUnit_SkipFunctionBodies;
        }

        using var unit = CXTranslationUnit.Parse(index, CppParser.CppAstRootFileName, arguments, [source], flags);
        for (uint diagnosticIndex = 0; diagnosticIndex < unit.NumDiagnostics; diagnosticIndex++)
        {
            using var diagnostic = unit.GetDiagnostic(diagnosticIndex);
            if (diagnostic.Severity is >= CXDiagnosticSeverity.CXDiagnostic_Error)
            {
                throw new InvalidDataException($"Clang could not complete native declarations: {diagnostic}");
            }
        }

        var verified = new Dictionary<(NativeSourceLocation Location, string Name), string>();
        var templates = new ClangTemplateDeclarations();
        unit.Cursor.VisitChildren((cursor, _, _) =>
        {
            if (!cursor.IsDeclaration || cursor.Location.IsInSystemHeader)
            {
                return CXChildVisit_Continue;
            }

            if (cursor.Kind == CXCursor_ClassTemplatePartialSpecialization)
            {
                templates.Read(cursor);
                return CXChildVisit_Continue;
            }

            if (cursor.Kind == CXCursor_ClassTemplate)
            {
                templates.ReadInstantiations(cursor);
            }
            else if (cursor.Kind == CXCursor_FunctionTemplate)
            {
                templates.ReadFunctionInstantiations(cursor);
                return CXChildVisit_Continue;
            }
            else if (cursor.Kind is CXCursor_ClassDecl or CXCursor_StructDecl or CXCursor_UnionDecl)
            {
                templates.ReadImplicitMethods(cursor);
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
            if (archiveSymbols.Count != 0 && candidates.Contains(key))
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
        return templates.AddTo(model with { Methods = methods });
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
