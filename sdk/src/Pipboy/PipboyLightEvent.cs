namespace F4Forge.Pipboy;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::PipboyLightEvent</c>.</summary>
public static class PipboyLightEvent
{
    /// <summary><c>RE::PipboyLightEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.PipboyLightEvent.GetEventSource();
}
