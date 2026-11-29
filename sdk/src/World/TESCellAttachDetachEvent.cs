namespace F4Forge.World;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TESCellAttachDetachEvent</c>.</summary>
public static class TESCellAttachDetachEvent
{
    /// <summary><c>RE::TESCellAttachDetachEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESCellAttachDetachEvent.GetEventSource();
}
