namespace F4Forge.Generator.Parser.Model;

public static class BridgeDataCatalog
{
    public const string StaticAddressRoute = "CommonLib.Data::GetAddress(unsigned long long)";

    public static Projection Build(NativeLibraryModel model, IReadOnlyDictionary<string, NativeType> types)
    {
        var registrations = new List<DataRegistration>();
        var gaps = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var addressKeys = new HashSet<ulong>();

        void Add(NativeVariable variable, string? owner, bool isStatic)
        {
            var reason = Project(variable, owner, isStatic, types, out var registration);
            if (reason is null && registration!.AddressKey is { } key && !addressKeys.Add(key))
            {
                reason = "its address key collides with another declaration";
            }

            if (reason is null)
            {
                registrations.Add(registration!);
            }
            else
            {
                AddGap(gaps, variable.QualifiedName, variable.Location, reason);
            }
        }

        foreach (var group in model.Variables.GroupBy(variable => variable.QualifiedName, StringComparer.Ordinal))
        {
            // An extern declaration and its definition refer to the same storage.
            var variable = group.FirstOrDefault(entry => entry.HasStorageDefinition) ?? group.First();
            if (seen.Add(variable.QualifiedName))
            {
                Add(variable, owner: null, isStatic: true);
            }
        }

        foreach (var type in model.Types)
        {
            foreach (var group in type.Fields.GroupBy(field => field.QualifiedName, StringComparer.Ordinal))
            {
                var field = group.FirstOrDefault(entry => entry.HasStorageDefinition) ?? group.First();
                if (seen.Add(field.QualifiedName))
                {
                    Add(field, type.QualifiedName, field.Storage == "Static");
                }
            }
        }

        var enums = new List<EnumRegistration>();
        foreach (var type in model.Types.Where(type => type.Kind == NativeTypeKind.Enum && type.IsDefinition != false))
        {
            if (BridgeMethodCatalog.IsAccessible(type.QualifiedName, types) && type.UnderlyingType is { } underlying &&
                BridgeValueTypes.ManagedScalar(underlying, types) is { } managed and not ("void" or "bool" or "float" or "double"))
            {
                enums.Add(new EnumRegistration(type, managed));
            }
            else
            {
                AddGap(gaps, type.QualifiedName, type.Location, "the enum or its underlying integer type is inaccessible or unsupported");
            }
        }

        return new Projection(registrations.OrderBy(entry => entry.Variable.QualifiedName, StringComparer.Ordinal).ToArray(),
            enums, gaps.Order(StringComparer.Ordinal).ToArray());
    }

    private static string? Project(
        NativeVariable variable,
        string? owner,
        bool isStatic,
        IReadOnlyDictionary<string, NativeType> types,
        out DataRegistration? registration)
    {
        registration = null;
        if (variable.Access is NativeAccess.Protected or NativeAccess.Private ||
            (owner is not null && !BridgeMethodCatalog.IsAccessible(owner, types)))
        {
            return "the variable or its declaring type is inaccessible or requires a concrete template projection";
        }
        if (variable.Name.Length == 0 || !BridgeMethodCatalog.IsQualifiedIdentifier(variable.QualifiedName))
        {
            return "the declaration cannot be named by a native accessor";
        }
        if (variable.Location.File is not { } header || !Path.IsPathFullyQualified(header) ||
            header.IndexOfAny(['"', '\r', '\n']) >= 0)
        {
            return "the AST does not provide an includable declaration path";
        }
        if (isStatic && !variable.HasStorageDefinition)
        {
            return "no definition was found in the headers or verified against the native archive";
        }

        var type = BridgeValueTypes.Unwrap(variable.Type);
        var scalar = BridgeValueTypes.ManagedScalar(type, types);
        var byAddress = type.Kind is NativeTypeKind.Class or NativeTypeKind.Struct or NativeTypeKind.Union or
            NativeTypeKind.Reference or NativeTypeKind.Array;
        var managed = byAddress || type.Kind == NativeTypeKind.Pointer ? "nint" : scalar;
        if (managed is null or "void")
        {
            return $"type '{variable.Type.Spelling}' has no supported bridge representation";
        }

        var writable = !byAddress && !IsConst(variable.Type) &&
            !(type.Kind == NativeTypeKind.Pointer && type.ElementType?.Kind == NativeTypeKind.Function);
        var route = $"CommonLib.Data::{variable.QualifiedName}";
        var key = isStatic && byAddress && IsConst(variable.Type) ? AddressKey(variable.QualifiedName) : (ulong?)null;
        registration = new DataRegistration(variable, isStatic ? null : owner, header,
            key.HasValue ? StaticAddressRoute : route + ".Get", writable ? route + ".Set" : null, managed, byAddress, key);
        return null;
    }

    private static bool IsConst(NativeTypeReference type)
    {
        for (; type.Kind is NativeTypeKind.Alias or NativeTypeKind.Qualified && type.ElementType is { } element;
            type = element)
        {
            if (type.Qualifier?.Contains("Const", StringComparison.Ordinal) == true)
            {
                return true;
            }
        }
        return false;
    }

    private static ulong AddressKey(string name)
    {
        // A stable key lets the generated native table share one bridge handler across named constants.
        var key = 14695981039346656037UL;
        foreach (var character in name)
        {
            key = unchecked((key ^ character) * 1099511628211UL);
        }
        return key;
    }

    private static void AddGap(List<string> gaps, string name, NativeSourceLocation location, string reason) =>
        gaps.Add($"{name} ({Path.GetFileName(location.File)}:{location.Line}:{location.Column}): {reason}.");

    public sealed record Projection(
        IReadOnlyList<DataRegistration> Data, IReadOnlyList<EnumRegistration> Enums, IReadOnlyList<string> CoverageGaps);

    public sealed record DataRegistration(
        NativeVariable Variable, string? InstanceType, string Header, string GetRoute, string? SetRoute,
        string ManagedType, bool ByAddress, ulong? AddressKey);

    public sealed record EnumRegistration(NativeType Type, string ManagedUnderlyingType);
}
