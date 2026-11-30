namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESRegionData</c>.</summary>
public sealed class TESRegionData : CommonLibObject
{
    internal TESRegionData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESRegionData? FromHandle(nint address) => address == 0 ? null : new TESRegionData(address);

    /// <summary><c>RE::TESRegionData::Blend()</c></summary>
    public TESRegionData? Blend()
    {
        var result = Bindings.TESRegionData.Blend(Handle);
        return ShareLifetime(TESRegionData.FromHandle(result));
    }

    /// <summary><c>RE::TESRegionData::BlendInto(const RE::TESRegionData*, unsigned int)</c></summary>
    public void BlendInto(TESRegionData? regionData, uint totalBlending) =>
        Bindings.TESRegionData.BlendInto(Handle, regionData?.Handle ?? 0, totalBlending);

    /// <summary><c>RE::TESRegionData::Copy()</c></summary>
    public TESRegionData? Copy()
    {
        var result = Bindings.TESRegionData.Copy(Handle);
        return ShareLifetime(TESRegionData.FromHandle(result));
    }

    /// <summary><c>RE::TESRegionData::GetID()</c></summary>
    public uint GetID() =>
        Bindings.TESRegionData.GetID(Handle);

    /// <summary><c>RE::TESRegionData::Initialize(RE::TESRegion*)</c></summary>
    public void Initialize(TESRegion? formal) =>
        Bindings.TESRegionData.Initialize(Handle, formal?.Handle ?? 0);

    /// <summary><c>RE::TESRegionData::LoadRegionData(RE::REGION_DATA_BASE*)</c></summary>
    public bool LoadRegionData(nint data) =>
        Bindings.TESRegionData.LoadRegionData(Handle, data);

    /// <summary><c>RE::TESRegionData::Validate()</c></summary>
    public bool Validate() =>
        Bindings.TESRegionData.Validate(Handle);
}
