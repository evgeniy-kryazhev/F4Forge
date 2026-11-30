namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSInventoryItem::SetHealthFunctor</c>.</summary>
public sealed class BGSInventoryItemSetHealthFunctor : CommonLibObject
{
    internal BGSInventoryItemSetHealthFunctor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSInventoryItemSetHealthFunctor? FromHandle(nint address) => address == 0 ? null : new BGSInventoryItemSetHealthFunctor(address);

    /// <summary><c>RE::BGSInventoryItem::SetHealthFunctor::SetHealthFunctor(float)</c></summary>
    public static OwnedValue<BGSInventoryItemSetHealthFunctor> Create(float health)
    {
        var result = Bindings.BGSInventoryItemSetHealthFunctor.Create(health);
        return OwnedValue<BGSInventoryItemSetHealthFunctor>.Create(result, static address => new BGSInventoryItemSetHealthFunctor(address));
    }

    /// <summary><c>RE::BGSInventoryItem::SetHealthFunctor::WriteDataImpl(RE::TESBoundObject&amp;, RE::BGSInventoryItem::Stack &amp;)</c></summary>
    public void WriteDataImpl(TESBoundObject arg0, BGSInventoryItemStack arg1)
    {
        ArgumentNullException.ThrowIfNull(arg0);
        ArgumentNullException.ThrowIfNull(arg1);

        Bindings.BGSInventoryItemSetHealthFunctor.WriteDataImpl(Handle, arg0.Handle, arg1.Handle);
    }
}
