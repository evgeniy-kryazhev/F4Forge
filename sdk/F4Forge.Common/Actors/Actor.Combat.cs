namespace F4Forge.Actors;

using F4Forge.Bridge;

public sealed partial record Actor
{
    /// <inheritdoc cref="Bindings.Actor.CalculateDetectionFormula"/>
    /// <remarks>Native arguments: detectionData — RE::DetectionData*. Addresses are borrowed for the call.</remarks>
    public void CalculateDetectionFormula(Actor? target, nint detectionData) =>
        Bindings.Actor.CalculateDetectionFormula(Handle, target?.Handle ?? 0, detectionData);

    /// <inheritdoc cref="Bindings.Actor.ClearAttackStates"/>
    public void ClearAttackStates() =>
        Bindings.Actor.ClearAttackStates(Handle);

    /// <inheritdoc cref="Bindings.Actor.DoHitMe"/>
    /// <remarks>Native arguments: data — const RE::HitData*. Addresses are borrowed for the call.</remarks>
    public void DoHitMe(nint data) =>
        Bindings.Actor.DoHitMe(Handle, data);

    /// <inheritdoc cref="Bindings.Actor.ExitCover"/>
    public void ExitCover() =>
        Bindings.Actor.ExitCover(Handle);

    /// <inheritdoc cref="Bindings.Actor.ForceDetect"/>
    public void ForceDetect(Actor? target, bool forceLOS, float time) =>
        Bindings.Actor.ForceDetect(Handle, target?.Handle ?? 0, forceLOS, time);

    /// <inheritdoc cref="Bindings.Actor.GetCombatGroup"/>
    public nint CombatGroupAddress =>
        Bindings.Actor.GetCombatGroup(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetCombatStyle"/>
    public nint CombatStyleAddress =>
        Bindings.Actor.GetCombatStyle(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetHostileToActor"/>
    public bool GetHostileToActor(Actor? actor) =>
        Bindings.Actor.GetHostileToActor(Handle, actor?.Handle ?? 0);

    /// <inheritdoc cref="Bindings.Actor.GetPowerAttackPercent"/>
    public byte GetPowerAttackPercent(int attackType) =>
        Bindings.Actor.GetPowerAttackPercent(Handle, attackType);

    /// <inheritdoc cref="Bindings.Actor.GetUsesAttackPercents"/>
    public bool UsesAttackPercents =>
        Bindings.Actor.GetUsesAttackPercents(Handle);

    /// <inheritdoc cref="Bindings.Actor.HandleHealthDamage"/>
    public void HandleHealthDamage(Actor? attacker, float damage) =>
        Bindings.Actor.HandleHealthDamage(Handle, attacker?.Handle ?? 0, damage);

    /// <inheritdoc cref="Bindings.Actor.HasBeenAttacked"/>
    public bool HasBeenAttacked() =>
        Bindings.Actor.HasBeenAttacked(Handle);

    /// <inheritdoc cref="Bindings.Actor.IsInCombat"/>
    public bool IsInCombat =>
        Bindings.Actor.IsInCombat(Handle);

    /// <inheritdoc cref="Bindings.Actor.IsPowerAttackCoolingDown"/>
    public bool IsPowerAttackCoolingDown =>
        Bindings.Actor.IsPowerAttackCoolingDown(Handle);

    /// <inheritdoc cref="Bindings.Actor.KillDying"/>
    public void KillDying() =>
        Bindings.Actor.KillDying(Handle);

    /// <inheritdoc cref="Bindings.Actor.KillImpl"/>
    public void Kill(Actor? attacker, float damage, bool sendEvent, bool ragdollInstant) =>
        Bindings.Actor.KillImpl(Handle, attacker?.Handle ?? 0, damage, sendEvent, ragdollInstant);

    /// <inheritdoc cref="Bindings.Actor.Resurrect"/>
    public void Resurrect(bool resetInventory, bool attach3D) =>
        Bindings.Actor.Resurrect(Handle, resetInventory, attach3D);

    /// <inheritdoc cref="Bindings.Actor.SetBeenAttacked"/>
    public void SetBeenAttacked(bool flag) =>
        Bindings.Actor.SetBeenAttacked(Handle, flag);

    /// <inheritdoc cref="Bindings.Actor.SetCombatGroup"/>
    /// <remarks>Native arguments: group — RE::CombatGroup*. Addresses are borrowed for the call.</remarks>
    public void SetCombatGroup(nint group) =>
        Bindings.Actor.SetCombatGroup(Handle, group);

    /// <inheritdoc cref="Bindings.Actor.SetGunState"/>
    public void SetGunState(GunState gunState, bool val = true) =>
        Bindings.Actor.SetGunState(Handle, (int)gunState, val);

    /// <inheritdoc cref="Bindings.Actor.SetLifeState"/>
    public void SetLifeState(ActorLifeState lifeState) =>
        Bindings.Actor.SetLifeState(Handle, (int)lifeState);

    /// <inheritdoc cref="Bindings.Actor.StartPowerAttackCoolDown"/>
    public void StartPowerAttackCoolDown() =>
        Bindings.Actor.StartPowerAttackCoolDown(Handle);

    /// <inheritdoc cref="Bindings.Actor.StopCombat"/>
    public void StopCombat() =>
        Bindings.Actor.StopCombat(Handle);

    /// <inheritdoc cref="Bindings.Actor.UpdateCombat"/>
    public void UpdateCombat() =>
        Bindings.Actor.UpdateCombat(Handle);

    /// <inheritdoc cref="Bindings.Actor.UpdateCombatControllerSettings"/>
    public void UpdateCombatControllerSettings() =>
        Bindings.Actor.UpdateCombatControllerSettings(Handle);
}
