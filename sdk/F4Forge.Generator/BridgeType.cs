using CppSharp.Parser.AST;

namespace F4Forge.Generator;

internal sealed record BridgeType(string Native, string Managed)
{
    internal static readonly ParserTypeVisitor TypedView = new();
    private static readonly Dictionary<nint, HashSet<string>> classTemplates = [];
    private static readonly Dictionary<nint, string> concreteTypes = [];

    internal static BridgeType? ParameterType(QualifiedType parameter)
    {
        if (Desugar(parameter.Type) is ArrayType && ArrayName(parameter) is { } array)
        {
            return new BridgeType($"std::decay_t<{array}>", "nint");
        }
        return From(parameter);
    }

    private static string? ArrayName(QualifiedType qualified)
    {
        if (Desugar(qualified.Type) is not ArrayType { SizeType: ArrayType.ArraySize.Constant, Size: > 0 } array)
        {
            return null;
        }
        var element = ArrayName(array.QualifiedType) ?? From(array.QualifiedType)?.Native;
        if (element is null)
        {
            return null;
        }
        // CppSharp reports the total number of scalar elements across all dimensions.
        var inner = Desugar(array.QualifiedType.Type) as ArrayType;
        var extent = inner is { Size: > 0 } ? array.Size / inner.Size : array.Size;
        var qualifier = qualified.Qualifiers.IsConst && !element.StartsWith("const ", StringComparison.Ordinal) ? "const " : "";
        return $"std::type_identity_t<{qualifier}{element}[{extent}]>";
    }

    private static bool RequiresTemplateArguments(Declaration declaration)
    {
        if (declaration.Kind != DeclarationKind.Class || declaration.Namespace is not { } owner)
        {
            return false;
        }
        if (!classTemplates.TryGetValue(owner.__Instance, out var names))
        {
            names = CppSharpDeclarations.Elements(owner.TemplatesCount, owner.GetTemplates)
                .Where(template => template.Kind == DeclarationKind.ClassTemplate)
                .Select(template => template.Name)
                .ToHashSet(StringComparer.Ordinal);
            classTemplates.Add(owner.__Instance, names);
        }
        return names.Contains(declaration.Name);
    }
    internal static CppSharp.Parser.AST.Type? Desugar(CppSharp.Parser.AST.Type? type)
    {
        var view = TypedView.Visit(type);
        while (view is TypedefType alias)
        {
            view = TypedView.Visit(alias.Declaration.QualifiedType.Type);
        }
        return view;
    }

    public static BridgeType? From(QualifiedType qualified, bool result = false)
    {
        var mapped = Map(qualified.Type, result);
        if (mapped is null)
        {
            return null;
        }

        var qualifiers = "";
        if (qualified.Qualifiers.IsConst)
        {
            qualifiers += "const ";
        }
        if (qualified.Qualifiers.IsVolatile)
        {
            qualifiers += "volatile ";
        }
        var native = mapped.Native;
        if (qualifiers.Length != 0)
        {
            native = native.EndsWith('*') ? native + " " + qualifiers.TrimEnd() : qualifiers + native;
        }
        return mapped with { Native = native };
    }

    private static BridgeType? Map(CppSharp.Parser.AST.Type? type, bool result)
    {
        switch (TypedView.Visit(type))
        {
            case TypedefType alias:
                var underlyingType = From(alias.Declaration.QualifiedType, result);
                if (underlyingType is null && IsNameable(alias.Declaration) &&
                    Desugar(alias.Declaration.QualifiedType.Type) is TemplateSpecializationType specializationAlias &&
                    specializationAlias.Template?.Kind == DeclarationKind.ClassTemplate)
                {
                    // A public C++ alias names the exact specialization, including default
                    // arguments and expressions that CppSharp does not serialize.
                    return new BridgeType(alias.Declaration.QualifiedName(), result ? "NativeValue" : "nint");
                }
                return underlyingType;
            case BuiltinType builtin:
                return Scalar(builtin.Type);
            case PointerType pointer:
                var target = From(pointer.QualifiedPointee);
                if (target is null && ArrayName(pointer.QualifiedPointee) is { } arrayName)
                {
                    target = new BridgeType(arrayName, "nint");
                }
                if (target is null)
                {
                    return null;
                }
                var suffix = pointer.Modifier switch
                {
                    PointerType.TypeModifier.Pointer => "*",
                    PointerType.TypeModifier.LVReference => "&",
                    PointerType.TypeModifier.RVReference => "&&",
                    _ => null
                };
                return suffix is null ? null : new BridgeType(target.Native + suffix, "nint");
            case TemplateSpecializationType specialization when specialization.Template is { } template:
                var arguments = FormatArguments(CppSharpDeclarations.Elements(specialization.ArgumentsCount, specialization.GetArguments));
                var concrete = Desugar(specialization.Desugared.Type) as TagType;
                if (arguments is null && concrete?.Declaration is { } definition &&
                    concreteTypes.TryGetValue(definition.OriginalPtr, out var knownType))
                {
                    return new BridgeType(knownType, result ? "NativeValue" : "nint");
                }
                if (arguments is null || template.Access != AccessSpecifier.Public || !IsIdentifier(template.Name) ||
                    template.Namespace is null || !IsNameable(template.Namespace))
                {
                    return null;
                }
                var name = $"{template.QualifiedName()}<{arguments}>";
                if (concrete?.Declaration is { OriginalPtr: not 0 } resolved)
                {
                    concreteTypes.TryAdd(resolved.OriginalPtr, name);
                }
                return new BridgeType(name, result ? "NativeValue" : "nint");
            case TagType tag:
                var declaration = tag.Declaration;
                if (declaration is null || !IsNameable(declaration))
                {
                    return null;
                }
                if (declaration.Kind == DeclarationKind.Enumeration)
                {
                    var owner = declaration.Namespace;
                    var enumeration = CppSharpDeclarations.Elements(owner.EnumsCount, owner.GetEnums)
                        .FirstOrDefault(candidate => candidate.__Instance == declaration.__Instance);
                    if (enumeration?.BuiltinType is null)
                    {
                        return null;
                    }
                    var underlying = Scalar(enumeration.BuiltinType.Type);
                    return underlying is null ? null : new BridgeType(enumeration.QualifiedName(), underlying.Managed);
                }
                if (declaration.Kind == DeclarationKind.Class || CppSharpDeclarations.Specializations.ContainsKey(declaration.__Instance))
                {
                    return new BridgeType(declaration.QualifiedName(), result ? "NativeValue" : "nint");
                }
                return null;
            default:
                // Function pointers require native callback adapters. Never expose them as nint.
                return null;
        }
    }

