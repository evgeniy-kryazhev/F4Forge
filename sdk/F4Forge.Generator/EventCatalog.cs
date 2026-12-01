using System.Text;
using CppSharp.Parser.AST;
using static F4Forge.Generator.CppSharpDeclarations;

namespace F4Forge.Generator;

internal sealed class EventCatalog
{
    private readonly SortedDictionary<string, Class> records = new(StringComparer.Ordinal);
    private readonly SortedDictionary<string, EventSources> sources = new(StringComparer.Ordinal);

    private sealed class EventSources
    {
        public SortedSet<string> StaticGetters { get; } = new(StringComparer.Ordinal);
        public SortedDictionary<string, (string Owner, string? Field)> Owners { get; } = new(StringComparer.Ordinal);
        public string? InputHandler { get; set; }
    }

    private sealed record Slot(string Name, string Type, string Encode, string Decode, string? Prepare = null);

    public void Read(Function function)
    {
        if (function.Name != "GetEventSource" || function.ParametersCount != 0 ||
            function.IsDependent || !BridgeType.IsNameable(function) ||
            BridgeType.Desugar(function.ReturnType.Type) is not PointerType pointer ||
            RecordSource(pointer, allowSink: false) is not { } source)
        {
            return;
        }
        source.StaticGetters.Add(function.QualifiedName());
    }

    public void Read(Class record)
    {
        var owner = record.QualifiedName();
        records.TryAdd(owner, record);
        foreach (var parent in Elements(record.BasesCount, record.GetBases))
        {
            if (parent.Access == AccessSpecifier.Public)
            {
                ReadOwner(owner, parent.Type, null);
            }
        }
        foreach (var field in Elements(record.FieldsCount, record.GetFields))
        {
            if (field.Access == AccessSpecifier.Public)
            {
                ReadOwner(owner, field.QualifiedType.Type, field.Name);
            }
        }
        foreach (var method in Elements(record.MethodsCount, record.GetMethods))
        {
            if (method.Access != AccessSpecifier.Public || method.IsDeleted || method.IsDependent)
            {
                continue;
            }
            if (method.IsStatic)
            {
                Read((Function)method);
            }
            if (owner == "RE::BSInputEventUser" && method.IsVirtual && method.Name.StartsWith("On", StringComparison.Ordinal) &&
                method.ParametersCount == 1 && BridgeType.TypedView.Visit(method.GetParameters(0).QualifiedType.Type) is PointerType pointer &&
                BridgeType.TypedView.Visit(pointer.QualifiedPointee.Type) is TagType payload)
            {
                Find(payload.Declaration.QualifiedName()).InputHandler = method.Name;
            }
        }
    }

    private void ReadOwner(string owner, CppSharp.Parser.AST.Type type, string? field)
    {
        var source = RecordSource(type);
        if (source is null || BridgeType.Desugar(type) is not TemplateSpecializationType specialization ||
            specialization.Template?.QualifiedName() != "RE::BSTEventSource")
        {
            return;
        }
        var shortOwner = owner.StartsWith("RE::", StringComparison.Ordinal) ? owner[4..] : owner;
        var member = string.IsNullOrEmpty(field) ? "" : char.ToUpperInvariant(field[0]) + field[1..];
        var observe = "Observe" + ManagedIdentifier(shortOwner) + member;
        source.Owners.TryAdd(observe, (owner, field));
    }

    private EventSources? RecordSource(CppSharp.Parser.AST.Type? type, bool allowSink = true)
    {
        type = BridgeType.Desugar(type);
        if (type is PointerType pointer)
        {
            type = BridgeType.Desugar(pointer.QualifiedPointee.Type);
        }
        if (type is not TemplateSpecializationType { ArgumentsCount: 1 } specialization ||
            specialization.Template?.QualifiedName() is not ("RE::BSTEventSource" or "RE::BSTEventSink" or "RE::BSTGlobalEvent::EventSource") ||
            (!allowSink && specialization.Template.Name == "BSTEventSink") ||
            BridgeType.Desugar(specialization.GetArguments(0).Type.Type) is not TagType payload)
        {
            return null;
        }
        return Find(payload.Declaration.QualifiedName());
    }

