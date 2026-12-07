using System.Globalization;
using ClangSharp.Interop;
using F4Forge.Generator.Parser.Model;
using static ClangSharp.Interop.CXChildVisitResult;
using static ClangSharp.Interop.CXCursorKind;
using static ClangSharp.Interop.CXTypeKind;
using static ClangSharp.Interop.CX_CXXAccessSpecifier;

namespace F4Forge.Generator.Parser;

/// <summary>Reads template specializations and implicit methods omitted from the CppAst model.</summary>
public sealed class ClangTemplateDeclarations(IReadOnlySet<string> archiveSymbols)
{
    private readonly Dictionary<string, NativeType> types = new(StringComparer.Ordinal);
    private readonly Dictionary<string, NativeMethod> methods = new(StringComparer.Ordinal);

    /// <summary>Reads a partial specialization and its members in the active translation unit.</summary>
    /// <param name="cursor">A Clang cursor for the specialization.</param>
    public void Read(CXCursor cursor)
    {
        ReadRecord(cursor, owner: null);
    }

    /// <summary>Reads complete specializations already instantiated in the translation unit.</summary>
    /// <param name="template">A Clang cursor for the primary class template.</param>
    public void ReadInstantiations(CXCursor template)
    {
        var specializationCount = template.NumSpecializations;
        for (var index = 0; index < specializationCount; index++)
        {
            var specialization = template.GetSpecialization((uint)index);
            if (specialization.IsCompleteDefinition)
            {
                ReadRecord(specialization, owner: null);
            }
        }
    }

    /// <summary>Reads the compiler's concrete instances of a function template.</summary>
    /// <param name="template">A Clang cursor for the function template.</param>
    public void ReadFunctionInstantiations(CXCursor template)
    {
        ReadFunctionInstantiations(template, RecordOwner(template));
    }

    /// <summary>Reads implicit special members materialized by the compiler.</summary>
    /// <param name="record">The declaring class, struct, or union.</param>
    public void ReadImplicitMethods(CXCursor record)
    {
        if (record.IsCompleteDefinition && !record.IsAnonymous)
        {
            ReadImplicitMethods(record, Scope(record));
        }
    }

    /// <summary>Adds the compiler declarations to the existing CppAst model.</summary>
    /// <param name="model">The model created by CppAst.</param>
    /// <returns>The combined model with derived events rediscovered.</returns>
    public NativeLibraryModel AddTo(NativeLibraryModel model)
    {
        if (types.Count == 0 && methods.Count == 0)
        {
            return model;
        }

        var allTypes = model.Types.Where(type => !types.ContainsKey(type.QualifiedName)).Concat(types.Values).ToArray();
        var existingMethods = model.Methods.Select(method => (method.QualifiedName, Normalize(method.Location))).ToHashSet();
        var allMethods = model.Methods.Concat(methods.Values.Where(method =>
            !existingMethods.Contains((method.QualifiedName, Normalize(method.Location))))).ToArray();
        return model with
        {
            Types = allTypes,
            Methods = allMethods,
            Events = CommonLibEventDiscovery.Find(allTypes, allMethods),
        };
    }

