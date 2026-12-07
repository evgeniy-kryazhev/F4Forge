using F4Forge.Generator.Parser.Model;
using static F4Forge.Generator.Parser.Model.BridgeEventCatalog;

namespace F4Forge.Generator.Formatters.Cpp;

public static class CppEventWriter
{
    public static void WriteAdapters(TextWriter writer, IReadOnlyList<EventRegistration> events)
    {
        if (events.Count == 0)
        {
            return;
        }

        writer.WriteLine("namespace {");
        for (var index = 0; index < events.Count; index++)
        {
            var entry = events[index];
            var values = new List<string> { "std::addressof(event)" };
            foreach (var field in entry.Fields)
            {
                var owner = "event";
                foreach (var parent in field.BasePath)
                {
                    owner = $"static_cast<const ::{parent}&>({owner})";
                }
                var member = $"{owner}.{field.Name}";
                values.Add(field.Encoding == EventFieldEncoding.Address
                    ? $"std::addressof({member})" : $"static_cast<std::remove_cvref_t<decltype({member})>>({member})");
            }

            var arguments = string.Join(", ", values.Select(value => $"plugins::CallbackArgument({value})"));
            writer.WriteLine($"void PublishEvent_{index}(const ::{entry.NativeType}& event, const void* sender)");
            writer.WriteLine("{");
            writer.WriteLine($"    const std::uint64_t values[] = {{ {arguments} }};");
            writer.WriteLine("    plugins::CallbackMessage message{values, static_cast<std::int32_t>(std::size(values)), 0};");
            writer.WriteLine("    const F4SEValue payload{ValueType::Callback, {.pointer = &message}};");
            writer.WriteLine($"    PublishEvent(\"{entry.Channel}\", sender, payload);");
            writer.WriteLine("}");
            writer.WriteLine();
        }

        WriteInputHandler(writer, events);
        writer.WriteLine("}");
        writer.WriteLine();
    }

    public static void WriteRegistrations(TextWriter writer, IReadOnlyList<EventRegistration> events)
    {
        for (var index = 0; index < events.Count; index++)
        {
            var entry = events[index];
            if (entry.InputHandler is null)
            {
                var eventType = $"::{entry.NativeType}";
                var sourceType = $"::RE::BSTEventSource<{eventType}>";
                var sink = $"&CommonLibEventSink<{eventType}, PublishEvent_{index}>::Instance()";
                writer.WriteLine($"    registry.Register(\"{entry.ObserveSourceRoute}\", bindings::Call<+[]({sourceType}& source) {{");
                writer.WriteLine($"        source.RegisterSink({sink});");
                writer.WriteLine($"    }}, {sourceType}&>);");
                foreach (var source in entry.Sources)
                {
                    WriteSourceRegistration(writer, source, sourceType, sink);
                }
            }
        }

        if (events.FirstOrDefault(entry => entry.InputHandler is not null) is { } input)
        {
            writer.WriteLine($"    registry.Register(\"{input.ObserveInputRoute}\", bindings::Call<RegisterGeneratedInputHandler>);");
        }
    }

    private static void WriteSourceRegistration(TextWriter writer, EventSource source, string sourceType, string sink)
    {
        var endpoint = source.Endpoint;
        switch (endpoint.Kind)
        {
            case NativeEventEndpointKind.SourceGetter:
                writer.WriteLine($"    registry.Register(\"{source.Route}\", bindings::Call<+[] {{");
                if (BridgeValueTypes.Unwrap(endpoint.SourceType!).Kind == NativeTypeKind.Reference)
                {
                    writer.WriteLine($"        ::{endpoint.DeclarationName}().RegisterSink({sink});");
                }
                else
                {
                    writer.WriteLine($"        if (auto* source = ::{endpoint.DeclarationName}()) {{");
                    writer.WriteLine($"            source->RegisterSink({sink});");
                    writer.WriteLine("        }");
                }
                writer.WriteLine("    }>);");
                break;
            case NativeEventEndpointKind.SourceBase:
            case NativeEventEndpointKind.SourceField:
                var owner = $"::{endpoint.DeclaringType}&";
                writer.WriteLine($"    registry.Register(\"{source.Route}\", bindings::Call<+[]({owner} owner) {{");
                if (endpoint.Kind == NativeEventEndpointKind.SourceBase)
                {
                    writer.WriteLine($"        static_cast<{sourceType}&>(owner).RegisterSink({sink});");
                }
                else
                {
                    var field = endpoint.DeclarationName.Split("::")[^1];
                    writer.WriteLine($"        owner.{field}.RegisterSink({sink});");
                }
                writer.WriteLine($"    }}, {owner}>);");
                break;
        }
    }

    private static void WriteInputHandler(TextWriter writer, IReadOnlyList<EventRegistration> events)
    {
        var inputs = events.Select((entry, index) => (entry, index)).Where(item => item.entry.InputHandler is not null).ToArray();
        if (inputs.Length == 0)
        {
            return;
        }

        writer.WriteLine("class GeneratedInputHandler final : public RE::BSInputEventUser {");
        writer.WriteLine("public:");
        writer.WriteLine("    bool ShouldHandleEvent(const RE::InputEvent* event) override");
        writer.WriteLine("    {");
        writer.WriteLine("        if (!event) { return false; }");
        writer.WriteLine("        switch (event->eventType.get()) {");
        foreach (var (entry, _) in inputs)
        {
            writer.WriteLine($"        case ::{entry.NativeType}::TYPE:");
        }
        writer.WriteLine("            return true;");
        writer.WriteLine("        default:");
        writer.WriteLine("            return false;");
        writer.WriteLine("        }");
        writer.WriteLine("    }");
        foreach (var (entry, index) in inputs)
        {
            writer.WriteLine($"    void {entry.InputHandler}(const ::{entry.NativeType}* event) override");
            writer.WriteLine("    {");
            writer.WriteLine($"        if (event) {{ PublishEvent_{index}(*event, nullptr); }}");
            writer.WriteLine("    }");
        }

        writer.WriteLine("};");
        writer.WriteLine();
        writer.WriteLine("void RegisterGeneratedInputHandler()");
        writer.WriteLine("{");
        writer.WriteLine("    auto* controls = RE::MenuControls::GetSingleton();");
        writer.WriteLine("    if (!controls) { return; }");
        writer.WriteLine("    static GeneratedInputHandler handler;");
        writer.WriteLine("    for (const auto* existing : controls->handlers) {");
        writer.WriteLine("        if (existing == &handler) { return; }");
        writer.WriteLine("    }");
        writer.WriteLine("    controls->RegisterHandler(&handler);");
        writer.WriteLine("}");
    }
}
