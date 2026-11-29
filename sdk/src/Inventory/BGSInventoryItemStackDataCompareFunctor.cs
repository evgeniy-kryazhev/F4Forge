namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSInventoryItem::StackDataCompareFunctor</c>.</summary>
public sealed class BGSInventoryItemStackDataCompareFunctor : CommonLibObject
{
    internal BGSInventoryItemStackDataCompareFunctor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSInventoryItemStackDataCompareFunctor? FromHandle(nint address) => address == 0 ? null : new BGSInventoryItemStackDataCompareFunctor(address);

    /// <summary><c>RE::BGSInventoryItem::StackDataCompareFunctor::CompareData(const RE::BGSInventoryItem::Stack &amp;)</c></summary>
    public bool CompareData(BGSInventoryItemStack stack)
    {
        ArgumentNullException.ThrowIfNull(stack);

        return Bindings.BGSInventoryItemStackDataCompareFunctor.CompareData(Handle, stack.Handle);
    }

    /// <summary><c>RE::BGSInventoryItem::StackDataCompareFunctor::UseDefaultStackIfNoMatch() const</c></summary>
    public bool UseDefaultStackIfNoMatch() =>
        Bindings.BGSInventoryItemStackDataCompareFunctor.UseDefaultStackIfNoMatch(Handle);
}
