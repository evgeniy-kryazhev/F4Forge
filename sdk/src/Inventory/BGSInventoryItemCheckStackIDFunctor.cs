namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSInventoryItem::CheckStackIDFunctor</c>.</summary>
public sealed class BGSInventoryItemCheckStackIDFunctor : CommonLibObject
{
    internal BGSInventoryItemCheckStackIDFunctor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSInventoryItemCheckStackIDFunctor? FromHandle(nint address) => address == 0 ? null : new BGSInventoryItemCheckStackIDFunctor(address);

    /// <summary><c>RE::BGSInventoryItem::CheckStackIDFunctor::CheckStackIDFunctor(unsigned int)</c></summary>
    public static OwnedValue<BGSInventoryItemCheckStackIDFunctor> Create(uint targetIndex)
    {
        var result = Bindings.BGSInventoryItemCheckStackIDFunctor.Create(targetIndex);
        return OwnedValue<BGSInventoryItemCheckStackIDFunctor>.Create(result, static address => new BGSInventoryItemCheckStackIDFunctor(address));
    }

    /// <summary><c>RE::BGSInventoryItem::CheckStackIDFunctor::CompareData(const RE::BGSInventoryItem::Stack &amp;)</c></summary>
    public bool CompareData(BGSInventoryItemStack arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        return Bindings.BGSInventoryItemCheckStackIDFunctor.CompareData(Handle, arg0.Handle);
    }
}
