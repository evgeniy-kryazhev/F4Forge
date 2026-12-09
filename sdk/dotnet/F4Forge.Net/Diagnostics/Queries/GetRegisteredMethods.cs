using F4Forge.Net.Operations;

namespace F4Forge.Net.Diagnostics.Queries;

/// <summary>Reads the names of methods currently registered on the shared message channel.</summary>
public sealed record GetRegisteredMethods : IQuery<string[]>
{
    /// <inheritdoc />
    public string MethodName => "diagnostics.methods";

    /// <inheritdoc />
    public object? Arguments => null;
}
