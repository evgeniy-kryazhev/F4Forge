namespace F4Forge.UI;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::HUDModeEvent</c>.</summary>
public static class HUDModeEvent
{
    /// <summary><c>RE::HUDModeEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.HUDModeEvent.GetEventSource();
}
