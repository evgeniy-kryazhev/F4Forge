namespace F4Forge.Workshops;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.World;

/// <summary>Typed view of <c>RE::Workshop::PlacementItemData</c>.</summary>
public sealed class WorkshopPlacementItemData : CommonLibObject
{
    internal WorkshopPlacementItemData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static WorkshopPlacementItemData? FromHandle(nint address) => address == 0 ? null : new WorkshopPlacementItemData(address);

    /// <summary><c>RE::Workshop::PlacementItemData::Set(RE::TESObjectREFR&amp;)</c></summary>
    public void Set(TESObjectREFR refr)
    {
        ArgumentNullException.ThrowIfNull(refr);

        Bindings.WorkshopPlacementItemData.Set(Handle, refr.Handle);
    }
}
