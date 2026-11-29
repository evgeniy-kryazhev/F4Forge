namespace F4Forge.Rendering;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::ColorUpdateEvent</c>.</summary>
public static class ColorUpdateEvent
{
    /// <summary><c>RE::ColorUpdateEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.ColorUpdateEvent.GetEventSource();
}