    private unsafe void ReadRecord(CXCursor cursor, string? owner)
    {
        var location = Location(cursor);
        var name = Spelling(cursor);
        var scope = owner ?? Scope(cursor.SemanticParent);
        var qualifiedName = InstantiatedName(cursor) ?? Qualify(scope, NameOrLocation(DisplayName(cursor), location));
        if (types.TryGetValue(qualifiedName, out var existing) && existing.IsDefinition == true)
        {
            return;
        }

        var bases = new List<NativeBaseType>();
        var fields = new List<NativeVariable>();
        var seen = new HashSet<CXCursor>();
        var template = cursor.SpecializedCursorTemplate;
        var kind = cursor.Kind is CXCursor_ClassTemplate or CXCursor_ClassTemplatePartialSpecialization
            ? cursor.TemplateCursorKind : cursor.Kind;
        void ReadMember(CXCursor child)
        {
            if (!seen.Add(child))
            {
                return;
            }

            switch (child.Kind)
            {
                case CXCursor_CXXBaseSpecifier:
                    bases.Add(new NativeBaseType(ReadType(child.Type), Access(child), child.IsVirtualBase));
                    break;
                case CXCursor_FieldDecl:
                case CXCursor_VarDecl:
                    var offset = child.OffsetOfField;
                    var width = child.FieldDeclBitWidth;
                    var fieldName = Spelling(child);
                    fields.Add(new NativeVariable(fieldName, Qualify(qualifiedName, fieldName), ReadType(child.Type),
                        Access(child), Location(child), child.StorageClass.ToString().Replace("CX_SC_", ""), null,
                        offset >= 0 ? offset / 8 : null, width >= 0 ? width : null));
                    break;
                case CXCursor_CXXMethod:
                case CXCursor_Constructor:
                case CXCursor_Destructor:
                case CXCursor_ConversionFunction:
                    ReadMethod(child, qualifiedName);
                    break;
                case CXCursor_FunctionTemplate:
                    ReadMethod(child, qualifiedName);
                    ReadFunctionInstantiations(child, qualifiedName);
                    break;
                case CXCursor_ClassDecl:
                case CXCursor_StructDecl:
                case CXCursor_UnionDecl:
                case CXCursor_ClassTemplate:
                case CXCursor_ClassTemplatePartialSpecialization:
                    if (!child.IsImplicit)
                    {
                        ReadRecord(child, qualifiedName);
                    }

                    break;
                case CXCursor_TypedefDecl:
                case CXCursor_TypeAliasDecl:
                case CXCursor_TypeAliasTemplateDecl:
                    var alias = child.Kind == CXCursor_TypeAliasTemplateDecl ? child.TemplatedDecl : child;
                    var aliasName = Spelling(child);
                    var qualifiedAlias = Qualify(qualifiedName, aliasName);
                    types.TryAdd(qualifiedAlias, new NativeType(aliasName, qualifiedAlias, qualifiedName,
                        NativeTypeKind.Alias, Access(alias), Location(child))
                    {
                        IsDefinition = true,
                        UnderlyingType = ReadType(alias.TypedefDeclUnderlyingType),
                        TemplateParameters = ReadTemplateParameters(child),
                    });
                    break;
                case CXCursor_EnumDecl:
                    ReadEnum(child, qualifiedName);
                    break;
            }
        }

        cursor.VisitChildren((child, _, _) =>
        {
            ReadMember(child);
            return CXChildVisit_Continue;
        }, clientData: default);
        // libclang's public visitor omits members materialized from a template pattern.
        // The underlying record's declaration context contains the substituted members.
        var memberCount = cursor.NumDecls;
        for (var index = 0; index < memberCount; index++)
        {
            ReadMember(cursor.GetDecl((uint)index));
        }

        types[qualifiedName] = new NativeType(name, qualifiedName, owner ?? RecordOwner(cursor), RecordKind(kind),
            Access(cursor), location)
        {
            IsDefinition = cursor.IsDefinition,
            IsAnonymous = cursor.IsAnonymous,
            IsAbstract = cursor.CXXRecord_IsAbstract,
            SizeInBytes = PositiveSize(cursor.Type.SizeOf),
            AlignmentInBytes = PositiveSize(cursor.Type.AlignOf),
            Bases = bases,
            Fields = fields,
            TemplateName = template.IsNull ? null : Qualify(Scope(template.SemanticParent), Spelling(template)),
            TemplateParameters = ReadTemplateParameters(cursor),
            TemplateArguments = ReadTemplateArguments(cursor.Type),
        };
    }

    private void ReadImplicitMethods(CXCursor record, string owner)
    {
        var memberCount = record.NumDecls;
        for (var index = 0; index < memberCount; index++)
        {
            var member = record.GetDecl((uint)index);
            if ((member.Kind is CXCursor_Constructor or CXCursor_Destructor or CXCursor_CXXMethod) && member.IsImplicit)
            {
                ReadMethod(member, owner);
            }
        }
    }

    private void ReadFunctionInstantiations(CXCursor template, string? owner)
    {
        var specializationCount = template.NumSpecializations;
        for (var index = 0; index < specializationCount; index++)
        {
            var specialization = template.GetSpecialization((uint)index);
            if (!specialization.IsNull)
            {
                ReadMethod(specialization, owner);
            }
        }
    }

