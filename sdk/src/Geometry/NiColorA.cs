namespace F4Forge.Geometry;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiColorA</c>.</summary>
public sealed class NiColorA : CommonLibObject
{
    internal NiColorA(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiColorA? FromHandle(nint address) => address == 0 ? null : new NiColorA(address);

    /// <summary><c>RE::NiColorA::NiColorA()</c></summary>
    public static OwnedValue<NiColorA> Create()
    {
        var result = Bindings.NiColorA.CreateOverloadfdf9036e07ed1207();
        return OwnedValue<NiColorA>.Create(result, static address => new NiColorA(address));
    }

    /// <summary><c>RE::NiColorA::NiColorA(const RE::NiColor&amp;)</c></summary>
    public static OwnedValue<NiColorA> Create(NiColor color)
    {
        ArgumentNullException.ThrowIfNull(color);

        var result = Bindings.NiColorA.CreateOverloadcab617db0a9f0fd1(color.Handle);
        return OwnedValue<NiColorA>.Create(result, static address => new NiColorA(address));
    }

    /// <summary><c>RE::NiColorA::NiColorA(float, float, float, float)</c></summary>
    public static OwnedValue<NiColorA> Create(float red, float green, float blue, float alpha)
    {
        var result = Bindings.NiColorA.CreateOverload59922d99ee7a1ca3(red, green, blue, alpha);
        return OwnedValue<NiColorA>.Create(result, static address => new NiColorA(address));
    }
}
