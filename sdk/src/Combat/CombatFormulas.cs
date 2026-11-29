namespace F4Forge.Combat;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.Inventory;

/// <summary>Operations on <c>RE::CombatFormulas</c>.</summary>
public static class CombatFormulas
{
    /// <summary><c>RE::CombatFormulas::CalcResistedPercentage(const RE::ActorValueInfo*, float, float)</c></summary>
    public static float CalcResistedPercentage(ActorValueInfo? resistance, float damage, float resistancePoints) =>
        Bindings.CombatFormulas.CalcResistedPercentage(resistance?.Handle ?? 0, damage, resistancePoints);

    /// <summary><c>RE::CombatFormulas::CalcScopeSteadyActionPointDrain(RE::Actor*, float)</c></summary>
    public static float CalcScopeSteadyActionPointDrain(Actor? actor, float deltaSec) =>
        Bindings.CombatFormulas.CalcScopeSteadyActionPointDrain(actor?.Handle ?? 0, deltaSec);

    /// <summary><c>RE::CombatFormulas::CalcTargetedLimbDamage(RE::Actor*, const RE::BGSBodyPart*, float, RE::BSTArray&lt;RE::BSTTuple&lt;RE::TESForm *, RE::BGSTypedFormValuePair::SharedVal&gt;, RE::BSTArrayHeapAllocator&gt; *)</c></summary>
    public static float CalcTargetedLimbDamage(Actor? target, nint bodyPart, float physicalDamage, nint damageTypes) =>
        Bindings.CombatFormulas.CalcTargetedLimbDamage(target?.Handle ?? 0, bodyPart, physicalDamage, damageTypes);

    /// <summary><c>RE::CombatFormulas::GetNumCrippledAttackConditions(RE::Actor*)</c></summary>
    public static long GetNumCrippledAttackConditions(Actor? actor) =>
        Bindings.CombatFormulas.GetNumCrippledAttackConditions(actor?.Handle ?? 0);

    /// <summary><c>RE::CombatFormulas::GetWeaponDisplayAccuracy(const RE::BGSObjectInstanceT&lt;RE::TESObjectWEAP&gt; &amp;, RE::Actor*)</c></summary>
    public static float GetWeaponDisplayAccuracy(nint weapon, Actor? actor) =>
        Bindings.CombatFormulas.GetWeaponDisplayAccuracy(weapon, actor?.Handle ?? 0);

    /// <summary><c>RE::CombatFormulas::GetWeaponDisplayDamage(const RE::BGSObjectInstanceT&lt;RE::TESObjectWEAP&gt; &amp;, const RE::TESAmmo*, float)</c></summary>
    public static float GetWeaponDisplayDamage(nint weapon, TESAmmo? ammo, float condition) =>
        Bindings.CombatFormulas.GetWeaponDisplayDamage(weapon, ammo?.Handle ?? 0, condition);

    /// <summary><c>RE::CombatFormulas::GetWeaponDisplayRange(const RE::BGSObjectInstanceT&lt;RE::TESObjectWEAP&gt; &amp;)</c></summary>
    public static float GetWeaponDisplayRange(nint weapon) =>
        Bindings.CombatFormulas.GetWeaponDisplayRange(weapon);

    /// <summary><c>RE::CombatFormulas::GetWeaponDisplayRateOfFire(const RE::TESObjectWEAP&amp;, const RE::TESObjectWEAP::InstanceData *)</c></summary>
    public static float GetWeaponDisplayRateOfFire(TESObjectWEAP weapon, nint data)
    {
        ArgumentNullException.ThrowIfNull(weapon);

        return Bindings.CombatFormulas.GetWeaponDisplayRateOfFire(weapon.Handle, data);
    }
}
