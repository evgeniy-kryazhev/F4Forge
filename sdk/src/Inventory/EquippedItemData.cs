namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::EquippedItemData</c>.</summary>
public sealed class EquippedItemData : CommonLibObject
{
    internal EquippedItemData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static EquippedItemData? FromHandle(nint address) => address == 0 ? null : new EquippedItemData(address);

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::EquippedItemData::GetObjectType() const</c></summary>
    public uint GetObjectType() =>
        Bindings.EquippedItemData.GetObjectType(Handle);

    /// <summary><c>RE::EquippedItemData::LoadGame(RE::BGSLoadFormBuffer*, const RE::EquippedItem&amp;)</c></summary>
    public void LoadGame(nint loadGameBuffer, nint equippedItem) =>
        Bindings.EquippedItemData.LoadGame(Handle, loadGameBuffer, equippedItem);

    /// <summary><c>RE::EquippedItemData::SaveGame(RE::BGSSaveFormBuffer*, const RE::EquippedItem&amp;) const</c></summary>
    public void SaveGame(nint saveGameBuffer, nint equippedItem) =>
        Bindings.EquippedItemData.SaveGame(Handle, saveGameBuffer, equippedItem);
}
