using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Registers a native Scaleform menu factory for the game process. Requires the game thread.</summary>
/// <param name="MenuName">A unique engine menu name. Repeating the same definition is allowed.</param>
/// <param name="MoviePath">The game-relative path to an SWF under <c>Interface/</c>.</param>
/// <param name="MenuObjectPath">An optional path to the movie's menu object.</param>
public sealed record RegisterMenu(string MenuName, string MoviePath, string MenuObjectPath = "") : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.register_menu";

    /// <inheritdoc />
    public object Arguments => new { MenuName, MoviePath, MenuObjectPath };
}
