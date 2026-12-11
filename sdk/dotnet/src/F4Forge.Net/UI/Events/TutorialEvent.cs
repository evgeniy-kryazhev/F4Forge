using F4Forge.Net.Events;

namespace F4Forge.Net.UI.Events;

/// <summary>The engine reported a UI tutorial event. Delivered on the game thread.</summary>
/// <param name="TutorialName">The engine event name.</param>
/// <param name="MessageFormId">The associated message form ID, or zero when absent.</param>
public sealed record TutorialEvent(string TutorialName, uint MessageFormId) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.ui.tutorial";
}
