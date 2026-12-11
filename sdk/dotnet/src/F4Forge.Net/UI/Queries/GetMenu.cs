using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Reads a snapshot of a game menu, or null if no instance exists.</summary>
/// <param name="MenuName">The engine menu name.</param>
public sealed record GetMenu(string MenuName) : IQuery<MenuSnapshot?>
{
    /// <inheritdoc />
    public string MethodName => "ui.get_menu";

    /// <inheritdoc />
    public object Arguments => new { MenuName };
}
