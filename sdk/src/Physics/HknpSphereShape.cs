namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpSphereShape</c>.</summary>
public sealed class HknpSphereShape : CommonLibObject
{
    internal HknpSphereShape(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpSphereShape? FromHandle(nint address) => address == 0 ? null : new HknpSphereShape(address);

    /// <summary><c>RE::hknpSphereShape::CreateSphereShape(const RE::hkVector4f&amp;, float)</c></summary>
    public static HknpSphereShape? CreateSphereShape(HkVector4f center, float radius)
    {
        ArgumentNullException.ThrowIfNull(center);

        var result = Bindings.HknpSphereShape.CreateSphereShape(center.Handle, radius);
        return HknpSphereShape.FromHandle(result);
    }
}