    internal static string? FormatArguments(IEnumerable<TemplateArgument> items)
    {
        var arguments = new List<string>();
        foreach (var argument in items)
        {
            if (argument.Kind == TemplateArgument.ArgumentKind.Integral && From(argument.Type) is { } integral)
            {
                // CppSharp exposes only the low 32 bits. Larger native arguments cannot
                // be named reliably unless a public typedef supplies the full spelling.
                var literal = integral.Managed switch
                {
                    "bool" => argument.Integral == 0 ? "false" : "true",
                    "uint" => unchecked((uint)argument.Integral).ToString(System.Globalization.CultureInfo.InvariantCulture) + "U",
                    "byte" or "sbyte" or "ushort" or "short" or "int" => argument.Integral.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    _ => null,
                };
                if (literal is null)
                {
                    return null;
                }
                if (Desugar(argument.Type.Type) is TagType { Declaration.Kind: DeclarationKind.Enumeration })
                {
                    literal = $"static_cast<{integral.Native}>({literal})";
                }
                arguments.Add(literal);
                continue;
            }
            if (argument.Kind != TemplateArgument.ArgumentKind.Type)
            {
                return null;
            }
            if (Desugar(argument.Type.Type) is FunctionType signature)
            {
                var result = From(signature.ReturnType);
                var parameters = CppSharpDeclarations.Elements(signature.ParametersCount, signature.GetParameters)
                    .Select(parameter => From(parameter.QualifiedType)).ToArray();
                if (result is null || parameters.Any(parameter => parameter is null))
                {
                    return null;
                }
                // This is the type argument of a native callable object. Only the
                // object itself crosses the bridge, as an existing borrowed handle.
                arguments.Add($"{result.Native}({string.Join(", ", parameters.Select(parameter => parameter!.Native))})");
            }
            else if (From(argument.Type) is { } typeArgument)
            {
                arguments.Add(typeArgument.Native);
            }
            else
            {
                return null;
            }
        }
        return string.Join(", ", arguments);
    }

    internal static bool IsNameable(Declaration declaration)
    {
        for (Declaration? scope = declaration; scope is not null && scope.Kind != DeclarationKind.TranslationUnit; scope = scope.Namespace)
        {
            if (CppSharpDeclarations.CanNameSpecialization(scope))
            {
                continue;
            }
            if (scope.IsDependent || RequiresTemplateArguments(scope) || scope.Kind is DeclarationKind.ClassTemplateSpecialization or DeclarationKind.ClassTemplatePartialSpecialization ||
                scope.Access is AccessSpecifier.Private or AccessSpecifier.Protected || !IsIdentifier(scope.Name))
            {
                return false;
            }
        }
        return true;
    }

    internal static bool IsIdentifier(string? name)
    {
        return !string.IsNullOrEmpty(name) && (char.IsAsciiLetter(name[0]) || name[0] == '_') &&
            name.All(letter => char.IsAsciiLetterOrDigit(letter) || letter == '_');
    }

    internal static BridgeType? Scalar(PrimitiveType type) => type switch
    {
        PrimitiveType.Null => new("std::nullptr_t", "nint"),
        PrimitiveType.Void => new("void", "void"),
        PrimitiveType.Bool => new("bool", "bool"),
        PrimitiveType.Char => new("char", "sbyte"),
        PrimitiveType.SChar => new("signed char", "sbyte"),
        PrimitiveType.UChar => new("unsigned char", "byte"),
        PrimitiveType.Short => new("short", "short"),
        PrimitiveType.UShort => new("unsigned short", "ushort"),
        PrimitiveType.WideChar => new("wchar_t", "ushort"),
        PrimitiveType.Char16 => new("char16_t", "ushort"),
        PrimitiveType.Char32 => new("char32_t", "uint"),
        PrimitiveType.Int => new("int", "int"),
        PrimitiveType.UInt => new("unsigned int", "uint"),
        PrimitiveType.Long => new("long", "int"),
        PrimitiveType.ULong => new("unsigned long", "uint"),
        PrimitiveType.LongLong => new("long long", "long"),
        PrimitiveType.ULongLong => new("unsigned long long", "ulong"),
        PrimitiveType.Float => new("float", "float"),
        PrimitiveType.Double => new("double", "double"),
        PrimitiveType.LongDouble => new("long double", "double"),
        _ => null
    };
}
