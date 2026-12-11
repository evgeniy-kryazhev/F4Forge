using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Updates the encumbrance and caps display on the selected side.</summary>
public sealed record UpdateEncumbranceAndCaps(bool InContainer, int CapsDifferential) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.update_encumbrance_and_caps";

    /// <inheritdoc />
    public object Arguments => new { InContainer, CapsDifferential };
}
