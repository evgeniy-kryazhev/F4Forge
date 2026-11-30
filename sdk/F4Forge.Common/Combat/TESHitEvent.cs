namespace F4Forge.Combat;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESHitEvent</c>.</summary>
public sealed class TESHitEvent : CommonLibObject
{
    internal TESHitEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESHitEvent? FromHandle(nint address) => address == 0 ? null : new TESHitEvent(address);

    /// <summary><c>RE::TESHitEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESHitEvent.GetEventSource();
}
