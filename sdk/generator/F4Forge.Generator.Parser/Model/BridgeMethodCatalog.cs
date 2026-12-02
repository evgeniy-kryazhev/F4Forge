using System.Text.RegularExpressions;

namespace F4Forge.Generator.Parser.Model;

/// <summary>Determines which native declarations can be exposed through the F4Forge bridge.</summary>
public static partial class BridgeMethodCatalog
{
    private static readonly HashSet<string> Scalars = new(StringComparer.Ordinal)
    {
        "bool", "char", "signed char", "unsigned char", "wchar_t", "char8_t", "char16_t", "char32_t",
        "short", "unsigned short", "int", "unsigned int", "long", "unsigned long",
        "long long", "unsigned long long", "float", "double",
    };

    /// <summary>Selects supported routes and reports declarations that could not be projected.</summary>
    /// <param name="model">The declarations and types reported by the native parser.</param>
    /// <returns>The ordered method registrations, type lookup, and coverage gaps.</returns>
    public static Projection Build(NativeLibraryModel model)
    {
        var types = model.Types.GroupBy(type => type.QualifiedName, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        var registrations = new List<MethodRegistration>();
        var gaps = new List<string>();
        foreach (var method in model.Methods)
        {
            if (TryProject(method, types, out var registration) is { } reason)
            {
                AddGap(gaps, method, reason);
            }
            else
            {
                registrations.Add(registration!);
            }
        }

        var unique = new List<MethodRegistration>();
        foreach (var group in registrations.GroupBy(entry => entry.Route, StringComparer.Ordinal).OrderBy(group => group.Key, StringComparer.Ordinal))
        {
            var declarations = group.DistinctBy(entry => entry.Method.Location).ToArray();
            // Header redeclarations may share an exact linker symbol. Collapsed overloads cannot.
            var archiveSymbol = declarations[0].Method.ArchiveSymbol;
            if (declarations.Length == 1 || (archiveSymbol is not null &&
                declarations.All(entry => entry.Method.ArchiveSymbol == archiveSymbol)))
            {
                unique.Add(declarations[0]);
                continue;
            }

            foreach (var declaration in declarations)
            {
                AddGap(gaps, declaration.Method, "the AST cannot distinguish declarations with the same signature");
            }
        }

        return new Projection(unique, types, gaps.Order(StringComparer.Ordinal).ToArray());
    }

    private static string? TryProject(
        NativeMethod method,
        IReadOnlyDictionary<string, NativeType> types,
        out MethodRegistration? registration)
    {
        registration = null;
        if (method.Access is NativeAccess.Private or NativeAccess.Protected)
        {
            return "the declaration is inaccessible";
        }
        if (method.Kind is NativeMethodKind.Constructor or NativeMethodKind.Destructor || method.IsDeleted)
        {
            return "the declaration is deleted or requires an object lifetime adapter";
        }
        if (method.TemplateParameters.Count != 0 || !QualifiedIdentifier().IsMatch(method.QualifiedName) ||
            (method.DeclaringType is { } owner && !IsAccessible(owner, types)))
        {
            return "the declaration is an open template or cannot be named from the bridge";
        }
        if (!(method.IsInline && method.HasBody) && !method.IsVirtual && method.ArchiveSymbol is null)
        {
            return "an out-of-line implementation has not been verified against a native archive";
        }
        if (method.IsVariadic || method.CallingConvention != "C")
        {
            return "the calling convention or variadic signature requires a dedicated adapter";
        }
        if (method.Location.File is not { } header || !Path.IsPathFullyQualified(header) ||
            header.IndexOfAny(['"', '\r', '\n']) >= 0)
        {
            return "the AST does not provide an includable declaration path";
        }

        var archiveTypes = method.ArchiveSymbol is not null;
        var result = FormatType(method.ReturnType, types, allowVoid: true, archiveTypes: archiveTypes,
            allowRecordValue: archiveTypes);
        if (result is null)
        {
            return "the return type has no supported bridge projection";
        }

        var arguments = new List<string>();
        foreach (var parameter in method.Parameters)
        {
            var type = FormatType(RemoveParameterQualification(parameter.Type), types, archiveTypes: archiveTypes);
            if (type is null)
            {
                return "a parameter type has no supported bridge projection";
            }

            arguments.Add(type);
        }

        var parameterList = string.Join(", ", arguments);
        var instanceMethod = method.DeclaringType is not null && !method.IsStatic;
        var qualifier = instanceMethod && method.IsConst ? " const" : "";
        if (instanceMethod)
        {
            arguments.Insert(0, $"::{method.DeclaringType}{qualifier}&");
        }

        var route = $"{method.QualifiedName}({parameterList}){qualifier}";
        registration = new MethodRegistration(method, header, route, result, arguments);
        return null;
    }

    private static NativeTypeReference RemoveParameterQualification(NativeTypeReference type)
    {
        while (type.Kind is NativeTypeKind.Alias or NativeTypeKind.Qualified && type.ElementType is { } element)
        {
            type = element;
        }

        return type;
    }

    private static string? FormatType(
        NativeTypeReference? type,
        IReadOnlyDictionary<string, NativeType> types,
        bool indirect = false,
        bool allowVoid = false,
        bool archiveTypes = false,
        bool allowRecordValue = false)
    {
        if (type is null)
        {
            return null;
        }

        switch (type.Kind)
        {
            case NativeTypeKind.Primitive:
                return Scalars.Contains(type.Spelling) || (allowVoid && type.Spelling == "void") ? type.Spelling : null;
            case NativeTypeKind.Alias:
                return FormatType(type.ElementType, types, indirect, allowVoid, archiveTypes, allowRecordValue);
            case NativeTypeKind.Qualified:
                var qualified = FormatType(type.ElementType, types, indirect, allowVoid, archiveTypes, allowRecordValue);
                return (qualified, type.Qualifier) switch
                {
                    ({ } name, "Const") => name + " const",
                    ({ } name, "Volatile") => name + " volatile",
                    _ => null,
                };
            case NativeTypeKind.Pointer:
                var pointee = FormatType(type.ElementType, types, indirect: true, allowVoid: true, archiveTypes: archiveTypes);
                return pointee is null ? null : pointee + "*";
            case NativeTypeKind.Reference:
                var referent = FormatType(type.ElementType, types, indirect: true, archiveTypes: archiveTypes);
                return referent is null ? null : referent + "&";
            case NativeTypeKind.Class:
            case NativeTypeKind.Struct:
            case NativeTypeKind.Union:
                return indirect || allowRecordValue ? FormatRecord(type, types, archiveTypes) : null;
            case NativeTypeKind.Enum:
                return type.DeclarationName is { } declaration && IsAccessible(declaration, types) ? declaration : null;
            default:
                return null;
        }
    }

    private static string? FormatRecord(NativeTypeReference type, IReadOnlyDictionary<string, NativeType> types, bool archiveTypes)
    {
        if (type.Access is NativeAccess.Private or NativeAccess.Protected || type.DeclarationName is not { } name)
        {
            return null;
        }

        if (IsAccessible(name, types))
        {
            return name;
        }

        // Archive signatures can reference system headers outside the projected declaration catalog.
        if (!archiveTypes || (types.TryGetValue(name, out var declaration) &&
            declaration.Access is NativeAccess.Private or NativeAccess.Protected))
        {
            return null;
        }

        if (type.TemplateName is not { } template)
        {
            return !types.ContainsKey(name) && QualifiedIdentifier().IsMatch(name) ? name : null;
        }
        if (!QualifiedIdentifier().IsMatch(template) || type.TemplateArguments.Count == 0)
        {
            return null;
        }

        var arguments = new List<string>();
        foreach (var argument in type.TemplateArguments)
        {
            var spelling = FormatType(argument.Type, types, indirect: true, allowVoid: true, archiveTypes: true);
            if (spelling is null)
            {
                return null;
            }

            arguments.Add(spelling);
        }

        return $"{template}<{string.Join(", ", arguments)}>";
    }

    private static bool IsAccessible(string name, IReadOnlyDictionary<string, NativeType> types)
    {
        while (types.TryGetValue(name, out var type))
        {
            if (!QualifiedIdentifier().IsMatch(name) || type.IsAnonymous || type.TemplateName is not null ||
                type.Access is NativeAccess.Private or NativeAccess.Protected)
            {
                return false;
            }
            if (type.DeclaringType is not { } owner)
            {
                return true;
            }

            name = owner;
        }

        return false;
    }

    private static void AddGap(List<string> gaps, NativeMethod method, string reason)
    {
        var location = method.Location;
        var file = Path.GetFileName(location.File);
        gaps.Add($"{method.QualifiedName} ({file}:{location.Line}:{location.Column}): {reason}.");
    }

    [GeneratedRegex(@"\A[A-Za-z_][A-Za-z0-9_]*(?:::[A-Za-z_][A-Za-z0-9_]*)*\z", RegexOptions.CultureInvariant)]
    private static partial Regex QualifiedIdentifier();

    /// <summary>The shared projection used by the C++ and C# formatters.</summary>
    public sealed record Projection(
        IReadOnlyList<MethodRegistration> Methods,
        IReadOnlyDictionary<string, NativeType> Types,
        IReadOnlyList<string> CoverageGaps);

    /// <summary>A native method and its canonical registration signature.</summary>
    public sealed record MethodRegistration(
        NativeMethod Method,
        string Header,
        string Route,
        string ResultType,
        IReadOnlyList<string> Arguments)
    {
        /// <summary>Whether the bridge takes a borrowed receiver before the declared parameters.</summary>
        public bool IsInstanceMethod => Method.DeclaringType is not null && !Method.IsStatic;
    }
}
