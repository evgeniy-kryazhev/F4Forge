namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESLocationClearedEvent</c>.</summary>
public sealed class TESLocationClearedEvent : CommonLibObject
{
    internal TESLocationClearedEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESLocationClearedEvent? FromHandle(nint address) => address == 0 ? null : new TESLocationClearedEvent(address);

    /// <summary><c>RE::TESLocationClearedEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESLocationClearedEvent.GetEventSource();
}
