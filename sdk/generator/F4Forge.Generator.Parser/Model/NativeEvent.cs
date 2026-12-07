namespace F4Forge.Generator.Parser.Model;

public sealed record NativeEvent(
    NativeTypeReference Payload,
    IReadOnlyList<NativeEventEndpoint> Endpoints);

public enum NativeEventEndpointKind
{
    SourceGetter,
    SourceBase,
    SourceField,
    SinkBase,
    SinkField,
    InputHandler,
}

public sealed record NativeEventEndpoint(
    NativeEventEndpointKind Kind,
    string? DeclaringType,
    string DeclarationName,
    NativeTypeReference? SourceType,
    NativeAccess Access,
    NativeSourceLocation Location);