    private EventSources Find(string payload)
    {
        if (!sources.TryGetValue(payload, out var source))
        {
            source = new EventSources();
            sources.Add(payload, source);
        }
        return source;
    }

    public void Write(StringBuilder header, BridgeCSharpSources managed, BridgeCSharpSources views, StringBuilder registrations,
        StringBuilder native, StringBuilder catalog, Action<Declaration, string> gap)
    {
        if (sources.Count == 0)
        {
            return;
        }
        header.AppendLine("#include \"commonlib_event_sink.h\"\nnamespace f4forge {");
        var input = new List<(string Payload, string Method)>();
        var dispatch = new StringBuilder();
        native.AppendLine("void RegisterCommonLibEventSinks()\n{");
        foreach (var (payload, source) in sources)
        {
            records.TryGetValue(payload, out var record);
            var route = payload.StartsWith("RE::", StringComparison.Ordinal) ? payload[4..] : payload;
            var name = ManagedIdentifier(route);
            var group = source.InputHandler is null && source.StaticGetters.Count == 0 && source.Owners.Count == 0 ? "SourceEvents" : "Events";
            var slots = new List<Slot>();
            if (record is null)
            {
                catalog.AppendLine($"- `{payload}` is forward-declared. The bridge publishes the notification with an empty snapshot.");
            }
            var fields = record is null ? [] : SnapshotFields(record, []);
            foreach (var field in fields.DistinctBy(field => field.Name))
            {
                if (field.Access != AccessSpecifier.Public || !BridgeType.IsIdentifier(field.Name))
                {
                    gap(field, "event payload member is inaccessible or unnamed");
                    continue;
                }
                if (ProjectField(field, slots.Count) is { } slot)
                {
                    slots.Add(slot);
                }
                else
                {
                    gap(field, "event field cannot be represented in a synchronous snapshot");
                }
            }
            var observe = $"{route}.ObserveSource";
            registrations.AppendLine($"    registry.Register(\"{observe}\", bindings::Call<+[](RE::BSTEventSource<{payload}>& source) {{ source.RegisterSink(&CommonLibEventSink<{payload}>::Instance()); }}, RE::BSTEventSource<{payload}>&>);");
            header.AppendLine($"template <> struct EventBinding<{payload}> {{");
            header.AppendLine($"    static constexpr auto Name = \"{route}\";");
            header.AppendLine($"    static void WithSnapshot([[maybe_unused]] const {payload}& event, auto&& publish)\n    {{");
            foreach (var slot in slots)
            {
                if (slot.Prepare is not null)
                {
                    header.AppendLine(slot.Prepare);
                }
            }
            header.AppendLine($"        publish(std::array<std::uint64_t, {slots.Count}>{{ {string.Join(", ", slots.Select(slot => slot.Encode))} }});\n    }}\n}};");
            foreach (var getter in source.StaticGetters)
            {
                native.AppendLine($"    if (auto* source = {getter}()) {{\n        source->RegisterSink(&CommonLibEventSink<{payload}>::Instance());\n    }}");
            }
            if (source.InputHandler is { } handler)
            {
                input.Add((payload, handler));
            }
            managed.WriteLine($"\npublic static partial class {group}\n{{");
            var parameters = string.Join(", ", slots.Select(slot => $"{slot.Type} @{slot.Name}"));
            managed.WriteLine($"    public readonly record struct {name}({parameters})\n    {{");
            managed.WriteLine($"        public const string Name = \"{route}\";");
            managed.EmitInvoke("ObserveSource", "void", [("nint", "source")], observe);
            views.WriteLine($"namespace F4Forge.CommonLib.Generated.EventSources\n{{\n    public readonly struct {name}(nint address)\n    {{");
            views.EmitMethod("Observe", "void", [], $"{group}.{name}.ObserveSource(address)", isStatic: false);
            foreach (var (method, owner) in source.Owners)
            {
                var target = owner.Field is null ? $"static_cast<RE::BSTEventSource<{payload}>&>(owner)" : "owner." + owner.Field;
                var ownerRoute = route + "." + method;
                registrations.AppendLine($"    registry.Register(\"{ownerRoute}\", bindings::Call<+[]({owner.Owner}& owner) {{ {target}.RegisterSink(&CommonLibEventSink<{payload}>::Instance()); }}, {owner.Owner}&>);");
                managed.EmitInvoke(method, "void", [("nint", "owner")], ownerRoute);
                views.EmitMethod(method, "void", [("nint", "owner")], $"{group}.{name}.{method}(owner)");
            }
            managed.WriteLine("    }\n}");
            views.WriteLine("    }\n}");
            dispatch.AppendLine($"            case {group}.{name}.Name when fields.Length == {slots.Count}:");
            dispatch.AppendLine($"                Publish(name, sender, new {group}.{name}({string.Join(", ", slots.Select(slot => slot.Decode))}));\n                break;");
            catalog.AppendLine($"- `{payload}` → `{group}.{name}` ({slots.Count} snapshot fields)");
        }
        native.AppendLine("}");
        WriteInputHandler(header, native, input);
        header.AppendLine("}");
        managed.WriteLine("\npublic static partial class Bridge\n{");
        managed.WriteLine("    private static void PublishCommonLibEvent(string name, object? sender, System.ReadOnlySpan<ulong> fields)\n    {\n        switch (name)\n        {");
        managed.Write(dispatch.ToString());
        managed.WriteLine("            default: throw new System.ArgumentException($\"Invalid native event or snapshot length for {name}.\");\n        }\n    }\n}");
    }

