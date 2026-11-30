namespace F4Forge.Game;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TESLoadGameEvent</c>.</summary>
public static class TESLoadGameEvent
{
    /// <summary><c>RE::TESLoadGameEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESLoadGameEvent.GetEventSource();
}
