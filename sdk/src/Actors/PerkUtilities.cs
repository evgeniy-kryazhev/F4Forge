namespace F4Forge.Actors;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::PerkUtilities</c>.</summary>
public static class PerkUtilities
{
    /// <summary><c>RE::PerkUtilities::RemoveGrenadeTrajectory()</c></summary>
    public static void RemoveGrenadeTrajectory() =>
        Bindings.PerkUtilities.RemoveGrenadeTrajectory();
}
