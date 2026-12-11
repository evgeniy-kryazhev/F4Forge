using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Sets the active barter menu's suppressed state.</summary>
public sealed record SetMenuSuppressed(bool Suppressed) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.set_menu_suppressed";

    /// <inheritdoc />
    public object Arguments => new { Suppressed };
}
