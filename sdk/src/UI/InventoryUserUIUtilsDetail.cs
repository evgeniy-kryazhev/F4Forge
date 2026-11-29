namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.Strings;

/// <summary>Operations on <c>RE::InventoryUserUIUtils::detail</c>.</summary>
public static class InventoryUserUIUtilsDetail
{
    /// <summary><c>RE::InventoryUserUIUtils::detail::AddItemCardInfoEntry(Scaleform::GFx::Value &amp;, Scaleform::GFx::Value &amp;, const RE::detail::BSFixedString&lt;char, true&gt; &amp;, Scaleform::GFx::Value &amp;, float, float, float)</c></summary>
    public static void AddItemCardInfoEntry(
        nint array,
        nint newEntry,
        DetailBSFixedStringOfCharAndTrue textID,
        nint @value,
        float difference,
        float totalDamage,
        float compareDamage)
    {
        ArgumentNullException.ThrowIfNull(textID);

        Bindings.InventoryUserUIUtilsDetail.AddItemCardInfoEntry(
            array,
            newEntry,
            textID.Handle,
            @value,
            difference,
            totalDamage,
            compareDamage);
    }
}
