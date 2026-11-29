namespace F4Forge.World;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TESActivateEvent</c>.</summary>
public static class TESActivateEvent
{
    /// <summary><c>RE::TESActivateEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESActivateEvent.GetEventSource();
}
