namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESFurnitureEvent</c>.</summary>
public sealed class TESFurnitureEvent : CommonLibObject
{
    internal TESFurnitureEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESFurnitureEvent? FromHandle(nint address) => address == 0 ? null : new TESFurnitureEvent(address);

    /// <summary><c>RE::TESFurnitureEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESFurnitureEvent.GetEventSource();

    /// <summary><c>RE::TESFurnitureEvent::IsEnter() const</c></summary>
    public bool IsEnter() =>
        Bindings.TESFurnitureEvent.IsEnter(Handle);

    /// <summary><c>RE::TESFurnitureEvent::IsExit() const</c></summary>
    public bool IsExit() =>
        Bindings.TESFurnitureEvent.IsExit(Handle);
}
