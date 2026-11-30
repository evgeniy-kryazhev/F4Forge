namespace F4Forge.Actors;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TESSwitchRaceCompleteEvent</c>.</summary>
public static class TESSwitchRaceCompleteEvent
{
    /// <summary><c>RE::TESSwitchRaceCompleteEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESSwitchRaceCompleteEvent.GetEventSource();
}
