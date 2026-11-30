namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Geometry;
using F4Forge.Physics;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::TESObjectCELL</c>.</summary>
public sealed class TESObjectCELL : CommonLibObject, IGameForm<TESObjectCELL>
{
    internal TESObjectCELL(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESObjectCELL? FromHandle(nint address) => address == 0 ? null : new TESObjectCELL(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x3F;

    /// <summary><c>RE::TESObjectCELL::AttatchReference3D(RE::TESObjectREFR*, bool, bool)</c></summary>
    public void AttatchReference3D(TESObjectREFR? @ref, bool onTop, bool queueAttatch) =>
        Bindings.TESObjectCELL.AttatchReference3D(Handle, @ref?.Handle ?? 0, onTop, queueAttatch);

    /// <summary><c>RE::TESObjectCELL::ForEachReference(std::function&lt;RE::BSContainer::ForEachResult (RE::TESObjectREFR *)&gt;)</c></summary>
    public void ForEachReference(nint callback) =>
        Bindings.TESObjectCELL.ForEachReference(Handle, callback);

    /// <summary><c>RE::TESObjectCELL::ForEachReferenceInRange(const RE::NiPoint3&amp;, float, std::function&lt;RE::BSContainer::ForEachResult (RE::TESObjectREFR *)&gt;)</c></summary>
    public void ForEachReferenceInRange(NiPoint3 origin, float radius, nint callback)
    {
        ArgumentNullException.ThrowIfNull(origin);

        Bindings.TESObjectCELL.ForEachReferenceInRange(Handle, origin.Handle, radius, callback);
    }

    /// <summary><c>RE::TESObjectCELL::GetCantWaitHere()</c></summary>
    public bool GetCantWaitHere() =>
        Bindings.TESObjectCELL.GetCantWaitHere(Handle);

    /// <summary><c>RE::TESObjectCELL::GetCoordinates() const</c></summary>
    public nint GetCoordinates() =>
        Bindings.TESObjectCELL.GetCoordinates(Handle);

    /// <summary><c>RE::TESObjectCELL::GetDataX()</c></summary>
    public int GetDataX() =>
        Bindings.TESObjectCELL.GetDataX(Handle);

    /// <summary><c>RE::TESObjectCELL::GetDataY()</c></summary>
    public int GetDataY() =>
        Bindings.TESObjectCELL.GetDataY(Handle);

    /// <summary><c>RE::TESObjectCELL::GetEncounterZone() const</c></summary>
    public BGSEncounterZone? GetEncounterZone()
    {
        var result = Bindings.TESObjectCELL.GetEncounterZone(Handle);
        return ShareLifetime(BGSEncounterZone.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectCELL::GetLocation() const</c></summary>
    public BGSLocation? GetLocation()
    {
        var result = Bindings.TESObjectCELL.GetLocation(Handle);
        return ShareLifetime(BGSLocation.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectCELL::GetOwner()</c></summary>
    public TESForm? GetOwner()
    {
        var result = Bindings.TESObjectCELL.GetOwner(Handle);
        return ShareLifetime(TESForm.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectCELL::GetRegionList(bool)</c></summary>
    public nint GetRegionList(bool createIfMissing) =>
        Bindings.TESObjectCELL.GetRegionList(Handle, createIfMissing);

    /// <summary><c>RE::TESObjectCELL::GetWaterType() const</c></summary>
    public TESWaterForm? GetWaterType()
    {
        var result = Bindings.TESObjectCELL.GetWaterType(Handle);
        return ShareLifetime(TESWaterForm.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectCELL::GetbhkWorld() const</c></summary>
    public nint GetbhkWorld() =>
        Bindings.TESObjectCELL.GetbhkWorld(Handle);

    /// <summary><c>RE::TESObjectCELL::HasWater() const</c></summary>
    public bool HasWater() =>
        Bindings.TESObjectCELL.HasWater(Handle);

    /// <summary><c>RE::TESObjectCELL::IsAttached() const</c></summary>
    public bool IsAttached() =>
        Bindings.TESObjectCELL.IsAttached(Handle);

    /// <summary><c>RE::TESObjectCELL::IsExterior() const</c></summary>
    public bool IsExterior() =>
        Bindings.TESObjectCELL.IsExterior(Handle);

    /// <summary><c>RE::TESObjectCELL::IsInterior() const</c></summary>
    public bool IsInterior() =>
        Bindings.TESObjectCELL.IsInterior(Handle);

    /// <summary><c>RE::TESObjectCELL::Pick(RE::bhkPickData&amp;)</c></summary>
    public NiAVObject? Pick(BhkPickData pd)
    {
        ArgumentNullException.ThrowIfNull(pd);

        var result = Bindings.TESObjectCELL.Pick(Handle, pd.Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectCELL::RemoveReference(RE::TESObjectREFR*)</c></summary>
    public void RemoveReference(TESObjectREFR? @ref) =>
        Bindings.TESObjectCELL.RemoveReference(Handle, @ref?.Handle ?? 0);

    /// <summary><c>RE::TESObjectCELL::SetCullCellMarkers(bool)</c></summary>
    public void SetCullCellMarkers(bool cull) =>
        Bindings.TESObjectCELL.SetCullCellMarkers(Handle, cull);

    /// <summary><c>RE::TESObjectCELL::UpdateAllDecals()</c></summary>
    public void UpdateAllDecals() =>
        Bindings.TESObjectCELL.UpdateAllDecals(Handle);

    /// <summary><c>RE::TESObjectCELL::UpdateAllRefsLoaded()</c></summary>
    public void UpdateAllRefsLoaded() =>
        Bindings.TESObjectCELL.UpdateAllRefsLoaded(Handle);
}
