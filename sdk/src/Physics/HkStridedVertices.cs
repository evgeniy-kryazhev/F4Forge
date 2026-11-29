namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkStridedVertices</c>.</summary>
public sealed class HkStridedVertices : CommonLibObject
{
    internal HkStridedVertices(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkStridedVertices? FromHandle(nint address) => address == 0 ? null : new HkStridedVertices(address);

    /// <summary><c>RE::hkStridedVertices::hkStridedVertices()</c></summary>
    public static OwnedValue<HkStridedVertices> Create()
    {
        var result = Bindings.HkStridedVertices.CreateOverloadcb1188ad66159891();
        return OwnedValue<HkStridedVertices>.Create(result, static address => new HkStridedVertices(address));
    }

    /// <summary><c>RE::hkStridedVertices::hkStridedVertices(const RE::hkArrayBase&lt;RE::hkVector4f&gt; &amp;)</c></summary>
    public static OwnedValue<HkStridedVertices> Create(nint vertices)
    {
        var result = Bindings.HkStridedVertices.CreateOverload64d55b8c199302b9(vertices);
        return OwnedValue<HkStridedVertices>.Create(result, static address => new HkStridedVertices(address));
    }

    /// <summary><c>RE::hkStridedVertices::size() const</c></summary>
    public int Size() =>
        Bindings.HkStridedVertices.Size(Handle);
}
