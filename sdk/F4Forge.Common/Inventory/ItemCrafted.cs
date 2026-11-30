namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.Workshops;
using F4Forge.World;

/// <summary>Operations on <c>RE::ItemCrafted</c>.</summary>
public static class ItemCrafted
{
    /// <summary><c>RE::ItemCrafted::NotifyOfItemCrafted(const RE::TESFurniture*, const RE::BGSConstructibleObject*)</c></summary>
    public static void NotifyOfItemCrafted(TESFurniture? workbench, BGSConstructibleObject? recipe) =>
        Bindings.ItemCrafted.NotifyOfItemCrafted(workbench?.Handle ?? 0, recipe?.Handle ?? 0);

    /// <summary><c>RE::ItemCrafted::RegisterSink(RE::BSTEventSink&lt;RE::ItemCrafted::Event&gt; *)</c></summary>
    public static void RegisterSink(nint sink) =>
        Bindings.ItemCrafted.RegisterSink(sink);

    /// <summary><c>RE::ItemCrafted::UnregisterSink(RE::BSTEventSink&lt;RE::ItemCrafted::Event&gt; *)</c></summary>
    public static void UnregisterSink(nint sink) =>
        Bindings.ItemCrafted.UnregisterSink(sink);
}
