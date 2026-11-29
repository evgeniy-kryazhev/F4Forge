namespace F4Forge.Actors;

using F4Forge.AI;
using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ActorState</c>.</summary>
public sealed class ActorState : CommonLibObject
{
    internal ActorState(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ActorState? FromHandle(nint address) => address == 0 ? null : new ActorState(address);

    /// <summary>Views the same native address as its primary IMovementState base subobject.</summary>
    public IMovementState AsIMovementState() => ShareLifetime(new IMovementState(Handle));

    /// <summary><c>RE::ActorState::DoGetSitSleepState() const</c></summary>
    public int DoGetSitSleepState() =>
        Bindings.ActorState.DoGetSitSleepState(Handle);

    /// <summary><c>RE::ActorState::DoSetSitSleepState(RE::SIT_SLEEP_STATE)</c></summary>
    public bool DoSetSitSleepState(int state) =>
        Bindings.ActorState.DoSetSitSleepState(Handle, state);

    /// <summary><c>RE::ActorState::GetWeaponMagicDrawn() const</c></summary>
    public bool GetWeaponMagicDrawn() =>
        Bindings.ActorState.GetWeaponMagicDrawn(Handle);

    /// <summary><c>RE::ActorState::IsSwimming() const</c></summary>
    public bool IsSwimming() =>
        Bindings.ActorState.IsSwimming(Handle);

    /// <summary><c>RE::ActorState::SetInIronSightsImpl(bool)</c></summary>
    public bool SetInIronSightsImpl(bool sighted) =>
        Bindings.ActorState.SetInIronSightsImpl(Handle, sighted);

    /// <summary><c>RE::ActorState::SetReloadingImpl(bool)</c></summary>
    public void SetReloadingImpl(bool reloading) =>
        Bindings.ActorState.SetReloadingImpl(Handle, reloading);

    /// <summary><c>RE::ActorState::SetWeaponMagicDrawn(bool)</c></summary>
    public bool SetWeaponMagicDrawn(bool drawn) =>
        Bindings.ActorState.SetWeaponMagicDrawn(Handle, drawn);

    /// <summary><c>RE::ActorState::SetWeaponState(RE::WEAPON_STATE)</c></summary>
    public bool SetWeaponState(int state) =>
        Bindings.ActorState.SetWeaponState(Handle, state);
}
