using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Returns whether the engine UI singleton exists. Requires the game thread.</summary>
public sealed record IsUiAvailable : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.is_available";

    /// <inheritdoc />
    public object? Arguments => null;
}
