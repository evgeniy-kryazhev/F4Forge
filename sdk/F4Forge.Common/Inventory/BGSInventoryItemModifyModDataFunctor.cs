namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSInventoryItem::ModifyModDataFunctor</c>.</summary>
public sealed class BGSInventoryItemModifyModDataFunctor : CommonLibObject
{
    internal BGSInventoryItemModifyModDataFunctor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSInventoryItemModifyModDataFunctor? FromHandle(nint address) => address == 0 ? null : new BGSInventoryItemModifyModDataFunctor(address);

    /// <summary><c>RE::BGSInventoryItem::ModifyModDataFunctor::ModifyModDataFunctor(RE::BGSMod::Attachment::Mod *, signed char, bool, bool *)</c></summary>
    public static OwnedValue<BGSInventoryItemModifyModDataFunctor> Create(
        BGSModAttachmentMod? mod,
        sbyte slotIndex,
        bool attach,
        nint success)
    {
        var result = Bindings.BGSInventoryItemModifyModDataFunctor.Create(mod?.Handle ?? 0, slotIndex, attach, success);
        return OwnedValue<BGSInventoryItemModifyModDataFunctor>.Create(result, static address => new BGSInventoryItemModifyModDataFunctor(address));
    }

    /// <summary><c>RE::BGSInventoryItem::ModifyModDataFunctor::WriteDataImpl(RE::TESBoundObject&amp;, RE::BGSInventoryItem::Stack &amp;)</c></summary>
    public void WriteDataImpl(TESBoundObject arg0, BGSInventoryItemStack arg1)
    {
        ArgumentNullException.ThrowIfNull(arg0);
        ArgumentNullException.ThrowIfNull(arg1);

        Bindings.BGSInventoryItemModifyModDataFunctor.WriteDataImpl(Handle, arg0.Handle, arg1.Handle);
    }
}
