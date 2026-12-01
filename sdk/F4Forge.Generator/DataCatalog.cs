using System.Text;
using CppSharp.Parser.AST;
using static F4Forge.Generator.CppSharpDeclarations;

namespace F4Forge.Generator;

internal sealed class DataCatalog
{
    private readonly SortedDictionary<string, Class> records = new(StringComparer.Ordinal);
    private readonly SortedDictionary<string, Enumeration> enums = new(StringComparer.Ordinal);
    private readonly SortedSet<string> vtables = new(StringComparer.Ordinal);

    private readonly Dictionary<string, SortedSet<string>> staticMembers = new(StringComparer.Ordinal);

    public bool ReadVariable(Variable variable, HashSet<string> symbols)
    {
        if (variable.Namespace.Kind == DeclarationKind.Class && BridgeType.IsNameable(variable) &&
            variable.QualifiedType.Qualifiers.IsConst && BridgeType.Desugar(variable.QualifiedType.Type) is TagType &&
            (variable.IsConstExpr || variable.Initializer is not null || symbols.Contains(variable.Mangled)))
        {
            var owner = variable.Namespace.QualifiedName();
            if (!staticMembers.TryGetValue(owner, out var members))
            {
                members = new SortedSet<string>(StringComparer.Ordinal);
                staticMembers.Add(owner, members);
            }
            members.Add(variable.Name);
            return true;
        }
        if (variable.Namespace.QualifiedName() != "RE::VTABLE" || !BridgeType.IsIdentifier(variable.Name))
        {
            return false;
        }
        if (BridgeType.Desugar(variable.QualifiedType.Type) is not TemplateSpecializationType array ||
            array.Template?.QualifiedName() != "std::array" || array.ArgumentsCount != 2 ||
            BridgeType.Desugar(array.GetArguments(0).Type.Type) is not TagType element ||
            element.Declaration.QualifiedName() != "REL::ID")
        {
            return false;
        }
        vtables.Add(variable.Name);
        return true;
    }

    public void WriteVTables(BridgeCSharpSources managed, StringBuilder registrations, StringBuilder catalog)
    {
        if (vtables.Count == 0)
        {
            return;
        }
        registrations.AppendLine("""
                registry.Register("NativeVTables.GetAddress", bindings::Call<+[](const wchar_t* name, int index) -> const void* {
                    struct Entry { std::wstring_view name; std::span<const REL::ID> ids; };
                    static constexpr Entry entries[] = {
            """);
        foreach (var name in vtables)
        {
            registrations.AppendLine($"            {{L\"{name}\", RE::VTABLE::{name}}},");
        }
        registrations.AppendLine("""
                    };
                    if (!name || index < 0) { return nullptr; }
                    const std::wstring_view key{name};
                    const auto found = std::ranges::lower_bound(entries, key, {}, &Entry::name);
                    if (found == std::end(entries) || found->name != key || static_cast<std::size_t>(index) >= found->ids.size()) {
                        return nullptr;
                    }
                    return reinterpret_cast<const void*>(found->ids[index].address());
                }, const wchar_t*, int>);
            """);
        managed.WriteLine("""

            public static class NativeVTables
            {
                public static unsafe nint GetAddress(string name, int tableIndex)
                {
                    System.ArgumentException.ThrowIfNullOrEmpty(name);
                    System.ArgumentOutOfRangeException.ThrowIfNegative(tableIndex);
                    fixed (char* key = name)
                    {
                        var address = Bridge.Invoke<nint>("NativeVTables.GetAddress", (nint)key, tableIndex);
                        if (address == 0)
                        {
                            throw new System.ArgumentException("Unknown virtual table or index.", nameof(name));
                        }
                        return address;
                    }
                }
            }
            """);
        catalog.AppendLine($"- `NativeVTables.GetAddress` resolves {vtables.Count} named virtual tables.");
    }

    public void Add(Class record)
    {
        records.TryAdd(record.QualifiedName(), record);
    }

    public void Add(Enumeration enumeration)
    {
        enums.TryAdd(enumeration.QualifiedName(), enumeration);
    }

    internal static string ScopeName(string native)
    {
        var name = new StringBuilder();
        for (var index = 0; index < native.Length; index++)
        {
            var letter = native[index];
            if (letter == ':' && index + 1 < native.Length && native[index + 1] == ':')
            {
                name.Append("__");
                index++;
            }
            else if (char.IsAsciiLetterOrDigit(letter))
            {
                name.Append(letter);
            }
            else
            {
                name.Append('_').Append(((int)letter).ToString("X2"));
            }
        }
        return name.ToString();
    }

