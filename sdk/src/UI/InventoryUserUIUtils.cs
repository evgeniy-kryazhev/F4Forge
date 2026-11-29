namespace F4Forge.UI;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::InventoryUserUIUtils</c>.</summary>
public static class InventoryUserUIUtils
{
    /// <summary><c>RE::InventoryUserUIUtils::AddItemCardInfoEntry(Scaleform::GFx::Value &amp;, Scaleform::GFx::Value &amp;, const char *, Scaleform::GFx::Value)</c></summary>
    public static void AddItemCardInfoEntry(nint array, nint entry, nint name, nint @value) =>
        Bindings.InventoryUserUIUtils.AddItemCardInfoEntryOverload2e7a642076575a64(array, entry, name, @value);

    /// <summary><c>RE::InventoryUserUIUtils::AddItemCardInfoEntry(Scaleform::GFx::Value &amp;, Scaleform::GFx::Value &amp;, const char *, Scaleform::GFx::Value, float, float, float)</c></summary>
    public static void AddItemCardInfoEntry(
        nint array,
        nint entry,
        nint name,
        nint @value,
        float difference,
        float totalValue,
        float comparisonValue) =>
        Bindings.InventoryUserUIUtils.AddItemCardInfoEntryOverloadc3e1f56ea98de718(
            array,
            entry,
            name,
            @value,
            difference,
            totalValue,
            comparisonValue);

    /// <summary><c>RE::InventoryUserUIUtils::AddItemCardInfoEntry(Scaleform::GFx::Value &amp;, const char *, Scaleform::GFx::Value)</c></summary>
    public static void AddItemCardInfoEntry(nint array, nint name, nint @value) =>
        Bindings.InventoryUserUIUtils.AddItemCardInfoEntryOverloadad3c60f7c0ad03b2(array, name, @value);
}
