namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESDeathEvent</c>.</summary>
public sealed class TESDeathEvent : CommonLibObject
{
    internal TESDeathEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESDeathEvent? FromHandle(nint address) => address == 0 ? null : new TESDeathEvent(address);

    /// <summary><c>RE::TESDeathEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESDeathEvent.GetEventSource();
}
