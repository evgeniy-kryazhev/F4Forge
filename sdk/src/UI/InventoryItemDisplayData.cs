namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Handles;

/// <summary>Typed view of <c>RE::InventoryItemDisplayData</c>.</summary>
public sealed class InventoryItemDisplayData : CommonLibObject
{
    internal InventoryItemDisplayData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static InventoryItemDisplayData? FromHandle(nint address) => address == 0 ? null : new InventoryItemDisplayData(address);

    /// <summary><c>RE::InventoryItemDisplayData::InventoryItemDisplayData(const RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;, const RE::InventoryUserUIInterfaceEntry&amp;)</c></summary>
    public static OwnedValue<InventoryItemDisplayData> Create(
        WorldReferenceHandle inventoryRef,
        nint entry)
    {
        ArgumentNullException.ThrowIfNull(inventoryRef);

        var result = Bindings.InventoryItemDisplayData.Create(inventoryRef.Handle, entry);
        return OwnedValue<InventoryItemDisplayData>.Create(result, static address => new InventoryItemDisplayData(address));
    }

    /// <summary><c>RE::InventoryItemDisplayData::PopulateFlashObject(Scaleform::GFx::Value &amp;)</c></summary>
    public void PopulateFlashObject(nint flashObject) =>
        Bindings.InventoryItemDisplayData.PopulateFlashObject(Handle, flashObject);
}
