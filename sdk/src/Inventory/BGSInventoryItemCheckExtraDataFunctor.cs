namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSInventoryItem::CheckExtraDataFunctor</c>.</summary>
public sealed class BGSInventoryItemCheckExtraDataFunctor : CommonLibObject
{
    internal BGSInventoryItemCheckExtraDataFunctor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSInventoryItemCheckExtraDataFunctor? FromHandle(nint address) => address == 0 ? null : new BGSInventoryItemCheckExtraDataFunctor(address);

    /// <summary><c>RE::BGSInventoryItem::CheckExtraDataFunctor::CheckExtraDataFunctor(const RE::BGSInventoryItem::Stack *)</c></summary>
    public static OwnedValue<BGSInventoryItemCheckExtraDataFunctor> Create(BGSInventoryItemStack? stack)
    {
        var result = Bindings.BGSInventoryItemCheckExtraDataFunctor.Create(stack?.Handle ?? 0);
        return OwnedValue<BGSInventoryItemCheckExtraDataFunctor>.Create(result, static address => new BGSInventoryItemCheckExtraDataFunctor(address));
    }

    /// <summary><c>RE::BGSInventoryItem::CheckExtraDataFunctor::CompareData(const RE::BGSInventoryItem::Stack &amp;)</c></summary>
    public bool CompareData(BGSInventoryItemStack arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        return Bindings.BGSInventoryItemCheckExtraDataFunctor.CompareData(Handle, arg0.Handle);
    }
}
