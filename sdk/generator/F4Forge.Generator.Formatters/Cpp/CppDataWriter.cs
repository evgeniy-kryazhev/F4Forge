using static F4Forge.Generator.Parser.Model.BridgeDataCatalog;

namespace F4Forge.Generator.Formatters.Cpp;

public static class CppDataWriter
{
    public static void WriteAdapters(TextWriter writer, IReadOnlyList<DataRegistration> data)
    {
        var addresses = data.Where(entry => entry.AddressKey.HasValue).OrderBy(entry => entry.AddressKey).ToArray();
        if (addresses.Length != 0)
        {
            writer.WriteLine("namespace {");
            writer.WriteLine("const volatile void* FindCommonLibDataAddress(std::uint64_t key)");
            writer.WriteLine("{");
            writer.WriteLine("    struct Entry { std::uint64_t key; const volatile void* address; };");
            writer.WriteLine("    static const Entry entries[] = {");
            foreach (var address in addresses)
            {
                writer.WriteLine($"        {{ 0x{address.AddressKey:X16}ULL, std::addressof(::{address.Variable.QualifiedName}) }},");
            }
            writer.WriteLine("    };");
            writer.WriteLine("    const auto found = std::lower_bound(std::begin(entries), std::end(entries), key,");
            writer.WriteLine("        [](const Entry& entry, std::uint64_t value) { return entry.key < value; });");
            writer.WriteLine("    return found != std::end(entries) && found->key == key ? found->address : nullptr;");
            writer.WriteLine("}");
            writer.WriteLine("}");
            writer.WriteLine();
        }

        writer.WriteLine("namespace {");
        var batchIndex = 0;
        foreach (var batch in data.Where(entry => entry.AddressKey is null).Chunk(500))
        {
            writer.WriteLine($"void RegisterGeneratedData_{batchIndex++}(MethodRegistry& registry)");
            writer.WriteLine("{");
            foreach (var entry in batch)
            {
                WriteAccessor(writer, entry);
            }
            writer.WriteLine("}");
            writer.WriteLine();
        }
        writer.WriteLine("}");
        writer.WriteLine();
    }

    public static void WriteRegistrations(TextWriter writer, IReadOnlyList<DataRegistration> data)
    {
        if (data.Any(entry => entry.AddressKey.HasValue))
        {
            writer.WriteLine($"    registry.Register(\"{StaticAddressRoute}\", bindings::Call<FindCommonLibDataAddress, std::uint64_t>);");
        }

        var batchCount = (data.Count(entry => entry.AddressKey is null) + 499) / 500;
        for (var index = 0; index < batchCount; index++)
        {
            writer.WriteLine($"    RegisterGeneratedData_{index}(registry);");
        }
    }

    private static void WriteAccessor(TextWriter writer, DataRegistration entry)
    {
        var instance = entry.InstanceType;
        var value = instance is null ? $"::{entry.Variable.QualifiedName}" : $"owner.{entry.Variable.Name}";
        var parameters = instance is null ? "" : $"::{instance}& owner";
        var arguments = instance is null ? "" : $", ::{instance}&";
        var accessor = entry.ByAddress ? $"std::addressof({value})" : value;
        accessor = entry.ManagedType == "nint"
            ? $"reinterpret_cast<const volatile void*>({accessor})"
            : $"static_cast<std::remove_cvref_t<decltype({value})>>({value})";
        writer.WriteLine($"    registry.Register(\"{entry.GetRoute}\", bindings::Call<+[]({parameters}) {{ return {accessor}; }}{arguments}>);");
        if (entry.SetRoute is { } setRoute)
        {
            var target = instance is null ? value : $"std::declval<::{instance}&>().{entry.Variable.Name}";
            var fieldType = $"std::remove_cvref_t<decltype({target})>";
            var input = entry.ManagedType == "nint" ? "void*" : fieldType;
            var assignment = entry.ManagedType == "nint" ? $"reinterpret_cast<{fieldType}>(value)" : "value";
            var separator = instance is null ? "" : ", ";
            writer.WriteLine($"    registry.Register(\"{setRoute}\", bindings::Call<+[]({parameters}{separator}{input} value) {{ {value} = {assignment}; }}{arguments}, {input}>);");
        }
    }
}
