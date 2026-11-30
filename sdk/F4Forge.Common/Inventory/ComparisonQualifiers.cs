namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.Forms;

/// <summary>Operations on <c>RE::ComparisonQualifiers</c>.</summary>
public static class ComparisonQualifiers
{
    /// <summary><c>RE::ComparisonQualifiers::ContainerQualifier(const RE::BSExtraData*)</c></summary>
    public static bool ContainerQualifier(BSExtraData? extraData) =>
        Bindings.ComparisonQualifiers.ContainerQualifier(extraData?.Handle ?? 0);

    /// <summary><c>RE::ComparisonQualifiers::UIQualifier(const RE::BSExtraData*)</c></summary>
    public static bool UIQualifier(BSExtraData? extraData) =>
        Bindings.ComparisonQualifiers.UIQualifier(extraData?.Handle ?? 0);
}