    public void Write(BridgeCSharpSources managed, Func<StringBuilder> nextBlock, StringBuilder staticRegistrations, StringBuilder catalog, Action<Declaration, string> gap)
    {
        managed.WriteLine("\npublic static partial class NativeEnums\n{");
        foreach (var (name, enumeration) in enums)
        {
            var underlying = BridgeType.Scalar(enumeration.BuiltinType.Type);
            if (underlying is null)
            {
                gap(enumeration, "enum underlying type has no C# representation");
                continue;
            }
            var items = Elements(enumeration.ItemsCount, enumeration.GetItems)
                .Select(item => ("@" + item.Name, item.Value));
            managed.EmitEnum("@" + ScopeName(name), underlying.Managed, items);
            catalog.AppendLine($"- `{name}` → `NativeEnums.{ScopeName(name)}`");
        }
        managed.WriteLine("}");

        managed.WriteLine("\npublic static class NativeLayouts\n{");
        foreach (var (name, record) in records)
        {
            if (record.Layout is { Size: > 0, Alignment: > 0 } layout)
            {
                managed.WriteLine($"    public static (int Size, int Alignment) @{ScopeName(name)} => ({layout.Size}, {layout.Alignment});");
            }
        }
        managed.WriteLine("}");

        managed.WriteLine("\npublic static class NativeData\n{");
        foreach (var (owner, record) in records)
        {
            var native = nextBlock();
            managed.WriteLine($"    public static class @{ScopeName(owner)}\n    {{");
            if (staticMembers.TryGetValue(owner, out var members))
            {
                foreach (var name in members)
                {
                    var route = $"{owner}::{name}.address";
                    staticRegistrations.AppendLine($"    registry.Register(\"{route}\", bindings::Call<+[]() {{ return std::addressof(::{owner}::{name}); }}>);");
                    managed.EmitInvoke("Address_" + name, "nint", [], route);
                    catalog.AppendLine($"- `{route}` → `NativeData.{ScopeName(owner)}.Address_{name}`");
                }
            }
            foreach (var field in Elements(record.FieldsCount, record.GetFields).Where(field => !field.IsImplicit).DistinctBy(field => field.Name))
            {
                var mapped = BridgeType.From(field.QualifiedType);
                if (!BridgeType.IsNameable(field))
                {
                    gap(field, $"inaccessible or unnamed field ({field.Access})");
                    continue;
                }
                var name = field.Name;
                var route = field.QualifiedName();
                var valueType = BridgeType.Desugar(field.QualifiedType.Type);
                if (valueType is PointerType callback && BridgeType.Desugar(callback.QualifiedPointee.Type) is FunctionType)
                {
                    gap(field, "function pointers require a native function-table or callback adapter");
                    continue;
                }
                if (!field.IsBitField)
                {
                    native.AppendLine($"    registry.Register(\"{route}.address\", bindings::Call<+[]({owner}& self) -> const volatile void* {{ return std::addressof(self.{name}); }}, {owner}&>);");
                    managed.EmitInvoke("Address_" + name, "nint", [("nint", "self")], route + ".address");
                    catalog.AppendLine($"- `{route}.address` → `NativeData.{ScopeName(owner)}.Address_{name}`");
                }
                if (mapped is null || (mapped.Managed == "nint" && valueType is not PointerType { Modifier: PointerType.TypeModifier.Pointer }))
                {
                    gap(field, "value access requires a type-specific projection");
                    continue;
                }
                native.AppendLine($"    registry.Register(\"{route}.get\", bindings::Call<+[]({owner}& self) {{ return self.{name}; }}, {owner}&>);");
                managed.EmitInvoke("Read_" + name, mapped.Managed, [("nint", "self")], route + ".get");
                if (!field.QualifiedType.Qualifiers.IsConst && !mapped.Native.StartsWith("const ", StringComparison.Ordinal) &&
                    record is not ClassTemplateSpecialization)
                {
                    native.AppendLine($"    registry.Register(\"{route}.set\", bindings::Call<+[]({owner}& self, {mapped.Native} value) {{ self.{name} = value; }}, {owner}&, {mapped.Native}>);");
                    managed.EmitInvoke("Write_" + name, "void", [("nint", "self"), (mapped.Managed, "value")], route + ".set");
                }
                catalog.AppendLine($"- `{route}` → `NativeData.{ScopeName(owner)}.Read_{name}`");
            }
            managed.WriteLine("    }");
        }
        managed.WriteLine("}");
    }
}
