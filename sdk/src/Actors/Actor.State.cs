namespace F4Forge.Actors;

using F4Forge.Bridge;

public sealed partial record Actor
{
    /// <inheritdoc cref="Bindings.Actor.CalculateCachedOwnerIsNPC"/>
    public bool CalculateCachedOwnerIsNPC() =>
        Bindings.Actor.CalculateCachedOwnerIsNPC(Handle);

    /// <inheritdoc cref="Bindings.Actor.CalculateCachedOwnerIsUndead"/>
    public bool CalculateCachedOwnerIsUndead() =>
        Bindings.Actor.CalculateCachedOwnerIsUndead(Handle);

    /// <inheritdoc cref="Bindings.Actor.CanUseIdle"/>
    /// <remarks>Native arguments: idle — RE::TESIdleForm*. Addresses are borrowed for the call.</remarks>
    public bool CanUseIdle(nint idle) =>
        Bindings.Actor.CanUseIdle(Handle, idle);

    /// <inheritdoc cref="Bindings.Actor.Get3DUpdateFlag"/>
    public bool Get3DUpdateFlag(ActorModelFlags flag) =>
        Bindings.Actor.Get3DUpdateFlag(Handle, (int)flag);

    /// <inheritdoc cref="Bindings.Actor.GetAcrobatics"/>
    public float Acrobatics =>
        Bindings.Actor.GetAcrobatics(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetAlpha"/>
    public float Alpha =>
        Bindings.Actor.GetAlpha(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetAnimationCanBeInterpolated"/>
    public bool AnimationCanBeInterpolated =>
        Bindings.Actor.GetAnimationCanBeInterpolated(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetBodyPartData"/>
    public nint BodyPartDataAddress =>
        Bindings.Actor.GetBodyPartData(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetGhost"/>
    public bool IsGhost =>
        Bindings.Actor.GetGhost(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetLevel"/>
    public short Level =>
        Bindings.Actor.GetLevel(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetMobilityCrippled"/>
    public byte MobilityCrippled =>
        Bindings.Actor.GetMobilityCrippled(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetNPC"/>
    public nint BaseNpcAddress =>
        Bindings.Actor.GetNPC(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetSex"/>
    public ActorSex Sex =>
        (ActorSex)Bindings.Actor.GetSex(Handle);

    /// <inheritdoc cref="Bindings.Actor.HandleDefaultAnimationSwitch"/>
    public void HandleDefaultAnimationSwitch() =>
        Bindings.Actor.HandleDefaultAnimationSwitch(Handle);

    /// <inheritdoc cref="Bindings.Actor.InitiateFlee"/>
    /// <remarks>Native arguments: fleeRef — RE::TESObjectREFR*; cell — RE::TESObjectCELL*; reference — RE::TESObjectREFR*. Addresses are borrowed for the call.</remarks>
    public void InitiateFlee(nint fleeRef, bool runonce, bool knows, bool combatMode, nint cell, nint reference, float fleeFromDist, float fleeToDist) =>
        Bindings.Actor.InitiateFlee(Handle, fleeRef, runonce, knows, combatMode, cell, reference, fleeFromDist, fleeToDist);

    /// <inheritdoc cref="Bindings.Actor.IsCrippled"/>
    public bool IsCrippled =>
        Bindings.Actor.IsCrippled(Handle);

    /// <inheritdoc cref="Bindings.Actor.IsQuadruped"/>
    public bool IsQuadruped =>
        Bindings.Actor.IsQuadruped(Handle);

    /// <inheritdoc cref="Bindings.Actor.IsVisible"/>
    public bool IsVisible =>
        Bindings.Actor.IsVisible(Handle);

    /// <inheritdoc cref="Bindings.Actor.PrecacheData"/>
    public void PrecacheData() =>
        Bindings.Actor.PrecacheData(Handle);

    /// <inheritdoc cref="Bindings.Actor.Reset3D"/>
    public void Reset3D(bool reloadAll, uint additionalFlags, bool queueReset, uint excludeFlags) =>
        Bindings.Actor.Reset3D(Handle, reloadAll, additionalFlags, queueReset, excludeFlags);

    /// <inheritdoc cref="Bindings.Actor.SetAlpha"/>
    public void SetAlpha(float newAlpha) =>
        Bindings.Actor.SetAlpha(Handle, newAlpha);

    /// <inheritdoc cref="Bindings.Actor.SetRefraction"/>
    public void SetRefraction(bool enable, float refractionPower) =>
        Bindings.Actor.SetRefraction(Handle, enable, refractionPower);

    /// <inheritdoc cref="Bindings.Actor.ShouldDoCharacterUpdate"/>
    public bool ShouldDoCharacterUpdate() =>
        Bindings.Actor.ShouldDoCharacterUpdate(Handle);

    /// <inheritdoc cref="Bindings.Actor.ShouldPivotToFaceCamera"/>
    public bool ShouldPivotToFaceCamera() =>
        Bindings.Actor.ShouldPivotToFaceCamera(Handle);

    /// <inheritdoc cref="Bindings.Actor.Update"/>
    public void Update(float delta) =>
        Bindings.Actor.Update(Handle, delta);

    /// <inheritdoc cref="Bindings.Actor.UpdateAlpha"/>
    public void UpdateAlpha() =>
        Bindings.Actor.UpdateAlpha(Handle);

    /// <inheritdoc cref="Bindings.Actor.UpdateFadeSettings"/>
    /// <remarks>Native arguments: charController — RE::bhkCharacterController*. Addresses are borrowed for the call.</remarks>
    public void UpdateFadeSettings(nint charController) =>
        Bindings.Actor.UpdateFadeSettings(Handle, charController);

    /// <inheritdoc cref="Bindings.Actor.UpdateNoAI"/>
    public void UpdateNoAI(float delta) =>
        Bindings.Actor.UpdateNoAI(Handle, delta);

    /// <inheritdoc cref="Bindings.Actor.UpdateNonRenderSafe"/>
    public void UpdateNonRenderSafe(float delta) =>
        Bindings.Actor.UpdateNonRenderSafe(Handle, delta);
}
