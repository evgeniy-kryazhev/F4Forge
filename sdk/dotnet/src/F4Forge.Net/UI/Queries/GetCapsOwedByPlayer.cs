using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Reads the signed amount owed by the player for the current trade.</summary>
public sealed record GetCapsOwedByPlayer : IQuery<long>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.get_caps_owed_by_player";

    /// <inheritdoc />
    public object? Arguments => null;
}
