using F4Forge.Net.Events;

namespace F4Forge.Net.Terminal.Events;

/// <summary>Signals a native terminal-hacked notification. No terminal identity is exposed.</summary>
public sealed record TerminalHackedEvent : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.terminal.hacked";
}
