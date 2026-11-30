namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Operations on <c>RE::UIUtils</c>.</summary>
public static class UIUtils
{
    /// <summary><c>RE::UIUtils::GetComparisonItems(const RE::TESBoundObject*, RE::BSTArray&lt;RE::BSTTuple&lt;const RE::BGSInventoryItem *, unsigned int&gt;, RE::BSScrapArrayAllocator&gt; &amp;)</c></summary>
    public static void GetComparisonItems(TESBoundObject? @object, nint comparisonItems) =>
        Bindings.UIUtils.GetComparisonItems(@object?.Handle ?? 0, comparisonItems);

    /// <summary><c>RE::UIUtils::HasRequiredInventoryForCraftingMenu(RE::TESObjectREFR*)</c></summary>
    public static bool HasRequiredInventoryForCraftingMenu(TESObjectREFR? furniture) =>
        Bindings.UIUtils.HasRequiredInventoryForCraftingMenu(furniture?.Handle ?? 0);

    /// <summary><c>RE::UIUtils::PlayMenuSound(const char *)</c></summary>
    public static void PlayMenuSound(nint soundName) =>
        Bindings.UIUtils.PlayMenuSound(soundName);

    /// <summary><c>RE::UIUtils::PlayPipboySound(const char *)</c></summary>
    public static void PlayPipboySound(nint soundName) =>
        Bindings.UIUtils.PlayPipboySound(soundName);

    /// <summary><c>RE::UIUtils::ShowCraftingMenu(RE::TESObjectREFR*)</c></summary>
    public static void ShowCraftingMenu(TESObjectREFR? furniture) =>
        Bindings.UIUtils.ShowCraftingMenu(furniture?.Handle ?? 0);

    /// <summary><c>RE::UIUtils::UpdateGamepadDependentButtonCodes(bool)</c></summary>
    public static void UpdateGamepadDependentButtonCodes(bool usingGamepad) =>
        Bindings.UIUtils.UpdateGamepadDependentButtonCodes(usingGamepad);
}
