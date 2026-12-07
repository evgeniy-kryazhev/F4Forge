using ClangSharp.Interop;
using CppAst;
using F4Forge.Generator.Parser.Model;
using static ClangSharp.Interop.CXChildVisitResult;
using static ClangSharp.Interop.CXCursorKind;
using static ClangSharp.Interop.CXTypeKind;
using static ClangSharp.Interop.CXTranslationUnit_Flags;

namespace F4Forge.Generator.Parser;

public static class ClangArchiveDeclarations
{
    /// <summary>Completes the CppAst model and verifies named symbols in the supplied archives.</summary>
    public static unsafe NativeLibraryModel Verify(
        NativeLibraryModel model,
        CppCompilation compilation,
        CppParserOptions options,
        IReadOnlySet<string> archiveSymbols,
        bool verifyTemplateBodies = true)
    {
        var arguments = GetArguments(options);
        var completed = Read(model, compilation, options, archiveSymbols, arguments);
        return options.ParseFunctionBodies && verifyTemplateBodies
            ? ClangTemplateMethodProbes.Verify(completed, compilation.InputText, arguments)
            : completed;
    }

    private static unsafe NativeLibraryModel Read(
        NativeLibraryModel model,
        CppCompilation compilation,
        CppParserOptions options,
        IReadOnlySet<string> archiveSymbols,
        string[] arguments)
    {
        var candidates = model.Methods.Where(method => method.Location.File is not null)
            .GroupBy(method => (Normalize(method.Location), method.Name))
            .Where(group => group.Count() == 1)
            .ToDictionary(group => group.Key, group => group.Single());
        var nativeTypes = model.Types.GroupBy(type => type.QualifiedName, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        using var index = CXIndex.Create();
        var constructionCandidates = ClangConstructionProbes.FindCandidates(model, options);
        var input = ClangConstructionProbes.AppendQueries(compilation.InputText, constructionCandidates, out _);
        using var source = CXUnsavedFile.Create(CppParser.CppAstRootFileName, input);
        // Use the same input and overlay, including bodies when they can instantiate templates.
        var flags = CXTranslationUnit_IncludeAttributedTypes;
        if (!options.ParseFunctionBodies)
        {
            flags |= CXTranslationUnit_SkipFunctionBodies;
        }

        var probeArguments = arguments.Append("-ferror-limit=0").ToArray();
        using var unit = CXTranslationUnit.Parse(index, CppParser.CppAstRootFileName, probeArguments, [source], flags);
        for (uint diagnosticIndex = 0; diagnosticIndex < unit.NumDiagnostics; diagnosticIndex++)
        {
            using var diagnostic = unit.GetDiagnostic(diagnosticIndex);
            if (diagnostic.Severity is >= CXDiagnosticSeverity.CXDiagnostic_Error)
            {
                throw new InvalidDataException($"Clang could not complete native declarations: {diagnostic}");
            }
        }

        var completed = new Dictionary<(NativeSourceLocation Location, string Name), NativeMethod?>();
        var storageDeclarations = new Dictionary<(NativeSourceLocation Location, string Name), (string Name, NativeAccess Access)>();
        var enumIntegerTypes = new Dictionary<string, NativeTypeReference>(StringComparer.Ordinal);
        var fieldSignatures = new Dictionary<string, NativeFunctionType>(StringComparer.Ordinal);
        var templates = new ClangTemplateDeclarations(archiveSymbols);
        unit.Cursor.VisitChildren((cursor, _, _) =>
        {
            if (!cursor.IsDeclaration || cursor.Location.IsInSystemHeader || ClangConstructionProbes.IsProbeNamespace(cursor))
            {
                return CXChildVisit_Continue;
            }

            if (cursor.Kind == CXCursor_FieldDecl)
            {
                var type = cursor.Type.CanonicalType;
                if (type.kind == CXType_Pointer && type.PointeeType.kind == CXType_FunctionProto &&
                    ClangTemplateDeclarations.ReadType(type.PointeeType).Function is { } signature)
                {
                    fieldSignatures.TryAdd(ClangTemplateDeclarations.Scope(cursor), signature);
                }
                return CXChildVisit_Continue;
            }

            if (cursor.Kind == CXCursor_EnumDecl)
            {
                var integerType = cursor.EnumDecl_IntegerType;
                if (integerType.kind != CXType_Invalid && !cursor.IsAnonymous)
                {
                    enumIntegerTypes.TryAdd(ClangTemplateDeclarations.Scope(cursor), ClangTemplateDeclarations.ReadType(integerType));
                }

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

            if (cursor.Kind is not (CXCursor_FunctionDecl or CXCursor_CXXMethod or CXCursor_ConversionFunction or
                CXCursor_Constructor or CXCursor_Destructor or CXCursor_VarDecl))
            {
                return CXChildVisit_Recurse;
            }

            cursor.Extent.Start.GetFileLocation(out var file, out var line, out var column, out _);
            using var fileName = file.Name;
            using var spelling = cursor.Spelling;
            var location = new NativeSourceLocation(fileName.ToString(), (int)line, (int)column);
            var key = (Normalize(location), spelling.ToString());
            if (cursor.Kind == CXCursor_VarDecl)
            {
                if (!cursor.IsTemplated && HasStorageDefinition(cursor, archiveSymbols))
                {
                    var scope = ClangTemplateDeclarations.Scope(cursor.SemanticParent);
                    var qualifiedName = scope.Length == 0 ? key.Item2 : $"{scope}::{key.Item2}";
                    storageDeclarations.TryAdd(key, (qualifiedName, ClangTemplateDeclarations.Access(cursor)));
                }

                return CXChildVisit_Continue;
            }

            if (candidates.TryGetValue(key, out var method))
            {
                var enriched = CompleteMethod(cursor, method, archiveSymbols, nativeTypes);
                if (!completed.TryAdd(key, enriched) && completed[key]?.DeclarationId != enriched.DeclarationId)
                {
                    // A macro expansion can put more than one declaration at the same source location.
                    completed[key] = null;
                }
            }

            return CXChildVisit_Continue;
        }, clientData: default);

        var methods = model.Methods.Select(method =>
            completed.TryGetValue((Normalize(method.Location), method.Name), out var enriched) && enriched is not null
                ? enriched
                : method).ToArray();
        NativeVariable CompleteVariable(NativeVariable variable)
        {
            if (storageDeclarations.TryGetValue((Normalize(variable.Location), variable.Name), out var declaration))
            {
                return variable with
                {
                    QualifiedName = declaration.Name,
                    Access = declaration.Access,
                    HasStorageDefinition = true,
                };
            }
            if (fieldSignatures.TryGetValue(variable.QualifiedName, out var signature))
            {
                return variable with { CallableSignature = signature };
            }
            return variable;
        }
        var types = model.Types.Select(type => type with
        {
            Fields = type.Fields.Select(CompleteVariable).ToArray(),
            UnderlyingType = type.UnderlyingType ?? enumIntegerTypes.GetValueOrDefault(type.QualifiedName),
        }).ToArray();
        var variables = model.Variables.Select(CompleteVariable).ToArray();
        var completeModel = templates.AddTo(model with { Methods = methods, Types = types, Variables = variables });
        var verified = ClangConstructionProbes.Apply(completeModel, unit, constructionCandidates);
        if (!options.ParseFunctionBodies)
        {
            return verified;
        }

        // Concrete signatures and their public aliases can become visible only after reading template declarations.
        var additionalCandidates = ClangConstructionProbes.FindCandidates(verified, options, constructionCandidates);
        if (additionalCandidates.Length == 0)
        {
            return verified;
        }

        var additionalInput = ClangConstructionProbes.AppendQueries(compilation.InputText, additionalCandidates, out var firstQueryLine);
        using var additionalSource = CXUnsavedFile.Create(CppParser.CppAstRootFileName, additionalInput);
        if (unit.Reparse([additionalSource], unit.DefaultReparseOptions) != CXErrorCode.CXError_Success)
        {
            return verified;
        }

        var rejected = new HashSet<int>();
        for (uint diagnosticIndex = 0; diagnosticIndex < unit.NumDiagnostics; diagnosticIndex++)
        {
            using var diagnostic = unit.GetDiagnostic(diagnosticIndex);
            if (diagnostic.Severity < CXDiagnosticSeverity.CXDiagnostic_Error)
            {
                continue;
            }

            var probeIndex = FindProbeIndex(diagnostic, firstQueryLine, (uint)additionalCandidates.Length);
            if (probeIndex is not { } failed)
            {
                return verified;
            }

            rejected.Add(failed);
        }

        return ClangConstructionProbes.Apply(verified, unit, additionalCandidates, rejected);
    }

    public static int? FindProbeIndex(CXDiagnostic diagnostic, uint firstLine, uint count)
    {
        var location = diagnostic.Location;
        if (location.IsFromMainFile)
        {
            location.GetFileLocation(out _, out var line, out _, out _);
            if (line >= firstLine && line - firstLine < count)
            {
                return (int)(line - firstLine);
            }
        }

        var children = diagnostic.ChildDiagnostics;
        for (uint index = 0; index < children.NumDiagnostics; index++)
        {
            using var child = children.GetDiagnostic(index);
            if (FindProbeIndex(child, firstLine, count) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    private static bool HasStorageDefinition(CXCursor cursor, IReadOnlySet<string> archiveSymbols)
    {
        if (cursor.IsDefinition || cursor.Definition.IsDefinition)
        {
            return true;
        }

        using var mangling = cursor.Mangling;
        return archiveSymbols.Contains(mangling.ToString());
    }

    private static NativeMethod CompleteMethod(
        CXCursor cursor,
        NativeMethod method,
        IReadOnlySet<string> archiveSymbols,
        IReadOnlyDictionary<string, NativeType> nativeTypes)
    {
        using var usr = cursor.Usr;
        var declarationId = usr.ToString();
        var definition = cursor.Definition;
        var visibleInlineDefinition = !definition.IsNull && definition.IsFunctionInlined && definition.HasBody;
        var templateArguments = cursor.SpecializedCursorTemplate.Kind == CXCursor_FunctionTemplate
            ? ClangTemplateDeclarations.ReadFunctionTemplateArguments(cursor)
            : method.TemplateArguments;
        var qualifiedName = method.QualifiedName;
        if (templateArguments.Count != 0 && qualifiedName.EndsWith(method.Name, StringComparison.Ordinal))
        {
            qualifiedName += $"<{string.Join(", ", templateArguments.Select(argument => argument.Spelling))}>";
        }
        string? linkageName = null;
        if ((!method.IsVirtual || method.Kind == NativeMethodKind.Destructor) &&
            !(method.IsInline && method.HasBody) && !method.IsDeleted && !cursor.IsTemplated)
        {
            using var mangling = cursor.Mangling;
            var symbol = mangling.ToString();
            if (symbol.Length != 0)
            {
                linkageName = symbol;
            }
        }

        var archiveSymbol = linkageName is not null && archiveSymbols.Contains(linkageName) ? linkageName : null;
        var hasCallableDeclaration = method.IsVirtual || method.HasBody || visibleInlineDefinition || archiveSymbol is not null;
        var parameters = method.Parameters;
        if (cursor.NumArguments == parameters.Count)
        {
            parameters = parameters.Select((parameter, index) =>
            {
                var type = cursor.GetArgument((uint)index).Type.CanonicalType;
                var modeledType = BridgeValueTypes.Unwrap(parameter.Type);
                while (modeledType.Kind is NativeTypeKind.Reference or NativeTypeKind.Pointer &&
                    modeledType.ElementType is { } element)
                {
                    modeledType = BridgeValueTypes.Unwrap(element);
                }
                if (modeledType.TemplateArguments.Any(argument => argument.Type?.Kind == NativeTypeKind.Function))
                {
                    // CppAst can omit parameter types inside function template arguments.
                    var completedType = ClangTemplateDeclarations.ReadType(type);
                    parameter = parameter with { Type = CompleteSignatureType(completedType, type, nativeTypes) };
                }
                else if (hasCallableDeclaration)
                {
                    // The function type includes parameter adjustments such as array-to-pointer decay.
                    var parameterType = cursor.Type.GetArgType((uint)index);
                    parameter = parameter with { Type = CompleteSignatureType(parameter.Type, parameterType, nativeTypes) };
                }
                var target = type.kind == CXType_Pointer ? type.PointeeType : default;
                if (target.kind == CXType_FunctionProto && !target.IsFunctionTypeVariadic &&
                    ClangTemplateDeclarations.ReadType(target).Function is { } callback)
                {
                    using var spelling = target.Spelling;
                    return parameter with
                    {
                        CallbackSignature = callback with
                        {
                            IsNoexcept = spelling.ToString().EndsWith(" noexcept", StringComparison.Ordinal),
                        },
                    };
                }

                return parameter;
            }).ToArray();
        }

        return method with
        {
            QualifiedName = qualifiedName,
            DeclarationId = declarationId.Length == 0 ? null : declarationId,
            IsImplicit = method.IsImplicit || IsImplicitMethod(cursor),
            IsStatic = method.IsStatic || cursor.CXXMethod_IsStatic,
            IsInline = method.IsInline || visibleInlineDefinition,
            HasBody = method.HasBody || visibleInlineDefinition,
            HasConstraints = cursor.NumAssociatedConstraints > 0,
            IsDefaulted = method.IsDefaulted || cursor.CXXMethod_IsDefaulted,
            IsDeleted = method.IsDeleted || cursor.IsDeleted,
            IsConversion = cursor.Kind == CXCursor_ConversionFunction,
            ReturnType = cursor.Kind == CXCursor_ConversionFunction
                ? ClangTemplateDeclarations.ReadType(cursor.ResultType)
                : method.ReturnType is { } result && hasCallableDeclaration
                    ? CompleteSignatureType(result, cursor.ResultType, nativeTypes) : method.ReturnType,
            IsImmediate = IsImmediateFunction(cursor),
            LinkageName = linkageName,
            ArchiveSymbol = archiveSymbol,
            Parameters = parameters,
            TemplateArguments = templateArguments,
            RefQualifier = cursor.Type.CXXRefQualifier switch
            {
                CXRefQualifierKind.CXRefQualifier_LValue => "&",
                CXRefQualifierKind.CXRefQualifier_RValue => "&&",
                _ => null,
            },
        };
    }

    private static NativeTypeReference CompleteSignatureType(
        NativeTypeReference modeled,
        CXType compilerType,
        IReadOnlyDictionary<string, NativeType> nativeTypes)
    {
        if (compilerType.kind == CXType_Invalid || BridgeMethodCatalog.HasNamedSignatureType(modeled, nativeTypes))
        {
            return modeled;
        }

        var resolved = MarkResolved(ClangTemplateDeclarations.ReadExactType(compilerType.CanonicalType));
        return BridgeMethodCatalog.HasNamedSignatureType(resolved, nativeTypes) ? resolved : modeled;
    }

    private static NativeTypeReference MarkResolved(NativeTypeReference type) => type with
    {
        HasCompilerResolvedName = true,
        ElementType = type.ElementType is { } element ? MarkResolved(element) : null,
    };

    public static bool IsImplicitMethod(CXCursor cursor) =>
        cursor.IsImplicit || (cursor.Kind == CXCursor_CXXMethod &&
            cursor.CXXMethod_IsDefaulted && !cursor.IsExplicitlyDefaulted);

    /// <summary>Checks the declaration specifiers for a consteval function.</summary>
    public static bool IsImmediateFunction(CXCursor cursor)
    {
        var unit = cursor.TranslationUnit;
        var tokens = unit.Tokenize(CXSourceRange.Create(cursor.Extent.Start, cursor.Location));
        try
        {
            foreach (var token in tokens)
            {
                if (token.Kind != CXTokenKind.CXToken_Keyword)
                {
                    continue;
                }

                using var keyword = token.GetSpelling(unit);
                if (keyword.ToString() == "consteval")
                {
                    return true;
                }
            }

            return false;
        }
        finally
        {
            unit.DisposeTokens(tokens);
        }
    }

    private static NativeSourceLocation Normalize(NativeSourceLocation location) =>
        location with { File = location.File?.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar) };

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
