namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSInventoryItem::Stack</c>.</summary>
public sealed class BGSInventoryItemStack : CommonLibObject
{
    internal BGSInventoryItemStack(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSInventoryItemStack? FromHandle(nint address) => address == 0 ? null : new BGSInventoryItemStack(address);

    /// <summary><c>RE::BGSInventoryItem::Stack::GetCount() const</c></summary>
    public uint GetCount() =>
        Bindings.BGSInventoryItemStack.GetCount(Handle);

    /// <summary><c>RE::BGSInventoryItem::Stack::IsEquipped() const</c></summary>
    public bool IsEquipped() =>
        Bindings.BGSInventoryItemStack.IsEquipped(Handle);
}