    private IEnumerable<Field> SnapshotFields(Class record, HashSet<string> visited)
    {
        if (!visited.Add(record.QualifiedName()))
        {
            yield break;
        }
        foreach (var field in Elements(record.FieldsCount, record.GetFields))
        {
            yield return field;
        }
        foreach (var parent in Elements(record.BasesCount, record.GetBases))
        {
            if (parent.Access != AccessSpecifier.Public)
            {
                continue;
            }
            var name = BridgeType.Desugar(parent.Type) switch
            {
                TagType tag => tag.Declaration.QualifiedName(),
                TemplateSpecializationType spec when spec.Template is { } template &&
                    BridgeType.FormatArguments(Elements(spec.ArgumentsCount, spec.GetArguments)) is { } args =>
                    $"{template.QualifiedName()}<{args}>",
                _ => null,
            };
            if (name is not null && records.TryGetValue(name, out var definition))
            {
                foreach (var field in SnapshotFields(definition, visited))
                {
                    yield return field;
                }
            }
        }
    }

    private static Slot? ProjectField(Field field, int index)
    {
        var value = $"event.{field.Name}";
        var bits = $"fields[{index}]";
        var property = char.ToUpperInvariant(field.Name[0]) + field.Name[1..];
        if (BridgeType.Desugar(field.QualifiedType.Type) is TemplateSpecializationType { ArgumentsCount: > 0 } wrapper &&
            BridgeType.From(wrapper.GetArguments(0).Type) is { } argument)
        {
            if (wrapper.Template?.QualifiedName() == "REX::TEnumSet" && argument.Managed != "nint")
            {
                return new Slot(property, argument.Managed, $"static_cast<std::uint64_t>({value}.get())", $"unchecked(({argument.Managed}){bits})");
            }
            if (wrapper.Template?.QualifiedName() == "RE::BSTOptional" && argument.Managed == "bool")
            {
                return new Slot(property, "bool?", $"{value}.has_value() ? (*{value} ? 2ULL : 1ULL) : 0ULL", $"{bits} == 0 ? null : {bits} == 2");
            }
        }
        var type = BridgeType.From(field.QualifiedType);
        if (type is null)
        {
            return null;
        }
        if (type.Managed == "nint")
        {
            if (type.Native.StartsWith("RE::detail::BSFixedString<", StringComparison.Ordinal) ||
                type.Native is "RE::BSFixedString" or "RE::BSFixedStringCS" or "RE::BSFixedStringW" or "RE::BSFixedStringWCS")
            {
                var wide = type.Native.Contains("wchar_t", StringComparison.Ordinal) || type.Native.StartsWith("RE::BSFixedStringW", StringComparison.Ordinal);
                var copy = wide ? "PtrToStringUni" : "PtrToStringUTF8";
                var storage = $"text{index}";
                return new Slot(property, "string?", $"{storage} ? reinterpret_cast<std::uintptr_t>({storage}->c_str()) : 0",
                    $"global::System.Runtime.InteropServices.Marshal.{copy}(unchecked((nint){bits}))",
                    $"        const auto {storage} = CopyEventText({value}.c_str());");
            }
            if (type.Native.StartsWith("RE::BSPointerHandle<", StringComparison.Ordinal))
            {
                return new Slot(property, "uint", $"std::remove_cvref_t<decltype({value})>({value}).get_handle()", $"(uint){bits}");
            }
            var address = type.Native.EndsWith('*') ? value : $"std::addressof({value})";
            if (type.Native.StartsWith("RE::NiPointer<", StringComparison.Ordinal) ||
                type.Native.StartsWith("RE::BSTSmartPointer<", StringComparison.Ordinal))
            {
                address = value + ".get()";
            }
            return new Slot(property, "nint", $"reinterpret_cast<std::uintptr_t>({address})", $"unchecked((nint){bits})");
        }
        return type.Managed switch
        {
            "bool" => new(property, "bool", $"static_cast<std::uint64_t>({value})", $"{bits} != 0"),
            "float" => new(property, "float", $"std::bit_cast<std::uint32_t>({value})", $"System.BitConverter.UInt32BitsToSingle((uint){bits})"),
            "double" => new(property, "double", $"std::bit_cast<std::uint64_t>({value})", $"System.BitConverter.UInt64BitsToDouble({bits})"),
            _ => new(property, type.Managed, $"static_cast<std::uint64_t>({value})", $"unchecked(({type.Managed}){bits})"),
        };
    }

