namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpCompoundShape</c>.</summary>
public sealed class HknpCompoundShape : CommonLibObject
{
    internal HknpCompoundShape(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpCompoundShape? FromHandle(nint address) => address == 0 ? null : new HknpCompoundShape(address);

    /// <summary><c>RE::hknpCompoundShape::GetInstanceAabb(RE::hknpShapeInstanceId, RE::hkAabb&amp;) const</c></summary>
    public void GetInstanceAabb(nint id, nint @out) =>
        Bindings.HknpCompoundShape.GetInstanceAabb(Handle, id, @out);

    /// <summary><c>RE::hknpCompoundShape::UpdateAabb()</c></summary>
    public bool UpdateAabb() =>
        Bindings.HknpCompoundShape.UpdateAabb(Handle);
}
