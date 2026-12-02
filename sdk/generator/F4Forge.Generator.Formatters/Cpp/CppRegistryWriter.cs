using System.Text.RegularExpressions;
using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Formatters.Cpp;

public static partial class CppRegistryWriter
{
    private static readonly HashSet<string> Scalars = new(StringComparer.Ordinal)
    {
        "bool", "char", "signed char", "unsigned char", "wchar_t", "char8_t", "char16_t", "char32_t",
        "short", "unsigned short", "int", "unsigned int", "long", "unsigned long",
        "long long", "unsigned long long", "float", "double",
    };

    public static void Write(TextWriter writer, NativeLibraryModel model)
    {
        var types = model.Types.GroupBy(type => type.QualifiedName, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        var registrations = new List<Registration>();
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

        var unique = new List<Registration>();
        foreach (var group in registrations.GroupBy(entry => entry.Route, StringComparer.Ordinal).OrderBy(group => group.Key, StringComparer.Ordinal))
        {
            var declarations = group.DistinctBy(entry => entry.Method.Location).ToArray();
            if (declarations.Length == 1)
            {
                unique.Add(declarations[0]);
                continue;
            }

            foreach (var declaration in declarations)
            {
                AddGap(gaps, declaration.Method, "the AST cannot distinguish declarations with the same signature");
            }
        }

        WriteIncludes(writer, unique);
        writer.WriteLine();
        writer.WriteLine("namespace f4forge {");
        WriteMemberResolvers(writer, unique);
        writer.WriteLine("void RegisterCommonLibMethods([[maybe_unused]] MethodRegistry& registry)");
        writer.WriteLine("{");
        foreach (var registration in unique)
        {
            WriteRegistration(writer, registration);
        }
        writer.WriteLine("}");
        writer.WriteLine("}");

        writer.WriteLine();
        writer.WriteLine("// Coverage gaps");
        foreach (var gap in gaps.Order(StringComparer.Ordinal))
        {
            writer.WriteLine(gap);
        }
        foreach (var nativeEvent in model.Events)
        {
            writer.WriteLine($"// Event {nativeEvent.Payload.Spelling}: event channel adapter is not emitted by this formatter.");
        }
        writer.WriteLine("// Native data routes require a separate field or variable adapter.");
    }

    private static string? TryProject(
        NativeMethod method,
        IReadOnlyDictionary<string, NativeType> types,
        out Registration? registration)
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
        if (!(method.IsInline && method.HasBody) && !method.IsVirtual)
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

        var result = FormatType(method.ReturnType, types, allowVoid: true);
        if (result is null)
        {
            return "the return type has no supported bridge projection";
        }

        var arguments = new List<string>();
        foreach (var parameter in method.Parameters)
        {
            var type = FormatType(RemoveParameterQualification(parameter.Type), types);
            if (type is null)
            {
                return "a parameter type has no supported bridge projection";
            }

            arguments.Add(type);
        }

        var parameterList = string.Join(", ", arguments);
        var instanceMethod = method.DeclaringType is not null && !method.IsStatic;
        var qualifier = instanceMethod && method.IsConst ? " const" : "";
        var pointer = instanceMethod ? $"::{method.DeclaringType}::*" : "*";
        if (instanceMethod)
        {
            arguments.Insert(0, $"::{method.DeclaringType}{qualifier}&");
        }

        var pointerType = $"std::type_identity_t<{result}> ({pointer})({parameterList}){qualifier}";
        var route = $"{method.QualifiedName}({parameterList}){qualifier}";
        registration = new Registration(method, header, route, pointerType, arguments);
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
        bool allowVoid = false)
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
                return FormatType(type.ElementType, types, indirect, allowVoid);
            case NativeTypeKind.Qualified:
                var qualified = FormatType(type.ElementType, types, indirect, allowVoid);
                return (qualified, type.Qualifier) switch
                {
                    ({ } name, "Const") => name + " const",
                    ({ } name, "Volatile") => name + " volatile",
                    _ => null,
                };
            case NativeTypeKind.Pointer:
                var pointee = FormatType(type.ElementType, types, indirect: true, allowVoid: true);
                return pointee is null ? null : pointee + "*";
            case NativeTypeKind.Reference:
                var referent = FormatType(type.ElementType, types, indirect: true);
                return referent is null ? null : referent + "&";
            case NativeTypeKind.Class:
            case NativeTypeKind.Struct:
            case NativeTypeKind.Union:
            case NativeTypeKind.Enum:
                if ((indirect || type.Kind == NativeTypeKind.Enum) && type.DeclarationName is { } declaration &&
                    IsAccessible(declaration, types))
                {
                    return declaration;
                }

