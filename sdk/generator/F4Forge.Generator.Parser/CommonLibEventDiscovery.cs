using F4Forge.Generator.Parser.Model;

namespace F4Forge.Generator.Parser;

internal static class CommonLibEventDiscovery
{
    public static NativeEvent[] Find(IReadOnlyList<NativeType> types, IReadOnlyList<NativeMethod> methods)
    {
        var events = new SortedDictionary<string, EventEndpoints>(StringComparer.Ordinal);
        foreach (var owner in types)
        {
            foreach (var parent in owner.Bases)
            {
                var endpoint = new NativeEventEndpoint(NativeEventEndpointKind.SourceBase, owner.QualifiedName,
                    owner.QualifiedName, parent.Type, parent.Access, owner.Location);
                RecordEndpoint(events, endpoint, allowSink: true);
            }

            foreach (var field in owner.Fields)
            {
                var endpoint = new NativeEventEndpoint(NativeEventEndpointKind.SourceField, owner.QualifiedName,
                    field.QualifiedName, field.Type, field.Access, field.Location);
                RecordEndpoint(events, endpoint, allowSink: true);
            }
        }

        foreach (var method in methods)
        {
            if (method.IsDeleted || method.TemplateParameters.Count != 0)
            {
                continue;
            }

            if (method.Name == "GetEventSource" && method.Parameters.Count == 0 &&
                (method.Kind == NativeMethodKind.FreeFunction || method.IsStatic) &&
                Unwrap(method.ReturnType, allowIndirection: false) is { Kind: NativeTypeKind.Pointer or NativeTypeKind.Reference })
            {
                var endpoint = new NativeEventEndpoint(NativeEventEndpointKind.SourceGetter, method.DeclaringType,
                    method.QualifiedName, method.ReturnType, method.Access, method.Location);
                RecordEndpoint(events, endpoint, allowSink: false);
            }

            if (method.DeclaringType == "RE::BSInputEventUser" && method.IsVirtual &&
                method.Name.StartsWith("On", StringComparison.Ordinal) && method.Parameters.Count == 1 &&
                Unwrap(method.Parameters[0].Type, allowIndirection: false) is { Kind: NativeTypeKind.Pointer })
            {
                var endpoint = new NativeEventEndpoint(NativeEventEndpointKind.InputHandler, method.DeclaringType,
                    method.QualifiedName, null, method.Access, method.Location);
                AddEndpoint(events, Unwrap(method.Parameters[0].Type), endpoint);
            }
        }

        return events.Values.Select(item => new NativeEvent(item.Payload, item.Endpoints.ToArray())).ToArray();
    }

    private static void RecordEndpoint(
        SortedDictionary<string, EventEndpoints> events,
        NativeEventEndpoint endpoint,
        bool allowSink)
    {
        var source = Unwrap(endpoint.SourceType);
        if (source is not { TemplateArguments.Count: 1 })
        {
            return;
        }

        if (allowSink && source.TemplateName is ("RE::BSTEventSink" or "RE::BSTValueEventSink"))
        {
            var sinkKind = endpoint.Kind == NativeEventEndpointKind.SourceBase
                ? NativeEventEndpointKind.SinkBase
                : NativeEventEndpointKind.SinkField;
            endpoint = endpoint with { Kind = sinkKind };
        }
        else if (source.TemplateName is not ("RE::BSTEventSource" or "RE::BSTGlobalEvent::EventSource"))
        {
            return;
        }

        AddEndpoint(events, Unwrap(source.TemplateArguments[0].Type, allowIndirection: false), endpoint);
    }

    private static void AddEndpoint(
        SortedDictionary<string, EventEndpoints> events,
        NativeTypeReference? payload,
        NativeEventEndpoint endpoint)
    {
        if (payload is not
            {
                Kind: NativeTypeKind.Class or NativeTypeKind.Struct or NativeTypeKind.Union or NativeTypeKind.Enum,
                DeclarationName: { } name,
            } || IsDependent(payload))
        {
            return;
        }

        if (!events.TryGetValue(name, out var item))
        {
            item = new EventEndpoints(payload);
            events.Add(name, item);
        }

        item.Endpoints.Add(endpoint);
    }

    private static bool IsDependent(NativeTypeReference type)
    {
        return type.Kind is NativeTypeKind.TemplateParameter or NativeTypeKind.Unresolved ||
            (type.ElementType is { } element && IsDependent(element)) ||
            type.TemplateArguments.Any(argument => argument.Type is { } argumentType && IsDependent(argumentType));
    }

    private static NativeTypeReference? Unwrap(NativeTypeReference? type, bool allowIndirection = true)
    {
        while (type is { Kind: NativeTypeKind.Alias or NativeTypeKind.Qualified })
        {
            type = type.ElementType;
        }

        if (allowIndirection && type is { Kind: NativeTypeKind.Pointer or NativeTypeKind.Reference })
        {
            return Unwrap(type.ElementType, allowIndirection: false);
        }

        return type;
    }

    private sealed class EventEndpoints(NativeTypeReference payload)
    {
        public NativeTypeReference Payload { get; } = payload;
        public List<NativeEventEndpoint> Endpoints { get; } = [];
    }
}
