namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSMultiBoundAABB</c>.</summary>
public sealed class BSMultiBoundAABB : CommonLibObject
{
    internal BSMultiBoundAABB(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSMultiBoundAABB? FromHandle(nint address) => address == 0 ? null : new BSMultiBoundAABB(address);

    /// <summary>Views the same native address as its primary BSMultiBoundShape base subobject.</summary>
    public BSMultiBoundShape AsBSMultiBoundShape() => ShareLifetime(new BSMultiBoundShape(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSMultiBoundAABB::IntersectPlane(const RE::NiPlane*)</c></summary>
    public bool IntersectPlane(nint plane) =>
        Bindings.BSMultiBoundAABB.IntersectPlane(Handle, plane);
}