    private unsafe void ReadEnum(CXCursor cursor, string owner)
    {
        var name = Spelling(cursor);
        var qualifiedName = Qualify(owner, NameOrLocation(name, Location(cursor)));
        var values = new List<NativeEnumValue>();
        cursor.VisitChildren((child, _, _) =>
        {
            if (child.Kind == CXCursor_EnumConstantDecl)
            {
                values.Add(new NativeEnumValue(Spelling(child), child.EnumConstantDeclValue, null));
            }

            return CXChildVisit_Continue;
        }, clientData: default);
        types[qualifiedName] = new NativeType(name, qualifiedName, owner, NativeTypeKind.Enum, Access(cursor), Location(cursor))
        {
            IsDefinition = cursor.IsDefinition,
            SizeInBytes = PositiveSize(cursor.Type.SizeOf),
            UnderlyingType = ReadType(cursor.EnumDecl_IntegerType),
            EnumValues = values,
        };
    }

    private void ReadMethod(CXCursor cursor, string? owner)
    {
        var declaration = cursor.Kind == CXCursor_FunctionTemplate ? cursor.TemplatedDecl : cursor;
        var name = Spelling(declaration);
        var kind = declaration.Kind switch
        {
            CXCursor_Constructor => NativeMethodKind.Constructor,
            CXCursor_Destructor => NativeMethodKind.Destructor,
            CXCursor_FunctionDecl when owner is null => NativeMethodKind.FreeFunction,
            _ => NativeMethodKind.MemberFunction,
        };
        var parameters = new List<NativeParameter>();
        var parameterCount = declaration.NumArguments;
        for (var index = 0; index < parameterCount; index++)
        {
            var parameter = declaration.GetArgument((uint)index);
            parameters.Add(new NativeParameter(Spelling(parameter), ReadType(parameter.Type), null));
        }

        using var usr = cursor.Usr;
        using var signature = declaration.Type.Spelling;
        var location = Location(cursor);
        var isFunctionSpecialization = declaration.SpecializedCursorTemplate.Kind == CXCursor_FunctionTemplate;
        var templateArguments = isFunctionSpecialization ? ReadFunctionTemplateArguments(declaration) : [];
        var specializedName = !isFunctionSpecialization ? name
            : $"{name}<{string.Join(", ", templateArguments.Select(argument => argument.Spelling))}>";
        var qualifiedName = Qualify(owner ?? Scope(cursor.SemanticParent), specializedName);
        var pattern = declaration.TemplateInstantiationPattern;
        string? archiveSymbol = null;
        if (!declaration.IsTemplated && !declaration.IsDeleted && archiveSymbols.Count != 0)
        {
            using var mangling = declaration.Mangling;
            var symbol = mangling.ToString();
            if (archiveSymbols.Contains(symbol))
            {
                archiveSymbol = symbol;
            }
        }

        var method = new NativeMethod(name, qualifiedName, owner, kind, Access(declaration), location,
            kind is NativeMethodKind.FreeFunction or NativeMethodKind.MemberFunction ? ReadType(declaration.ResultType) : null,
            parameters, CallingConvention(declaration.Type), declaration.Linkage.ToString().Replace("CXLinkage_", ""))
        {
            IsStatic = declaration.CXXMethod_IsStatic,
            IsConst = declaration.CXXMethod_IsConst,
            IsVirtual = declaration.CXXMethod_IsVirtual,
            IsPureVirtual = declaration.CXXMethod_IsPureVirtual,
            IsInline = declaration.IsFunctionInlined,
            HasBody = declaration.HasBody,
            HasConstraints = declaration.NumAssociatedConstraints > 0,
            HasConcreteTemplateDefinition = owner?.Contains('<') == true && !declaration.IsTemplated &&
                declaration.HasBody && declaration.IsThisDeclarationADefinition,
            HasTemplateDefinitionPattern = !declaration.IsTemplated && !pattern.IsNull && pattern.HasBody,
            IsConversion = declaration.Kind == CXCursor_ConversionFunction,
            IsImmediate = ClangArchiveDeclarations.IsImmediateFunction(declaration),
            DeclarationId = usr.ToString(),
            ArchiveSymbol = archiveSymbol,
            RefQualifier = declaration.Type.CXXRefQualifier switch
            {
                CXRefQualifierKind.CXRefQualifier_LValue => "&",
                CXRefQualifierKind.CXRefQualifier_RValue => "&&",
                _ => null,
            },
            IsDeleted = declaration.IsDeleted,
            IsDefaulted = declaration.CXXMethod_IsDefaulted,
            IsVariadic = declaration.IsVariadic,
            IsImplicit = ClangArchiveDeclarations.IsImplicitMethod(declaration),
            TemplateParameters = ReadTemplateParameters(cursor),
            TemplateArguments = templateArguments,
        };
        methods.TryAdd($"{qualifiedName}|{usr}|{signature}", method);
    }

