using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Updates the UI controller type. Requires the game thread.</summary>
public sealed record UpdateControllerType : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.update_controller_type";

    /// <inheritdoc />
    public object? Arguments => null;
}
