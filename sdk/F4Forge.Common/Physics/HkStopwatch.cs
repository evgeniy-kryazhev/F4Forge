namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkStopwatch</c>.</summary>
public sealed class HkStopwatch : CommonLibObject
{
    internal HkStopwatch(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkStopwatch? FromHandle(nint address) => address == 0 ? null : new HkStopwatch(address);

    /// <summary><c>RE::hkStopwatch::hkStopwatch()</c></summary>
    public static OwnedValue<HkStopwatch> Create()
    {
        var result = Bindings.HkStopwatch.CreateOverloadec1e4a64fcfd82b3();
        return OwnedValue<HkStopwatch>.Create(result, static address => new HkStopwatch(address));
    }
}
