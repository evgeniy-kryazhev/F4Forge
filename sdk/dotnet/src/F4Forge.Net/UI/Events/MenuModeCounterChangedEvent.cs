using F4Forge.Net.Events;

namespace F4Forge.Net.UI.Events;

/// <summary>The engine changed its menu mode counter. Delivered on the game thread.</summary>
/// <param name="MenuName">The engine menu name.</param>
/// <param name="Incrementing">True for increments; false for decrements.</param>
public sealed record MenuModeCounterChangedEvent(string MenuName, bool Incrementing) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.menu.mode.counter.changed";
}
