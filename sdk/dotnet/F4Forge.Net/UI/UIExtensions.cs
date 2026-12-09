using F4Forge.Net.Plugins;
using F4Forge.Net.Operations;
using F4Forge.Net.Threading;
using F4Forge.Net.UI.Queries;

namespace F4Forge.Net.UI;

/// <summary>Queries the current engine UI state through the shared message channel.</summary>
public static class UIExtensions
{
    /// <summary>Reads whether the Escape pause menu is open. Call on the game thread or use <see cref="GameThread"/> to schedule the call.</summary>
    /// <param name="context">The plugin context owning the message channel.</param>
    /// <returns>True when PauseMenu is on the menu stack; false when closed or the engine UI is unavailable.</returns>
    public static bool IsPauseMenuOpen(this PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return context.Messages.Query(new IsPauseMenuOpen());
    }
}
