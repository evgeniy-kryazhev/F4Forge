using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Returns whether an engine menu is on the menu stack.</summary>
/// <param name="MenuName">The engine menu name.</param>
public sealed record IsMenuOpen(string MenuName) : IQuery<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.is_menu_open";

    /// <inheritdoc />
    public object Arguments => new { MenuName };
}
