namespace F4Forge.Actors;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TESEnterSneakingEvent</c>.</summary>
public static class TESEnterSneakingEvent
{
    /// <summary><c>RE::TESEnterSneakingEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESEnterSneakingEvent.GetEventSource();
}
