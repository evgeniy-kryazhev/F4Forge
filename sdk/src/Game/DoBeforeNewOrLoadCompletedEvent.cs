namespace F4Forge.Game;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::DoBeforeNewOrLoadCompletedEvent</c>.</summary>
public static class DoBeforeNewOrLoadCompletedEvent
{
    /// <summary><c>RE::DoBeforeNewOrLoadCompletedEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.DoBeforeNewOrLoadCompletedEvent.GetEventSource();
}
