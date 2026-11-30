using CppSharp.Parser.AST;
using System.Runtime.CompilerServices;
using System.Text;

namespace F4Forge.Generator;

internal static class CppSharpDeclarations
{
    internal static readonly Dictionary<nint, string> Specializations = [];
    internal static readonly SortedSet<string> NativeAliases = new(StringComparer.Ordinal);
    private static readonly HashSet<nint> resolving = [];

    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "__CreateInstance")]
    private static extern ClassTemplate TemplateView(ClassTemplate? type, nint instance, bool skipVTables);

    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "__CreateInstance")]
    private static extern ClassTemplateSpecialization SpecializationView(ClassTemplateSpecialization? type, nint instance, bool skipVTables);

    internal static bool CanNameSpecialization(Declaration declaration)
    {
        if (Specializations.ContainsKey(declaration.__Instance))
        {
            return true;
        }
        if (declaration.Kind != DeclarationKind.ClassTemplateSpecialization || declaration.Access != AccessSpecifier.Public ||
            declaration.IsDependent || !resolving.Add(declaration.__Instance))
        {
            return false;
        }
        try
        {
            var specialization = SpecializationView(null, declaration.__Instance, false);
            if (specialization.TemplatedDecl?.Access != AccessSpecifier.Public || !BridgeType.IsNameable(declaration.Namespace))
            {
                return false;
            }
            var arguments = BridgeType.FormatArguments(Elements(specialization.ArgumentsCount, specialization.GetArguments));
            if (arguments is null)
            {
                return NameExplicitInstantiation(specialization);
            }
            Specializations[declaration.__Instance] = $"{declaration.Name}<{arguments}>";
            return true;
        }
        finally
        {
            resolving.Remove(declaration.__Instance);
        }
    }

    private static bool NameExplicitInstantiation(ClassTemplateSpecialization specialization)
    {
        if (specialization.SpecializationKind != TemplateSpecializationKind.ExplicitInstantiationDeclaration ||
            specialization.Namespace.Kind != DeclarationKind.Namespace)
        {
            return false;
        }
        // CppSharp omits template-template argument names. For an explicit instantiation
        // its source range still contains the complete type in the declaring namespace.
        var spelling = specialization.DebugText?.Trim().TrimEnd(';');
        const string prefix = "extern template class ";
        if (spelling is null || !spelling.StartsWith(prefix + specialization.Name + "<", StringComparison.Ordinal) || !spelling.EndsWith('>'))
        {
            return false;
        }
        var type = spelling[prefix.Length..];
        var alias = $"F4Forge_{ManagedIdentifier(type)}_{specialization.LineNumberStart}";
        Specializations[specialization.__Instance] = alias;
        NativeAliases.Add($"namespace {specialization.Namespace.QualifiedName()} {{ using {alias} = {type}; }}");
        return true;
    }

    internal static IEnumerable<Class> ConcreteClasses(DeclarationContext scope)
    {
        foreach (var template in Elements(scope.TemplatesCount, scope.GetTemplates))
        {
            if (template.Kind != DeclarationKind.ClassTemplate || template.Access != AccessSpecifier.Public ||
                !BridgeType.IsNameable(scope) || !BridgeType.IsIdentifier(template.Name))
            {
                continue;
            }
            var definition = TemplateView(null, template.__Instance, false);
            foreach (var specialization in Elements(definition.SpecializationsCount, definition.GetSpecializations))
            {
                if (specialization.IsDependent || specialization.IsIncomplete || specialization.Access != AccessSpecifier.Public ||
                    specialization.Kind == DeclarationKind.ClassTemplatePartialSpecialization)
                {
                    continue;
                }
                if (CanNameSpecialization(specialization))
                {
                    yield return specialization;
                }
            }
        }
    }
    public static IEnumerable<T> Elements<T>(uint count, Func<uint, T> getElement)
    {
        for (uint index = 0; index < count; index++)
        {
            yield return getElement(index);
        }
    }

    public static string QualifiedName(this Declaration declaration)
    {
        var names = new Stack<string>();
        for (var scope = declaration; scope is not null && scope.Kind != DeclarationKind.TranslationUnit; scope = scope.Namespace)
        {
            names.Push(Specializations.GetValueOrDefault(scope.__Instance, scope.Name));
        }
        return string.Join("::", names);
    }

    public static string ManagedIdentifier(string name)
    {
        var result = new StringBuilder();
        var capitalize = true;
        foreach (var letter in name)
        {
            if (char.IsAsciiLetterOrDigit(letter))
            {
                result.Append(capitalize ? char.ToUpperInvariant(letter) : letter);
                capitalize = false;
                continue;
            }
            if (letter == '<')
            {
                result.Append("Of");
            }
            else if (letter == ',')
            {
                result.Append("And");
            }
            capitalize = true;
        }
        return result.ToString();
    }
}
