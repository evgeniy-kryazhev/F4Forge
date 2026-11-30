namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Handles;

/// <summary>Typed view of <c>RE::BGSInventoryItem</c>.</summary>
public sealed class BGSInventoryItem : CommonLibObject
{
    internal BGSInventoryItem(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSInventoryItem? FromHandle(nint address) => address == 0 ? null : new BGSInventoryItem(address);

    /// <summary><c>RE::BGSInventoryItem::FindAndWriteStackData(RE::BGSInventoryItem::StackDataCompareFunctor &amp;, RE::BGSInventoryItem::StackDataWriteFunctor &amp;, bool, RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;)</c></summary>
    public bool FindAndWriteStackData(
        BGSInventoryItemStackDataCompareFunctor compareFunc,
        BGSInventoryItemStackDataWriteFunctor writeFunc,
        bool manualMerge,
        WorldReferenceHandle owner)
    {
        ArgumentNullException.ThrowIfNull(compareFunc);
        ArgumentNullException.ThrowIfNull(writeFunc);
        ArgumentNullException.ThrowIfNull(owner);

        return Bindings.BGSInventoryItem.FindAndWriteStackData(Handle, compareFunc.Handle, writeFunc.Handle, manualMerge, owner.Handle);
    }

    /// <summary><c>RE::BGSInventoryItem::GetCount() const</c></summary>
    public uint GetCount() =>
        Bindings.BGSInventoryItem.GetCount(Handle);

    /// <summary><c>RE::BGSInventoryItem::GetDisplayFullName(const RE::ExtraDataList*) const</c></summary>
    public nint GetDisplayFullName(ExtraDataList? extra) =>
        Bindings.BGSInventoryItem.GetDisplayFullNameOverload15b1b53943dcdefb(Handle, extra?.Handle ?? 0);

    /// <summary><c>RE::BGSInventoryItem::GetDisplayFullName(unsigned int) const</c></summary>
    public nint GetDisplayFullName(uint stackID) =>
        Bindings.BGSInventoryItem.GetDisplayFullNameOverload3859b789dfbcd3d5(Handle, stackID);

    /// <summary><c>RE::BGSInventoryItem::GetExtraDataAt(unsigned int)</c></summary>
    public OwnedValue<ExtraDataList> GetExtraDataAt(uint index)
    {
        var result = Bindings.BGSInventoryItem.GetExtraDataAt(Handle, index);
        return OwnedValue<ExtraDataList>.Create(result, static address => new ExtraDataList(address));
    }

    /// <summary><c>RE::BGSInventoryItem::GetInstanceData(unsigned int) const</c></summary>
    public TBOInstanceData? GetInstanceData(uint stackID)
    {
        var result = Bindings.BGSInventoryItem.GetInstanceData(Handle, stackID);
        return ShareLifetime(TBOInstanceData.FromHandle(result));
    }

    /// <summary><c>RE::BGSInventoryItem::GetInventoryValue(unsigned int, bool) const</c></summary>
    public int GetInventoryValue(uint stackID, bool scale) =>
        Bindings.BGSInventoryItem.GetInventoryValue(Handle, stackID, scale);

    /// <summary><c>RE::BGSInventoryItem::GetStackByID(unsigned int) const</c></summary>
    public BGSInventoryItemStack? GetStackByID(uint stackID)
    {
        var result = Bindings.BGSInventoryItem.GetStackByID(Handle, stackID);
        return ShareLifetime(BGSInventoryItemStack.FromHandle(result));
    }

    /// <summary><c>RE::BGSInventoryItem::GetStackCount()</c></summary>
    public long GetStackCount() =>
        Bindings.BGSInventoryItem.GetStackCount(Handle);

    /// <summary><c>RE::BGSInventoryItem::GetTotalWeight()</c></summary>
    public float GetTotalWeight() =>
        Bindings.BGSInventoryItem.GetTotalWeight(Handle);

    /// <summary><c>RE::BGSInventoryItem::IsEquipped(unsigned int)</c></summary>
    public bool IsEquipped(uint stackID) =>
        Bindings.BGSInventoryItem.IsEquipped(Handle, stackID);

    /// <summary><c>RE::BGSInventoryItem::IsQuestObject(unsigned int)</c></summary>
    public bool IsQuestObject(uint stackID) =>
        Bindings.BGSInventoryItem.IsQuestObject(Handle, stackID);

    /// <summary><c>RE::BGSInventoryItem::MergeStacks()</c></summary>
    public void MergeStacks() =>
        Bindings.BGSInventoryItem.MergeStacks(Handle);
}
