namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpMotionCinfo</c>.</summary>
public sealed class HknpMotionCinfo : CommonLibObject
{
    internal HknpMotionCinfo(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpMotionCinfo? FromHandle(nint address) => address == 0 ? null : new HknpMotionCinfo(address);

    /// <summary><c>RE::hknpMotionCinfo::InitializeAsKeyFramed(RE::hknpBodyCinfo*, unsigned int)</c></summary>
    public void InitializeAsKeyFramed(HknpBodyCinfo? cInfos, uint cInfosNum) =>
        Bindings.HknpMotionCinfo.InitializeAsKeyFramed(Handle, cInfos?.Handle ?? 0, cInfosNum);

    /// <summary><c>RE::hknpMotionCinfo::hknpMotionCinfo()</c></summary>
    public static OwnedValue<HknpMotionCinfo> Create()
    {
        var result = Bindings.HknpMotionCinfo.Create();
        return OwnedValue<HknpMotionCinfo>.Create(result, static address => new HknpMotionCinfo(address));
    }
}
