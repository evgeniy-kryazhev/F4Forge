namespace F4Forge.World;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TESCellFullyLoadedEvent</c>.</summary>
public static class TESCellFullyLoadedEvent
{
    /// <summary><c>RE::TESCellFullyLoadedEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESCellFullyLoadedEvent.GetEventSource();
}