    public static IReadOnlyList<NativeTemplateArgument> ReadFunctionTemplateArguments(CXCursor cursor)
    {
        var arguments = new List<NativeTemplateArgument>();
        var argumentCount = cursor.NumTemplateArguments;
        for (var index = 0; index < argumentCount; index++)
        {
            using var argument = cursor.GetTemplateArgument((uint)index);
            arguments.Add(ReadTemplateArgument(argument));
        }

        return arguments;
    }

    /// <summary>Projects a compiler type into the same representation used for CppAst types.</summary>
    public static NativeTypeReference ReadType(CXType type) => ReadType(type, templateDepth: 1);

    public static NativeTypeReference ReadExactType(CXType type) => ReadType(type, templateDepth: int.MaxValue);

    private static NativeTypeReference ReadType(CXType type, int templateDepth)
    {
        using var spelling = type.Spelling;
        var text = spelling.ToString();
        if (type.IsConstQualified || type.IsVolatileQualified)
        {
            var qualifier = type.IsConstQualified && type.IsVolatileQualified ? "Const, Volatile"
                : type.IsConstQualified ? "Const" : "Volatile";
            return new NativeTypeReference(text, NativeTypeKind.Qualified)
            {
                Qualifier = qualifier,
                ElementType = ReadType(type.UnqualifiedType, templateDepth),
            };
        }

        switch (type.kind)
        {
            case CXType_Pointer:
            case CXType_LValueReference:
            case CXType_RValueReference:
                return new NativeTypeReference(text, type.kind == CXType_Pointer ? NativeTypeKind.Pointer : NativeTypeKind.Reference)
                {
                    ElementType = ReadType(type.PointeeType, templateDepth),
                };
            case CXType_ConstantArray:
            case CXType_IncompleteArray:
            case CXType_DependentSizedArray:
                return new NativeTypeReference(text, NativeTypeKind.Array)
                {
                    ElementType = ReadType(type.ArrayElementType, templateDepth),
                    ArrayLength = type.ArraySize is >= 0 and <= int.MaxValue ? (int)type.ArraySize : null,
                };
            case CXType_FunctionProto:
            case CXType_FunctionNoProto:
                var parameters = new List<NativeTypeReference>();
                var parameterCount = type.NumArgTypes;
                for (var index = 0; index < parameterCount; index++)
                {
                    parameters.Add(ReadType(type.GetArgType((uint)index), templateDepth));
                }

                return new NativeTypeReference(text, NativeTypeKind.Function)
                {
                    Function = new NativeFunctionType(ReadType(type.ResultType, templateDepth),
                        parameters, CallingConvention(type))
                    {
                        IsVariadic = type.IsFunctionTypeVariadic,
                        IsNoexcept = text.EndsWith(" noexcept", StringComparison.Ordinal),
                    },
                };
            case CXType_Typedef:
                var alias = type.Declaration;
                return new NativeTypeReference(text, NativeTypeKind.Alias)
                {
                    DeclarationName = Scope(alias),
                    Access = Access(alias),
                    ElementType = ReadType(alias.TypedefDeclUnderlyingType, templateDepth),
                    HasCompilerResolvedName = HasPublicName(alias),
                };
            case CXType_Elaborated:
                return ReadType(type.NamedType, templateDepth) with { Spelling = text };
            case CXType_Record:
            case CXType_Enum:
                var declaration = type.Declaration;
                var template = declaration.SpecializedCursorTemplate;
                return new NativeTypeReference(text, type.kind == CXType_Enum ? NativeTypeKind.Enum : RecordKind(declaration.Kind))
                {
                    DeclarationName = Scope(declaration),
                    Access = Access(declaration),
                    TemplateName = template.IsNull ? null : Qualify(Scope(template.SemanticParent), Spelling(template)),
                    TemplateArguments = templateDepth > 0 ? ReadTemplateArguments(type, templateDepth - 1) : [],
                };
            default:
                var kind = type.kind is >= CXType_FirstBuiltin and <= CXType_LastBuiltin
                    ? NativeTypeKind.Primitive : NativeTypeKind.Unresolved;
                var canonical = type.CanonicalType;
                if (kind == NativeTypeKind.Unresolved && canonical.kind != CXType_Invalid && canonical != type)
                {
                    return new NativeTypeReference(text, NativeTypeKind.Alias)
                    {
                        ElementType = ReadType(canonical, templateDepth),
                    };
                }

                return new NativeTypeReference(text, kind)
                {
                    PrimitiveKind = type.kind switch
                    {
                        CXType_Void => NativePrimitiveKind.Void,
                        CXType_Bool => NativePrimitiveKind.Bool,
                        CXType_Char_S or CXType_Char_U => NativePrimitiveKind.Char,
                        CXType_SChar => NativePrimitiveKind.SignedChar,
                        CXType_UChar => NativePrimitiveKind.UnsignedChar,
                        CXType_WChar => NativePrimitiveKind.WideChar,
                        CXType_Char16 => NativePrimitiveKind.Char16,
                        CXType_Char32 => NativePrimitiveKind.Char32,
                        CXType_Short => NativePrimitiveKind.Short,
                        CXType_UShort => NativePrimitiveKind.UnsignedShort,
                        CXType_Int => NativePrimitiveKind.Int,
                        CXType_UInt => NativePrimitiveKind.UnsignedInt,
                        CXType_Long => NativePrimitiveKind.Long,
                        CXType_ULong => NativePrimitiveKind.UnsignedLong,
                        CXType_LongLong => NativePrimitiveKind.LongLong,
                        CXType_ULongLong => NativePrimitiveKind.UnsignedLongLong,
                        CXType_Float => NativePrimitiveKind.Float,
                        CXType_Double => NativePrimitiveKind.Double,
                        CXType_NullPtr => NativePrimitiveKind.NullPtr,
                        _ => null,
                    },
                };
        }
    }

