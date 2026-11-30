namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESObjectREFR::RemoveItemData</c>.</summary>
public sealed class TESObjectREFRRemoveItemData : CommonLibObject
{
    internal TESObjectREFRRemoveItemData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESObjectREFRRemoveItemData? FromHandle(nint address) => address == 0 ? null : new TESObjectREFRRemoveItemData(address);

    /// <summary><c>RE::TESObjectREFR::RemoveItemData::RemoveItemData(RE::TESBoundObject*, int)</c></summary>
    public static OwnedValue<TESObjectREFRRemoveItemData> CreateOverloade0fbcf1f2f74f0a(TESBoundObject? @object, int count)
    {
        var result = Bindings.TESObjectREFRRemoveItemData.CreateOverloade0fbcf1f2f74f0a(@object?.Handle ?? 0, count);
        return OwnedValue<TESObjectREFRRemoveItemData>.Create(result, static address => new TESObjectREFRRemoveItemData(address));
    }

    /// <summary><c>RE::TESObjectREFR::RemoveItemData::RemoveItemData(RE::TESForm*, int)</c></summary>
    public static OwnedValue<TESObjectREFRRemoveItemData> Create(TESForm? form, int count)
    {
        var result = Bindings.TESObjectREFRRemoveItemData.CreateOverloadd39f758011d654eb(form?.Handle ?? 0, count);
        return OwnedValue<TESObjectREFRRemoveItemData>.Create(result, static address => new TESObjectREFRRemoveItemData(address));
    }
}
