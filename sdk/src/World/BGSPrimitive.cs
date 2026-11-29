namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::BGSPrimitive</c>.</summary>
public sealed class BGSPrimitive : CommonLibObject
{
    internal BGSPrimitive(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSPrimitive? FromHandle(nint address) => address == 0 ? null : new BGSPrimitive(address);

    /// <summary><c>RE::BGSPrimitive::CreateAbstract(RE::BGSPrimitive::PRIMITIVE_TYPE, const RE::NiPoint3*, const RE::NiColorA*)</c></summary>
    public static nint CreateAbstract(int type, NiPoint3? radii, NiColorA? color) =>
        Bindings.BGSPrimitive.CreateAbstract(type, radii?.Handle ?? 0, color?.Handle ?? 0);

    /// <summary><c>RE::BGSPrimitive::IsInside(const RE::NiPoint3&amp;) const</c></summary>
    public bool IsInside(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        return Bindings.BGSPrimitive.IsInside(Handle, point.Handle);
    }

    /// <summary><c>RE::BGSPrimitive::MakeMultiBoundShape(const RE::NiPoint3&amp;) const</c></summary>
    public BSMultiBoundShape? MakeMultiBoundShape(NiPoint3 angle)
    {
        ArgumentNullException.ThrowIfNull(angle);

        var result = Bindings.BGSPrimitive.MakeMultiBoundShape(Handle, angle.Handle);
        return ShareLifetime(BSMultiBoundShape.FromHandle(result));
    }

    /// <summary><c>RE::BGSPrimitive::SetColor(const RE::NiColorA&amp;)</c></summary>
    public void SetColor(NiColorA color)
    {
        ArgumentNullException.ThrowIfNull(color);

        Bindings.BGSPrimitive.SetColor(Handle, color.Handle);
    }

    /// <summary><c>RE::BGSPrimitive::SetRadii(const RE::NiPoint3&amp;)</c></summary>
    public void SetRadii(NiPoint3 radii)
    {
        ArgumentNullException.ThrowIfNull(radii);

        Bindings.BGSPrimitive.SetRadii(Handle, radii.Handle);
    }
}
