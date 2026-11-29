namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.Inventory;

/// <summary>Operations on <c>RE::PipboyInventoryUtils</c>.</summary>
public static class PipboyInventoryUtils
{
    /// <summary><c>RE::PipboyInventoryUtils::DoSlotsOverlap(const RE::TESObjectARMO*, const RE::TESObjectARMO*)</c></summary>
    public static bool DoSlotsOverlap(TESObjectARMO? armor1, TESObjectARMO? armor2) =>
        Bindings.PipboyInventoryUtils.DoSlotsOverlap(armor1?.Handle ?? 0, armor2?.Handle ?? 0);

    /// <summary><c>RE::PipboyInventoryUtils::FillDamageTypeInfo(const RE::BGSInventoryItem&amp;, const RE::BGSInventoryItem::Stack *, RE::BSTArray&lt;RE::BSTTuple&lt;unsigned int, float&gt;, RE::BSScrapArrayAllocator&gt; &amp;)</c></summary>
    public static void FillDamageTypeInfo(BGSInventoryItem item, BGSInventoryItemStack? stack, nint damageValuesPerType)
    {
        ArgumentNullException.ThrowIfNull(item);

        Bindings.PipboyInventoryUtils.FillDamageTypeInfo(item.Handle, stack?.Handle ?? 0, damageValuesPerType);
    }

    /// <summary><c>RE::PipboyInventoryUtils::FillResistTypeInfo(const RE::BGSInventoryItem&amp;, const RE::BGSInventoryItem::Stack *, RE::BSTArray&lt;RE::BSTTuple&lt;unsigned int, float&gt;, RE::BSScrapArrayAllocator&gt; &amp;, float)</c></summary>
    public static void FillResistTypeInfo(
        BGSInventoryItem item,
        BGSInventoryItemStack? stack,
        nint resistValuesPerType,
        float scale)
    {
        ArgumentNullException.ThrowIfNull(item);

        Bindings.PipboyInventoryUtils.FillResistTypeInfo(item.Handle, stack?.Handle ?? 0, resistValuesPerType, scale);
    }
}