    private static IReadOnlyList<NativeTemplateArgument> ReadTemplateArguments(CXType type, int templateDepth = 0)
    {
        var arguments = new List<NativeTemplateArgument>();
        var argumentCount = type.NumTemplateArguments;
        for (var index = 0; index < argumentCount; index++)
        {
            using var argument = type.GetTemplateArgument((uint)index);
            arguments.Add(ReadTemplateArgument(argument, templateDepth));
        }

        return arguments;
    }

    private static NativeTemplateArgument ReadTemplateArgument(CX_TemplateArgument argument, int templateDepth = 0)
    {
        switch (argument.kind)
        {
            case CXTemplateArgumentKind.CXTemplateArgumentKind_Type:
                var type = ReadType(argument.AsType, templateDepth);
                return new NativeTemplateArgument(type.Spelling, type);
            case CXTemplateArgumentKind.CXTemplateArgumentKind_Integral:
                var integral = argument.AsIntegral;
                var integralType = ReadType(argument.IntegralType, templateDepth: 0);
                return new NativeTemplateArgument(argument.IntegralType.kind == CXType_Bool
                    ? (integral == 0 ? "false" : "true")
                    : integral.ToString(CultureInfo.InvariantCulture), null)
                {
                    ValueType = integralType,
                };
            case CXTemplateArgumentKind.CXTemplateArgumentKind_Declaration:
                return new NativeTemplateArgument(Scope(argument.AsDecl), null);
            case CXTemplateArgumentKind.CXTemplateArgumentKind_NullPtr:
                return new NativeTemplateArgument("nullptr", null);
            case CXTemplateArgumentKind.CXTemplateArgumentKind_Template:
                var declaration = argument.AsTemplate.AsTemplateDecl;
                var name = Qualify(Scope(declaration.SemanticParent), Spelling(declaration));
                return new NativeTemplateArgument(name, null)
                {
                    TemplateDeclaration = declaration.IsNull || Access(declaration) is NativeAccess.Private or NativeAccess.Protected
                        ? null : name,
                };
            case CXTemplateArgumentKind.CXTemplateArgumentKind_Pack:
                var elements = new List<string>();
                var elementCount = argument.NumPackElements;
                for (var index = 0; index < elementCount; index++)
                {
                    using var element = argument.GetPackElement((uint)index);
                    elements.Add(ReadTemplateArgument(element, templateDepth).Spelling);
                }

                return new NativeTemplateArgument(string.Join(", ", elements), null);
            default:
                return new NativeTemplateArgument(argument.kind.ToString().Replace("CXTemplateArgumentKind_", ""), null);
        }
    }

