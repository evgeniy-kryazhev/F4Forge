namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::ApplyChangesFunctor</c>.</summary>
public sealed class ApplyChangesFunctor : CommonLibObject
{
    internal ApplyChangesFunctor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ApplyChangesFunctor? FromHandle(nint address) => address == 0 ? null : new ApplyChangesFunctor(address);

    /// <summary><c>RE::ApplyChangesFunctor::WriteDataImpl(RE::TESBoundObject&amp;, RE::BGSInventoryItem::Stack &amp;)</c></summary>
    public void WriteDataImpl(TESBoundObject baseObj, BGSInventoryItemStack stack)
    {
        ArgumentNullException.ThrowIfNull(baseObj);
        ArgumentNullException.ThrowIfNull(stack);

        Bindings.ApplyChangesFunctor.WriteDataImpl(Handle, baseObj.Handle, stack.Handle);
    }
}
