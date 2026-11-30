namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpConvexShape</c>.</summary>
public sealed class HknpConvexShape : CommonLibObject
{
    internal HknpConvexShape(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpConvexShape? FromHandle(nint address) => address == 0 ? null : new HknpConvexShape(address);

    /// <summary><c>RE::hknpConvexShape::CreateFromAabb(const RE::hkAabb&amp;, float, const RE::hknpConvexShape::BuildConfig &amp;)</c></summary>
    public static HknpConvexShape? CreateFromAabb(nint aabb, float radius, nint config)
    {
        var result = Bindings.HknpConvexShape.CreateFromAabb(aabb, radius, config);
        return HknpConvexShape.FromHandle(result);
    }

    /// <summary><c>RE::hknpConvexShape::CreateFromCylinder(const RE::hkVector4f&amp;, int, float, const RE::hknpConvexShape::BuildConfig &amp;)</c></summary>
    public static HknpConvexShape? CreateFromCylinder(HkVector4f halfExtent, int numVertices, float radius, nint config)
    {
        ArgumentNullException.ThrowIfNull(halfExtent);

        var result = Bindings.HknpConvexShape.CreateFromCylinder(halfExtent.Handle, numVertices, radius, config);
        return HknpConvexShape.FromHandle(result);
    }

    /// <summary><c>RE::hknpConvexShape::CreateFromHalfExtents(const RE::hkVector4f&amp;, float, const RE::hknpConvexShape::BuildConfig &amp;)</c></summary>
    public static HknpConvexShape? CreateFromHalfExtents(HkVector4f halfExtent, float radius, nint config)
    {
        ArgumentNullException.ThrowIfNull(halfExtent);

        var result = Bindings.HknpConvexShape.CreateFromHalfExtents(halfExtent.Handle, radius, config);
        return HknpConvexShape.FromHandle(result);
    }

    /// <summary><c>RE::hknpConvexShape::CreateFromIndexedVertices(const RE::hkVector4f*, const unsigned short *, int, float, const RE::hknpConvexShape::BuildConfig &amp;)</c></summary>
    public static HknpConvexShape? CreateFromIndexedVertices(
        HkVector4f? vertexBuffer,
        nint indexBuffer,
        int numVertices,
        float radius,
        nint config)
    {
        var result = Bindings.HknpConvexShape.CreateFromIndexedVertices(
            vertexBuffer?.Handle ?? 0,
            indexBuffer,
            numVertices,
            radius,
            config);
        return HknpConvexShape.FromHandle(result);
    }

    /// <summary><c>RE::hknpConvexShape::CreateFromVertices(const RE::hkStridedVertices&amp;, float, const RE::hknpConvexShape::BuildConfig &amp;)</c></summary>
    public static HknpConvexShape? CreateFromVertices(HkStridedVertices vertices, float radius, nint config)
    {
        ArgumentNullException.ThrowIfNull(vertices);

        var result = Bindings.HknpConvexShape.CreateFromVertices(vertices.Handle, radius, config);
        return HknpConvexShape.FromHandle(result);
    }
}
