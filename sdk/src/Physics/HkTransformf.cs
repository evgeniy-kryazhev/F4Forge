namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkTransformf</c>.</summary>
public sealed class HkTransformf : CommonLibObject
{
    internal HkTransformf(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkTransformf? FromHandle(nint address) => address == 0 ? null : new HkTransformf(address);

    /// <summary><c>RE::hkTransformf::hkTransformf()</c></summary>
    public static OwnedValue<HkTransformf> CreateOverload7e8e7ea50929657()
    {
        var result = Bindings.HkTransformf.CreateOverload7e8e7ea50929657();
        return OwnedValue<HkTransformf>.Create(result, static address => new HkTransformf(address));
    }

    /// <summary><c>RE::hkTransformf::hkTransformf(const RE::hkRotationf&amp;, const RE::hkVector4f&amp;)</c></summary>
    public static OwnedValue<HkTransformf> Create(HkRotationf rotation, HkVector4f translation)
    {
        ArgumentNullException.ThrowIfNull(rotation);
        ArgumentNullException.ThrowIfNull(translation);

        var result = Bindings.HkTransformf.CreateOverload9d864e4f74688312(rotation.Handle, translation.Handle);
        return OwnedValue<HkTransformf>.Create(result, static address => new HkTransformf(address));
    }
}
