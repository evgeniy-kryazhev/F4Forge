namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpBodyCinfo</c>.</summary>
public sealed class HknpBodyCinfo : CommonLibObject
{
    internal HknpBodyCinfo(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpBodyCinfo? FromHandle(nint address) => address == 0 ? null : new HknpBodyCinfo(address);

    /// <summary><c>RE::hknpBodyCinfo::hknpBodyCinfo()</c></summary>
    public static OwnedValue<HknpBodyCinfo> Create()
    {
        var result = Bindings.HknpBodyCinfo.Create();
        return OwnedValue<HknpBodyCinfo>.Create(result, static address => new HknpBodyCinfo(address));
    }
}
