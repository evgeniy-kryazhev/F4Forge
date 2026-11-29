namespace F4Forge.Workshops;

using F4Forge.Bridge;
using F4Forge.World;

/// <summary>Operations on <c>RE::PowerUtils</c>.</summary>
public static class PowerUtils
{
    /// <summary><c>RE::PowerUtils::ItemIsPowerConnection(const RE::TESObjectREFR*)</c></summary>
    public static bool ItemIsPowerConnection(TESObjectREFR? refr) =>
        Bindings.PowerUtils.ItemIsPowerConnection(refr?.Handle ?? 0);

    /// <summary><c>RE::PowerUtils::ItemIsPowerReceiver(const RE::TESObjectREFR*)</c></summary>
    public static bool ItemIsPowerReceiver(TESObjectREFR? refr) =>
        Bindings.PowerUtils.ItemIsPowerReceiver(refr?.Handle ?? 0);
}
