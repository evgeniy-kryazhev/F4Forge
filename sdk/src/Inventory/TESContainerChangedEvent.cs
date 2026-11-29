namespace F4Forge.Inventory;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TESContainerChangedEvent</c>.</summary>
public static class TESContainerChangedEvent
{
    /// <summary><c>RE::TESContainerChangedEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESContainerChangedEvent.GetEventSource();
}
