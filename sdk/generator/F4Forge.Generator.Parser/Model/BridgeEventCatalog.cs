namespace F4Forge.Generator.Parser.Model;

public static class BridgeEventCatalog
{
    public static Projection Build(NativeLibraryModel model, IReadOnlyDictionary<string, NativeType> types)
    {
        var getters = model.Methods.Where(method =>
            method.Name == "GetEventSource" && method.Parameters.Count == 0 &&
            (method.IsStatic || method.Kind == NativeMethodKind.FreeFunction))
            .ToLookup(method => (method.QualifiedName, method.Location));
        var events = new List<EventRegistration>();
        var gaps = new List<string>();
        foreach (var nativeEvent in model.Events)
        {
            if (nativeEvent.Payload.DeclarationName is not { } name ||
                !BridgeMethodCatalog.IsAccessible(name, types) ||
                types[name].Location.File is not { } header)
            {
                gaps.Add($"{nativeEvent.Payload.Spelling}: the event payload has no accessible, includable declaration.");
                continue;
            }

            var sources = new List<EventSource>();
            var inputHandler = default(string);
            foreach (var endpoint in nativeEvent.Endpoints.Distinct())
            {
                if (endpoint.Kind is NativeEventEndpointKind.SinkBase or NativeEventEndpointKind.SinkField)
                {
                    continue;
                }

                if (endpoint.Kind == NativeEventEndpointKind.InputHandler)
                {
                    inputHandler = endpoint.DeclarationName.Split("::")[^1];
                    continue;
                }

                if (endpoint.Access is NativeAccess.Private or NativeAccess.Protected ||
                    (endpoint.DeclaringType is { } owner && !BridgeMethodCatalog.IsAccessible(owner, types)))
                {
                    gaps.Add($"{name} via {endpoint.DeclarationName}: the event source is inaccessible.");
                    continue;
                }

                if (endpoint.Kind == NativeEventEndpointKind.SourceGetter &&
                    !getters[(endpoint.DeclarationName, endpoint.Location)].Any(method =>
                        (method.IsInline && method.HasBody) || method.ArchiveSymbol is not null))
                {
                    gaps.Add($"{name} via {endpoint.DeclarationName}: no source getter definition was verified.");
                    continue;
                }

                sources.Add(new EventSource(endpoint, $"CommonLib.Event::{name}.Observe::{endpoint.Kind}::{endpoint.DeclarationName}"));
            }

            var channel = $"CommonLib.Event::{name}";
            var fields = new List<EventField>();
            AddFields(types[name], types, [], new HashSet<string>(StringComparer.Ordinal), fields);
            events.Add(new EventRegistration(nativeEvent, channel, header, sources, inputHandler, fields));
        }

        return new Projection(events, gaps.Order(StringComparer.Ordinal).ToArray());
    }

    private static void AddFields(NativeType owner, IReadOnlyDictionary<string, NativeType> types, string[] bases,
        HashSet<string> visited, List<EventField> fields)
    {
        if (!visited.Add(owner.QualifiedName))
        {
            return;
        }

        foreach (var field in owner.Fields)
        {
            if (field.Access is NativeAccess.Public && field.Storage != "Static" &&
                BridgeMethodCatalog.IsQualifiedIdentifier(field.Name) &&
                ProjectField(field, types, bases) is { } projected)
            {
                fields.Add(projected);
            }
        }

        foreach (var parent in owner.Bases)
        {
            if (parent.Access == NativeAccess.Public &&
                BridgeValueTypes.Unwrap(parent.Type).DeclarationName is { } name &&
                BridgeMethodCatalog.IsAccessible(name, types))
            {
                AddFields(types[name], types, [.. bases, name], visited, fields);
            }
        }
    }

    private static EventField? ProjectField(
        NativeVariable field, IReadOnlyDictionary<string, NativeType> types, IReadOnlyList<string> bases)
    {
        var type = BridgeValueTypes.Unwrap(field.Type);
        if (BridgeValueTypes.ManagedScalar(type, types) is { } scalar and not "void")
        {
            return new EventField(field.Name, scalar, EventFieldEncoding.Value, bases);
        }

        return type.Kind switch
        {
            NativeTypeKind.Pointer => new EventField(field.Name, "nint", EventFieldEncoding.Value, bases),
            NativeTypeKind.Reference or NativeTypeKind.Class or NativeTypeKind.Struct or NativeTypeKind.Union or
                NativeTypeKind.Array => new EventField(field.Name, "nint", EventFieldEncoding.Address, bases),
            _ => null,
        };
    }

    public sealed record Projection(IReadOnlyList<EventRegistration> Events, IReadOnlyList<string> CoverageGaps);

    public sealed record EventRegistration(
        NativeEvent Event,
        string Channel,
        string Header,
        IReadOnlyList<EventSource> Sources,
        string? InputHandler,
        IReadOnlyList<EventField> Fields)
    {
        public string NativeType => Event.Payload.DeclarationName!;
        public string ObserveSourceRoute => Channel + ".ObserveSource";
        public string ObserveInputRoute => "CommonLib.Event::Input.Observe";
    }

    public sealed record EventSource(NativeEventEndpoint Endpoint, string Route);
    public sealed record EventField(
        string Name, string ManagedType, EventFieldEncoding Encoding, IReadOnlyList<string> BasePath);

    public enum EventFieldEncoding
    {
        Value,
        Address,
    }
}
