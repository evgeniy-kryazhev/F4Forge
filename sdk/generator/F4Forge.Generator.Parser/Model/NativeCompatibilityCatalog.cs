namespace F4Forge.Generator.Parser.Model;

public static class NativeCompatibilityCatalog
{
    public static void AddMethods(NativeLibraryModel model, List<BridgeMethodCatalog.MethodRegistration> methods)
    {
        if (model.CompatibilityAbi is not { } abi)
        {
            return;
        }

        var aliases = abi.Aliases.ToDictionary(alias => $"{alias.Namespace}::{alias.Name}",
            alias => $"{alias.Namespace}::{alias.Type}", StringComparer.Ordinal);
        var declarations = model.Methods.Where(method => Includable(method.Location))
            .ToLookup(method => DeclarationFamily(method.QualifiedName, aliases), StringComparer.Ordinal);
        var records = model.Types.Where(type => Includable(type.Location))
            .ToLookup(type => DeclarationFamily(type.QualifiedName, aliases), StringComparer.Ordinal);
        var registered = methods.Select(method => method.Route).ToHashSet(StringComparer.Ordinal);
        foreach (var binding in abi.Methods)
        {
            if (!registered.Add(binding.Route))
            {
                continue;
            }

            var constructor = binding.Kind == NativeCompatibilityMethodKind.Constructor;
            var family = DeclarationFamily(constructor ? binding.Result : binding.Target, aliases);
            var location = constructor
                ? records[family].OrderByDescending(type => type.IsDefinition == true).FirstOrDefault()?.Location
                : declarations[family].OrderByDescending(method => method.Parameters.Count == binding.Arguments.Count)
                    .FirstOrDefault()?.Location;
            if (location?.File is not { } header)
            {
                throw new InvalidDataException($"CppAst did not find the declaration for compatibility route '{binding.Route}'.");
            }

            // The AST supplies the declaration and header. The native compiler selects the
            // exact overload from the frozen ABI types, including template defaults and aliases.
            var instance = binding.Owner is not null && !constructor;
            var kind = constructor ? NativeMethodKind.Constructor :
                instance ? NativeMethodKind.MemberFunction : NativeMethodKind.FreeFunction;
            var method = new NativeMethod(binding.ManagedName, binding.Target, binding.Owner, kind,
                NativeAccess.Public, location, null, [], "C", "")
            {
                IsStatic = !instance,
            };
            IReadOnlyList<string> wire = binding.Arguments;
            if (instance)
            {
                var cv = binding.Qualifiers.Contains("const", StringComparison.Ordinal) ? " const" : "";
                var reference = binding.Qualifiers.EndsWith("&&", StringComparison.Ordinal) ? "&&" : "&";
                wire = [$"::{binding.Owner}{cv}{reference}", .. wire];
            }

            methods.Add(new BridgeMethodCatalog.MethodRegistration(method, header, binding.Route, binding.Result, wire)
            {
                ManagedName = binding.ManagedName,
                NativeName = binding.Kind == NativeCompatibilityMethodKind.AdlOperator ? "operator==" : binding.ManagedName,
                NativeQualifiedName = binding.Target,
                NativeOwner = binding.Owner,
                Qualifiers = binding.Qualifiers.Length == 0 ? "" : $" {binding.Qualifiers}",
                Callbacks = binding.Callbacks.ToDictionary(callback => callback.Index, callback =>
                    new BridgeMethodCatalog.CallbackRegistration(binding.Arguments[callback.Index],
                        callback.Result, callback.Arguments)),
                CompatibilityMethod = binding,
            });
        }
    }

    private static bool Includable(NativeSourceLocation location) =>
        location.File is { } path && Path.IsPathFullyQualified(path) && path.IndexOfAny(['"', '\r', '\n']) < 0;

    /// <summary>Returns the declaration family behind a published C++ name.</summary>
    public static string DeclarationFamily(string qualifiedName, IReadOnlyDictionary<string, string> aliases)
    {
        foreach (var (alias, type) in aliases)
        {
            qualifiedName = qualifiedName.Replace(alias, type, StringComparison.Ordinal);
        }

        var operatorIndex = qualifiedName.IndexOf("::operator", StringComparison.Ordinal);
        var scope = operatorIndex < 0 ? qualifiedName : qualifiedName[..operatorIndex];
        var suffix = operatorIndex < 0 ? "" : qualifiedName[operatorIndex..];
        if (suffix.StartsWith("::operator ", StringComparison.Ordinal) &&
            !suffix.StartsWith("::operator new", StringComparison.Ordinal) &&
            !suffix.StartsWith("::operator delete", StringComparison.Ordinal))
        {
            suffix = "::operator conversion";
        }

        var family = new System.Text.StringBuilder(scope.Length);
        var depth = 0;
        foreach (var character in scope)
        {
            if (character == '<')
            {
                depth++;
            }
            else if (character == '>')
            {
                depth--;
            }
            else if (depth == 0)
            {
                family.Append(character);
            }
        }
        return family.Append(suffix).ToString();
    }
}
