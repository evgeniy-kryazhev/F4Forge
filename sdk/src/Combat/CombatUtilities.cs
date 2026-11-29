namespace F4Forge.Combat;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.Geometry;
using F4Forge.Physics;

/// <summary>Operations on <c>RE::CombatUtilities</c>.</summary>
public static class CombatUtilities
{
    /// <summary><c>RE::CombatUtilities::CalculateProjectileLOS(RE::Actor*, RE::BGSProjectile*, RE::bhkPickData&amp;)</c></summary>
    public static bool CalculateProjectileLOS(Actor? actor, BGSProjectile? projectile, BhkPickData pickData)
    {
        ArgumentNullException.ThrowIfNull(pickData);

        return Bindings.CombatUtilities.CalculateProjectileLOSOverloada3e5ddae6d883825(
            actor?.Handle ?? 0,
            projectile?.Handle ?? 0,
            pickData.Handle);
    }

    /// <summary><c>RE::CombatUtilities::CalculateProjectileLOS(RE::Actor*, RE::BGSProjectile*, float, const RE::NiPoint3&amp;, const RE::NiPoint3&amp;, RE::NiPoint3*, RE::TESObjectREFR **, float *)</c></summary>
    public static bool CalculateProjectileLOS(
        Actor? actor,
        BGSProjectile? projectile,
        float projectileSpeed,
        NiPoint3 launchPos,
        NiPoint3 targetPos,
        NiPoint3? hitPos,
        nint collidee,
        nint distanceFraction)
    {
        ArgumentNullException.ThrowIfNull(launchPos);
        ArgumentNullException.ThrowIfNull(targetPos);

        return Bindings.CombatUtilities.CalculateProjectileLOSOverload1e2bed0bfd9b0d26(
            actor?.Handle ?? 0,
            projectile?.Handle ?? 0,
            projectileSpeed,
            launchPos.Handle,
            targetPos.Handle,
            hitPos?.Handle ?? 0,
            collidee,
            distanceFraction);
    }

    /// <summary><c>RE::CombatUtilities::CalculateProjectileTrajectory(const RE::NiPoint3&amp;, const RE::NiPoint3&amp;, float, const RE::NiPoint3&amp;, float, RE::NiPoint3&amp;)</c></summary>
    public static bool CalculateProjectileTrajectory(
        NiPoint3 projectilePos,
        NiPoint3 projectileVelocity,
        float projectileGravity,
        NiPoint3 targetPos,
        float heading,
        NiPoint3 trajectoryPos)
    {
        ArgumentNullException.ThrowIfNull(projectilePos);
        ArgumentNullException.ThrowIfNull(projectileVelocity);
        ArgumentNullException.ThrowIfNull(targetPos);
        ArgumentNullException.ThrowIfNull(trajectoryPos);

        return Bindings.CombatUtilities.CalculateProjectileTrajectory(
            projectilePos.Handle,
            projectileVelocity.Handle,
            projectileGravity,
            targetPos.Handle,
            heading,
            trajectoryPos.Handle);
    }

    /// <summary><c>RE::CombatUtilities::GetWorldGravity()</c></summary>
    public static float GetWorldGravity() =>
        Bindings.CombatUtilities.GetWorldGravity();

    /// <summary><c>RE::CombatUtilities::IsActorUsingMelee(RE::Actor*)</c></summary>
    public static bool IsActorUsingMelee(Actor? actor) =>
        Bindings.CombatUtilities.IsActorUsingMelee(actor?.Handle ?? 0);

    /// <summary><c>RE::CombatUtilities::IsActorUsingUnarmed(RE::Actor*)</c></summary>
    public static bool IsActorUsingUnarmed(Actor? actor) =>
        Bindings.CombatUtilities.IsActorUsingUnarmed(actor?.Handle ?? 0);
}
