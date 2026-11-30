namespace F4Forge.Runtime;

using F4Forge.Bridge;

/// <summary>Runtime notifications delivered on the publishing thread.</summary>
public static class RuntimeEvents
{
    private static readonly Bridge.NamedEvent<Events.BSTGlobalEventKillSDMEvent> BSTGlobalEventKillSDMEventHandlers =
        new(Events.BSTGlobalEventKillSDMEvent.Name);

    /// <summary>Raised for <c>BSTGlobalEvent::KillSDMEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BSTGlobalEventKillSDMEventSource.ObserveBSTGlobalEventKillSDMEvent"/>.</remarks>
    public static event EventHandler<Events.BSTGlobalEventKillSDMEvent> OnBSTGlobalEventKillSDM
    {
        add => BSTGlobalEventKillSDMEventHandlers.Add(value);
        remove => BSTGlobalEventKillSDMEventHandlers.Remove(value);
    }
}
