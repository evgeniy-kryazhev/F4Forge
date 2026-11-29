namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpCapsuleShape</c>.</summary>
public sealed class HknpCapsuleShape : CommonLibObject
{
    internal HknpCapsuleShape(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpCapsuleShape? FromHandle(nint address) => address == 0 ? null : new HknpCapsuleShape(address);

    /// <summary><c>RE::hknpCapsuleShape::CreateCapsuleShape(const RE::hkVector4f&amp;, const RE::hkVector4f&amp;, float)</c></summary>
    public static HknpCapsuleShape? CreateCapsuleShape(HkVector4f vertexA, HkVector4f vertexB, float radius)
    {
        ArgumentNullException.ThrowIfNull(vertexA);
        ArgumentNullException.ThrowIfNull(vertexB);

        var result = Bindings.HknpCapsuleShape.CreateCapsuleShape(vertexA.Handle, vertexB.Handle, radius);
        return HknpCapsuleShape.FromHandle(result);
    }

    /// <summary><c>RE::hknpCapsuleShape::Init(const RE::hkVector4f&amp;, const RE::hkVector4f&amp;)</c></summary>
    public void Init(HkVector4f vertexA, HkVector4f vertexB)
    {
        ArgumentNullException.ThrowIfNull(vertexA);
        ArgumentNullException.ThrowIfNull(vertexB);

        Bindings.HknpCapsuleShape.Init(Handle, vertexA.Handle, vertexB.Handle);
    }
}
