using F4Forge.Net.Events;

namespace F4Forge.Net.UI.Events;

/// <summary>The engine entered or exited a menu mode. Delivered on the game thread.</summary>
/// <param name="MenuName">The engine menu name.</param>
/// <param name="EnteringMenuMode">True when entering the mode; false when exiting it.</param>
public sealed record MenuModeChangedEvent(string MenuName, bool EnteringMenuMode) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.menu.mode.changed";
}
