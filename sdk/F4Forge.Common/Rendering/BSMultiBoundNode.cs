namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;

/// <summary>Typed view of <c>RE::BSMultiBoundNode</c>.</summary>
public sealed class BSMultiBoundNode : CommonLibObject
{
    internal BSMultiBoundNode(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSMultiBoundNode? FromHandle(nint address) => address == 0 ? null : new BSMultiBoundNode(address);

    /// <summary><c>RE::BSMultiBoundNode::CheckBound(const RE::BSMultiBound*)</c></summary>
    public int CheckBoundOverload93847d53762d5259(nint Targetbound) =>
        Bindings.BSMultiBoundNode.CheckBoundOverload93847d53762d5259(Handle, Targetbound);

    /// <summary><c>RE::BSMultiBoundNode::CheckBound(const RE::NiBound*)</c></summary>
    public int CheckBoundOverload3ea473714a12db2e(nint Targetbound) =>
        Bindings.BSMultiBoundNode.CheckBoundOverload3ea473714a12db2e(Handle, Targetbound);

    /// <summary><c>RE::BSMultiBoundNode::GetMultiBoundRoom()</c></summary>
    public nint GetMultiBoundRoom() =>
        Bindings.BSMultiBoundNode.GetMultiBoundRoom(Handle);

    /// <summary><c>RE::BSMultiBoundNode::QPointWithin(const RE::NiPoint3*)</c></summary>
    public bool QPointWithin(NiPoint3? point) =>
        Bindings.BSMultiBoundNode.QPointWithin(Handle, point?.Handle ?? 0);
}