    private static IReadOnlyList<string> ReadTemplateParameters(CXCursor cursor)
    {
        if (cursor.Kind is not (CXCursor_ClassTemplate or CXCursor_ClassTemplatePartialSpecialization or
            CXCursor_FunctionTemplate or CXCursor_TypeAliasTemplateDecl))
        {
            return [];
        }

        var parameters = new List<string>();
        var parameterCount = cursor.GetNumTemplateParameters(0);
        for (var index = 0; index < parameterCount; index++)
        {
            parameters.Add(Spelling(cursor.GetTemplateParameter(0, (uint)index)));
        }

        return parameters;
    }

    private static string? RecordOwner(CXCursor cursor)
    {
        var owner = cursor.SemanticParent;
        return owner.Kind is CXCursor_ClassDecl or CXCursor_StructDecl or CXCursor_UnionDecl or
            CXCursor_ClassTemplate or CXCursor_ClassTemplatePartialSpecialization ? Scope(owner) : null;
    }

    public static string Scope(CXCursor cursor)
    {
        var names = new Stack<string>();
        while (!cursor.IsNull && cursor.Kind != CXCursor_TranslationUnit)
        {
            if (InstantiatedName(cursor) is { } instantiatedName)
            {
                names.Push(instantiatedName);
                break;
            }

            var name = DisplayName(cursor);
            if (name.Length != 0)
            {
                names.Push(name);
            }

            cursor = cursor.SemanticParent;
        }

        return string.Join("::", names);
    }

    private static string? InstantiatedName(CXCursor cursor)
    {
        if (cursor.Kind is not (CXCursor_ClassDecl or CXCursor_StructDecl or CXCursor_UnionDecl) ||
            cursor.SpecializedCursorTemplate.IsNull)
        {
            return null;
        }

        using var name = cursor.Type.CanonicalType.Spelling;
        var spelling = name.ToString();
        return spelling.Length == 0 ? null : spelling;
    }

    private static string Qualify(string scope, string name) => scope.Length == 0 ? name : $"{scope}::{name}";

    private static string NameOrLocation(string name, NativeSourceLocation location) =>
        name.Length == 0 ? $"<anonymous@{location.File}:{location.Line}:{location.Column}>" : name;

    private static NativeSourceLocation Normalize(NativeSourceLocation location) =>
        location with { File = location.File?.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar) };

    private static string Spelling(CXCursor cursor)
    {
        using var spelling = cursor.Spelling;
        return spelling.ToString();
    }

    private static string DisplayName(CXCursor cursor)
    {
        using var name = cursor.DisplayName;
        return name.ToString();
    }

    private static NativeSourceLocation Location(CXCursor cursor)
    {
        cursor.Extent.Start.GetFileLocation(out var file, out var line, out var column, out _);
        using var path = file.Name;
        return new NativeSourceLocation(path.ToString(), (int)line, (int)column);
    }

    public static NativeAccess Access(CXCursor cursor) => cursor.CXXAccessSpecifier switch
    {
        CX_CXXPublic => NativeAccess.Public,
        CX_CXXProtected => NativeAccess.Protected,
        CX_CXXPrivate => NativeAccess.Private,
        _ => NativeAccess.Unspecified,
    };

    private static bool HasPublicName(CXCursor cursor)
    {
        while (!cursor.IsNull && cursor.Kind != CXCursor_TranslationUnit)
        {
            if (cursor.IsAnonymous || Access(cursor) is NativeAccess.Private or NativeAccess.Protected)
            {
                return false;
            }

            cursor = cursor.SemanticParent;
        }

        return cursor.Kind == CXCursor_TranslationUnit;
    }

    private static NativeTypeKind RecordKind(CXCursorKind kind) => kind switch
    {
        CXCursor_UnionDecl => NativeTypeKind.Union,
        CXCursor_StructDecl => NativeTypeKind.Struct,
        _ => NativeTypeKind.Class,
    };

    private static int? PositiveSize(long size) => size is > 0 and <= int.MaxValue ? (int)size : null;

    private static string CallingConvention(CXType type) => type.FunctionTypeCallingConv.ToString().Replace("CXCallingConv_", "");
}
