namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpTriangleShape</c>.</summary>
public sealed class HknpTriangleShape : CommonLibObject
{
    internal HknpTriangleShape(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpTriangleShape? FromHandle(nint address) => address == 0 ? null : new HknpTriangleShape(address);

    /// <summary><c>RE::hknpTriangleShape::CreateEmptyTriangleShape(float)</c></summary>
    public static HknpTriangleShape? CreateEmptyTriangleShape(float radius)
    {
        var result = Bindings.HknpTriangleShape.CreateEmptyTriangleShape(radius);
        return HknpTriangleShape.FromHandle(result);
    }

    /// <summary><c>RE::hknpTriangleShape::CreateTriangleShape(const RE::hkVector4f&amp;, const RE::hkVector4f&amp;, const RE::hkVector4f&amp;, float)</c></summary>
    public static HknpTriangleShape? CreateTriangleShape(
        HkVector4f vertexA,
        HkVector4f vertexB,
        HkVector4f vertexC,
        float radius)
    {
        ArgumentNullException.ThrowIfNull(vertexA);
        ArgumentNullException.ThrowIfNull(vertexB);
        ArgumentNullException.ThrowIfNull(vertexC);

        var result = Bindings.HknpTriangleShape.CreateTriangleShape(vertexA.Handle, vertexB.Handle, vertexC.Handle, radius);
        return HknpTriangleShape.FromHandle(result);
    }

    /// <summary><c>RE::hknpTriangleShape::SetVertices(const RE::hkVector4f&amp;, const RE::hkVector4f&amp;, const RE::hkVector4f&amp;)</c></summary>
    public void SetVertices(HkVector4f vertexA, HkVector4f vertexB, HkVector4f vertexC)
    {
        ArgumentNullException.ThrowIfNull(vertexA);
        ArgumentNullException.ThrowIfNull(vertexB);
        ArgumentNullException.ThrowIfNull(vertexC);

        Bindings.HknpTriangleShape.SetVertices(Handle, vertexA.Handle, vertexB.Handle, vertexC.Handle);
    }
}
