namespace F4Forge.World;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TESObjectLoadedEvent</c>.</summary>
public static class TESObjectLoadedEvent
{
    /// <summary><c>RE::TESObjectLoadedEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESObjectLoadedEvent.GetEventSource();
}
