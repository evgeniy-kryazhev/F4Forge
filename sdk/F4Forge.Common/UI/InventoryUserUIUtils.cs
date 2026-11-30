namespace F4Forge.UI;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::InventoryUserUIUtils</c>.</summary>
public static class InventoryUserUIUtils
{
    /// <summary><c>RE::InventoryUserUIUtils::AddItemCardInfoEntry(Scaleform::GFx::Value &amp;, Scaleform::GFx::Value &amp;, const char *, Scaleform::GFx::Value)</c></summary>
    public static void AddItemCardInfoEntry(nint array, nint entry, nint name, nint @value) =>
        Bindings.InventoryUserUIUtils.AddItemCardInfoEntryOverloadc1c91141ade3819e(array, entry, name, @value);

    /// <summary><c>RE::InventoryUserUIUtils::AddItemCardInfoEntry(Scaleform::GFx::Value &amp;, Scaleform::GFx::Value &amp;, const char *, Scaleform::GFx::Value, float, float, float)</c></summary>
    public static void AddItemCardInfoEntry(
        nint array,
        nint entry,
        nint name,
        nint @value,
        float difference,
        float totalValue,
        float comparisonValue) =>
        Bindings.InventoryUserUIUtils.AddItemCardInfoEntryOverload38334c0dd457d0be(
            array,
            entry,
            name,
            @value,
            difference,
            totalValue,
            comparisonValue);

    /// <summary><c>RE::InventoryUserUIUtils::AddItemCardInfoEntry(Scaleform::GFx::Value &amp;, const char *, Scaleform::GFx::Value)</c></summary>
    public static void AddItemCardInfoEntry(nint array, nint name, nint @value) =>
        Bindings.InventoryUserUIUtils.AddItemCardInfoEntryOverload70a9b174db8cf55c(array, name, @value);
}
