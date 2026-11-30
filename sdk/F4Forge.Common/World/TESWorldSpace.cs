namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Geometry;

/// <summary>Typed view of <c>RE::TESWorldSpace</c>.</summary>
public sealed class TESWorldSpace : CommonLibObject, IGameForm<TESWorldSpace>
{
    internal TESWorldSpace(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESWorldSpace? FromHandle(nint address) => address == 0 ? null : new TESWorldSpace(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x4A;

    /// <summary><c>RE::TESWorldSpace::AdjustMapMarkerCoord(RE::NiPoint3*, bool)</c></summary>
    public void AdjustMapMarkerCoord(NiPoint3? mapCoord, bool inverse) =>
        Bindings.TESWorldSpace.AdjustMapMarkerCoord(Handle, mapCoord?.Handle ?? 0, inverse);

    /// <summary><c>RE::TESWorldSpace::GetParentWorld(RE::TESWorldSpace::PARENT_USE_FLAG) const</c></summary>
    public TESWorldSpace? GetParentWorld(int flags)
    {
        var result = Bindings.TESWorldSpace.GetParentWorld(Handle, flags);
        return ShareLifetime(TESWorldSpace.FromHandle(result));
    }

    /// <summary><c>RE::TESWorldSpace::GetSkyCell() const</c></summary>
    public TESObjectCELL? GetSkyCell()
    {
        var result = Bindings.TESWorldSpace.GetSkyCell(Handle);
        return ShareLifetime(TESObjectCELL.FromHandle(result));
    }

    /// <summary><c>RE::TESWorldSpace::GetWaterType() const</c></summary>
    public TESWaterForm? GetWaterType()
    {
        var result = Bindings.TESWorldSpace.GetWaterType(Handle);
        return ShareLifetime(TESWaterForm.FromHandle(result));
    }
}
