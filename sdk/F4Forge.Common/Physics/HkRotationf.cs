namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkRotationf</c>.</summary>
public sealed class HkRotationf : CommonLibObject
{
    internal HkRotationf(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkRotationf? FromHandle(nint address) => address == 0 ? null : new HkRotationf(address);

    /// <summary><c>RE::hkRotationf::hkRotationf()</c></summary>
    public static OwnedValue<HkRotationf> Create()
    {
        var result = Bindings.HkRotationf.CreateOverload79053298c58b49a1();
        return OwnedValue<HkRotationf>.Create(result, static address => new HkRotationf(address));
    }
}
