namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSInventoryItem::StackDataWriteFunctor</c>.</summary>
public sealed class BGSInventoryItemStackDataWriteFunctor : CommonLibObject
{
    internal BGSInventoryItemStackDataWriteFunctor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSInventoryItemStackDataWriteFunctor? FromHandle(nint address) => address == 0 ? null : new BGSInventoryItemStackDataWriteFunctor(address);

    /// <summary><c>RE::BGSInventoryItem::StackDataWriteFunctor::WriteDataImpl(RE::TESBoundObject&amp;, RE::BGSInventoryItem::Stack &amp;)</c></summary>
    public void WriteDataImpl(TESBoundObject baseObj, BGSInventoryItemStack stack)
    {
        ArgumentNullException.ThrowIfNull(baseObj);
        ArgumentNullException.ThrowIfNull(stack);

        Bindings.BGSInventoryItemStackDataWriteFunctor.WriteDataImpl(Handle, baseObj.Handle, stack.Handle);
    }
}
