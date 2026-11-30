namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpConvexPolytopeShape</c>.</summary>
public sealed class HknpConvexPolytopeShape : CommonLibObject
{
    internal HknpConvexPolytopeShape(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpConvexPolytopeShape? FromHandle(nint address) => address == 0 ? null : new HknpConvexPolytopeShape(address);

    /// <summary><c>RE::hknpConvexPolytopeShape::CreateFromVerticesInternal(const RE::hkStridedVertices&amp;, float, const RE::hknpConvexShape::BuildConfig &amp;)</c></summary>
    public static HknpConvexPolytopeShape? CreateFromVerticesInternal(HkStridedVertices vertices, float radius, nint config)
    {
        ArgumentNullException.ThrowIfNull(vertices);

        var result = Bindings.HknpConvexPolytopeShape.CreateFromVerticesInternal(vertices.Handle, radius, config);
        return HknpConvexPolytopeShape.FromHandle(result);
    }
}
