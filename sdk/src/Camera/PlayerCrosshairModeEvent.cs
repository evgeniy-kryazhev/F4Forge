namespace F4Forge.Camera;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::PlayerCrosshairModeEvent</c>.</summary>
public static class PlayerCrosshairModeEvent
{
    /// <summary><c>RE::PlayerCrosshairModeEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.PlayerCrosshairModeEvent.GetEventSource();
}
