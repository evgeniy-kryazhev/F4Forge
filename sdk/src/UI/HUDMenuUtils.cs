namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;

/// <summary>Operations on <c>RE::HUDMenuUtils</c>.</summary>
public static class HUDMenuUtils
{
    /// <summary><c>RE::HUDMenuUtils::GetGameplayHUDBackgroundColor()</c></summary>
    public static OwnedValue<NiColor> GetGameplayHUDBackgroundColor()
    {
        var result = Bindings.HUDMenuUtils.GetGameplayHUDBackgroundColor();
        return OwnedValue<NiColor>.Create(result, static address => new NiColor(address));
    }

    /// <summary><c>RE::HUDMenuUtils::GetGameplayHUDColor()</c></summary>
    public static OwnedValue<NiColor> GetGameplayHUDColor()
    {
        var result = Bindings.HUDMenuUtils.GetGameplayHUDColor();
        return OwnedValue<NiColor>.Create(result, static address => new NiColor(address));
    }

    /// <summary><c>RE::HUDMenuUtils::WorldPtToScreenPt3(const RE::NiPoint3&amp;)</c></summary>
    public static OwnedValue<NiPoint3> WorldPtToScreenPt3(NiPoint3 world)
    {
        ArgumentNullException.ThrowIfNull(world);

        var result = Bindings.HUDMenuUtils.WorldPtToScreenPt3Overload11660c745fc78254(world.Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::HUDMenuUtils::WorldPtToScreenPt3(const RE::NiPoint3&amp;, RE::NiPoint3&amp;)</c></summary>
    public static void WorldPtToScreenPt3(NiPoint3 world, NiPoint3 screen)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(screen);

        Bindings.HUDMenuUtils.WorldPtToScreenPt3Overload8e3fd289e30d9c4f(world.Handle, screen.Handle);
    }
}
