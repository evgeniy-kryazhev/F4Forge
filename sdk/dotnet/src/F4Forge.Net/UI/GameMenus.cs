using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.UI.Commands;
using F4Forge.Net.UI.Queries;

namespace F4Forge.Net.UI;

/// <summary>Accesses the engine UI and its menu registry. Call methods on the game thread.</summary>
public sealed class GameMenus
{
    private readonly IMessageChannel _messages;

    /// <summary>Creates a facade using the plugin's scoped message channel.</summary>
    public GameMenus(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _messages = context.Messages;
    }

    /// <summary>Returns whether the engine UI singleton exists.</summary>
    public bool IsUiAvailable() => _messages.Query(new IsUiAvailable());

    /// <summary>Returns the registered menu names, including menus without live instances.</summary>
    public IReadOnlyList<string> GetRegisteredMenus() => _messages.Query(new GetRegisteredMenus());

    /// <summary>Reads a menu instance by name, or returns null when no instance exists.</summary>
    public MenuSnapshot? GetMenu(string menuName) => _messages.Query(new GetMenu(menuName));

    /// <summary>Reads the menu instance identified by <typeparamref name="TMenu"/>, if present.</summary>
    public MenuSnapshot? GetMenu<TMenu>() where TMenu : IMenuName => GetMenu(TMenu.MenuName);

    /// <summary>Returns whether the named menu is on the menu stack.</summary>
    public bool IsMenuOpen(string menuName) => _messages.Query(new IsMenuOpen(menuName));

    /// <summary>Returns whether the menu identified by <typeparamref name="TMenu"/> is on the menu stack.</summary>
    public bool IsMenuOpen<TMenu>() where TMenu : IMenuName => IsMenuOpen(TMenu.MenuName);

    /// <summary>Returns whether the named custom renderer has quads.</summary>
    public bool CustomRendererHasQuads(string rendererName) => _messages.Query(new CustomRendererHasQuads(rendererName));

    /// <summary>Refreshes the engine cursor state.</summary>
    public void RefreshCursor() => _messages.Execute(new RefreshCursor());

    /// <summary>Updates the engine UI's controller type.</summary>
    public void UpdateControllerType() => _messages.Execute(new UpdateControllerType());

    /// <summary>Registers a custom Scaleform menu for the lifetime of the game process.</summary>
    /// <param name="menuName">A unique engine menu name.</param>
    /// <param name="moviePath">A game-relative SWF path under <c>Interface/</c>.</param>
    /// <param name="menuObjectPath">An optional path to the movie's menu object.</param>
    public void RegisterMenu(string menuName, string moviePath, string menuObjectPath = "") =>
        _messages.Execute(new RegisterMenu(menuName, moviePath, menuObjectPath));
}
