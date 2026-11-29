namespace F4Forge.AI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSNavmesh</c>.</summary>
public sealed class BSNavmesh : CommonLibObject
{
    internal BSNavmesh(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSNavmesh? FromHandle(nint address) => address == 0 ? null : new BSNavmesh(address);

    /// <summary><c>RE::BSNavmesh::QNavmeshID() const</c></summary>
    public uint QNavmeshID() =>
        Bindings.BSNavmesh.QNavmeshID(Handle);
}
