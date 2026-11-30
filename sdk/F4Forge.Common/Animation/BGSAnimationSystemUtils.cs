namespace F4Forge.Animation;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.World;

/// <summary>Operations on <c>RE::BGSAnimationSystemUtils</c>.</summary>
public static class BGSAnimationSystemUtils
{
    /// <summary><c>RE::BGSAnimationSystemUtils::GetActiveSyncInfo(const RE::IAnimationGraphManagerHolder*, RE::BGSAnimationSystemUtils::ActiveSyncInfo &amp;)</c></summary>
    public static bool GetActiveSyncInfo(IAnimationGraphManagerHolder? graphHolder, nint infoOut) =>
        Bindings.BGSAnimationSystemUtils.GetActiveSyncInfo(graphHolder?.Handle ?? 0, infoOut);

    /// <summary><c>RE::BGSAnimationSystemUtils::InitializeActorInstant(RE::Actor&amp;, bool)</c></summary>
    public static bool InitializeActorInstant(Actor actor, bool update3D)
    {
        ArgumentNullException.ThrowIfNull(actor);

        return Bindings.BGSAnimationSystemUtils.InitializeActorInstant(actor.Handle, update3D);
    }

    /// <summary><c>RE::BGSAnimationSystemUtils::IsActiveGraphInTransition(const RE::TESObjectREFR*)</c></summary>
    public static bool IsActiveGraphInTransition(TESObjectREFR? refr) =>
        Bindings.BGSAnimationSystemUtils.IsActiveGraphInTransition(refr?.Handle ?? 0);
}