    private static void WriteInputHandler(StringBuilder header, StringBuilder native, List<(string Payload, string Method)> inputs)
    {
        native.AppendLine("void RegisterCommonLibInputHandler()\n{");
        if (inputs.Count > 0)
        {
            header.AppendLine("class CommonLibInputHandler final : public RE::BSInputEventUser {\npublic:");
            header.AppendLine("    bool ShouldHandleEvent(const RE::InputEvent* event) override\n    {\n        if (!event) { return false; }\n        switch (event->eventType.get()) {");
            foreach (var (payload, _) in inputs)
            {
                header.AppendLine($"        case {payload}::TYPE:");
            }
            header.AppendLine("            return true;\n        default: return false;\n        }\n    }");
            foreach (var (payload, handler) in inputs)
            {
                header.AppendLine($"    void {handler}(const {payload}* event) override\n    {{\n        if (event) {{ PublishCommonLibEvent(*event, nullptr); }}\n    }}");
            }
            header.AppendLine("};");
            native.AppendLine("    auto* controls = RE::MenuControls::GetSingleton();\n    if (!controls) { return; }\n    static CommonLibInputHandler handler;");
            native.AppendLine("    for (const auto* existing : controls->handlers) {\n        if (existing == &handler) { return; }\n    }\n    controls->RegisterHandler(&handler);");
        }
        native.AppendLine("}");
    }
}
