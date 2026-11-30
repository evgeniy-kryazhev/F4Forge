namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSOcclusionShape</c>.</summary>
public sealed class BSOcclusionShape : CommonLibObject
{
    internal BSOcclusionShape(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSOcclusionShape? FromHandle(nint address) => address == 0 ? null : new BSOcclusionShape(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSOcclusionShape::GetIsBox() const</c></summary>
    public bool GetIsBox() =>
        Bindings.BSOcclusionShape.GetIsBox(Handle);

    /// <summary><c>RE::BSOcclusionShape::GetIsPlane() const</c></summary>
    public bool GetIsPlane() =>
        Bindings.BSOcclusionShape.GetIsPlane(Handle);
}
