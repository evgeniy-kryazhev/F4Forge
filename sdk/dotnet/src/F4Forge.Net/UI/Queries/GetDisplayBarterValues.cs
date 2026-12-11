using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Reads whether the menu displays barter values.</summary>
public sealed record GetDisplayBarterValues : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.get_display_barter_values";

    /// <inheritdoc />
    public object? Arguments => null;
}