                return null;
            default:
                return null;
        }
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

    private static void WriteIncludes(TextWriter writer, IReadOnlyList<Registration> registrations)
    {
        writer.WriteLine("// <auto-generated/>");
        writer.WriteLine("#ifdef _MSC_VER");
        writer.WriteLine("#pragma warning(disable: 4996)");
        writer.WriteLine("#endif");
        writer.WriteLine("#include \"generated_method.h\"");
        writer.WriteLine();
        writer.WriteLine("// CommonLibF4's public headers establish the order required by its implementation headers.");
        writer.WriteLine("#if __has_include(<RE/Fallout.h>) && __has_include(<F4SE/F4SE.h>) && __has_include(<Scaleform/Scaleform.h>)");
        writer.WriteLine("#include <RE/Fallout.h>");
        writer.WriteLine("#include <F4SE/F4SE.h>");
        writer.WriteLine("#include <Scaleform/Scaleform.h>");
        writer.WriteLine("#endif");
        foreach (var header in registrations.Select(entry => entry.Header.Replace('\\', '/')).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            writer.WriteLine($"#include \"{header}\"");
        }
    }

    private static void WriteMemberResolvers(TextWriter writer, IReadOnlyList<Registration> registrations)
    {
        var names = registrations.Where(entry => entry.Method.DeclaringType is not null)
            .Select(entry => entry.Method.Name).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);
        writer.WriteLine("namespace {");
        writer.WriteLine("// The compiler verifies member qualifiers that CppAst does not expose.");
        foreach (var name in names)
        {
            writer.WriteLine("template <class Owner, class Signature, class... Arguments>");
            writer.WriteLine($"void Register_{name}(MethodRegistry& registry, const char* route)");
            writer.WriteLine("{");
            writer.WriteLine($"    if constexpr (requires {{ static_cast<Signature>(&Owner::{name}); }}) {{");
            writer.WriteLine($"        constexpr auto method = static_cast<Signature>(&Owner::{name});");
            writer.WriteLine("        registry.Register(route, bindings::Call<method, Arguments...>);");
            writer.WriteLine("    }");
            writer.WriteLine("}");
            writer.WriteLine();
        }
        writer.WriteLine("}");
        writer.WriteLine();
    }

    private static void WriteRegistration(TextWriter writer, Registration entry)
    {
        var arguments = entry.Arguments.Count == 0 ? "" : ", " + string.Join(", ", entry.Arguments);
        if (entry.Method.DeclaringType is { } owner)
        {
            writer.WriteLine($"    Register_{entry.Method.Name}<::{owner}, {entry.PointerType}{arguments}>(registry, \"{entry.Route}\");");
            return;
        }

        var address = $"static_cast<{entry.PointerType}>(&::{entry.Method.QualifiedName})";
        writer.WriteLine($"    registry.Register(\"{entry.Route}\", bindings::Call<{address}{arguments}>);");
    }

    private static void AddGap(List<string> gaps, NativeMethod method, string reason)
    {
        var location = method.Location;
        var file = Path.GetFileName(location.File);
        gaps.Add($"// {method.QualifiedName} ({file}:{location.Line}:{location.Column}): {reason}.");
    }

    [GeneratedRegex(@"\A[A-Za-z_][A-Za-z0-9_]*(?:::[A-Za-z_][A-Za-z0-9_]*)*\z", RegexOptions.CultureInvariant)]
    private static partial Regex QualifiedIdentifier();

    private sealed record Registration(
        NativeMethod Method,
        string Header,
        string Route,
        string PointerType,
        IReadOnlyList<string> Arguments);
}
