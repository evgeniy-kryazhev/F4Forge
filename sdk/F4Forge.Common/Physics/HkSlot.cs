namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkSlot</c>.</summary>
public sealed class HkSlot : CommonLibObject
{
    internal HkSlot(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkSlot? FromHandle(nint address) => address == 0 ? null : new HkSlot(address);

    /// <summary><c>RE::hkSlot::matchMethod(const void *, int)</c></summary>
    public uint MatchMethod(nint arg0, int arg1) =>
        Bindings.HkSlot.MatchMethod(Handle, arg0, arg1);
}
