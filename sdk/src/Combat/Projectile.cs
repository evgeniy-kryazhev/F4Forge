namespace F4Forge.Combat;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Geometry;
using F4Forge.Physics;
using F4Forge.Rendering;
using F4Forge.World;

/// <summary>Typed view of <c>RE::Projectile</c>.</summary>
public sealed class Projectile : CommonLibObject
{
    internal Projectile(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static Projectile? FromHandle(nint address) => address == 0 ? null : new Projectile(address);

    /// <summary>Views the same native address as its primary TESObjectREFR base subobject.</summary>
    public TESObjectREFR AsTESObjectREFR() => ShareLifetime(new TESObjectREFR(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::Projectile::AddImpact(const RE::Projectile::ImpactCreation &amp;)</c></summary>
    public uint AddImpact(nint data) =>
        Bindings.Projectile.AddImpact(Handle, data);

    /// <summary><c>RE::Projectile::AddInitialVelocity()</c></summary>
    public void AddInitialVelocity() =>
        Bindings.Projectile.AddInitialVelocity(Handle);

    /// <summary><c>RE::Projectile::CleanUpPointersOnDisable()</c></summary>
    public void CleanUpPointersOnDisable() =>
        Bindings.Projectile.CleanUpPointersOnDisable(Handle);

    /// <summary><c>RE::Projectile::GetAllowMovement() const</c></summary>
    public bool GetAllowMovement() =>
        Bindings.Projectile.GetAllowMovement(Handle);

    /// <summary><c>RE::Projectile::GetCollisionGroup() const</c></summary>
    public uint GetCollisionGroup() =>
        Bindings.Projectile.GetCollisionGroup(Handle);

    /// <summary><c>RE::Projectile::GetCollisionShape()</c></summary>
    public HknpShape? GetCollisionShape()
    {
        var result = Bindings.Projectile.GetCollisionShape(Handle);
        return ShareLifetime(HknpShape.FromHandle(result));
    }

    /// <summary><c>RE::Projectile::GetGravity() const</c></summary>
    public float GetGravity() =>
        Bindings.Projectile.GetGravity(Handle);

    /// <summary><c>RE::Projectile::GetKillOnCollision() const</c></summary>
    public bool GetKillOnCollision() =>
        Bindings.Projectile.GetKillOnCollision(Handle);

    /// <summary><c>RE::Projectile::GetPowerSpeedMult() const</c></summary>
    public float GetPowerSpeedMult() =>
        Bindings.Projectile.GetPowerSpeedMult(Handle);

    /// <summary><c>RE::Projectile::GetStopMainSoundAfterImpact() const</c></summary>
    public bool GetStopMainSoundAfterImpact() =>
        Bindings.Projectile.GetStopMainSoundAfterImpact(Handle);

    /// <summary><c>RE::Projectile::GetWeaponSpeedMult() const</c></summary>
    public float GetWeaponSpeedMult() =>
        Bindings.Projectile.GetWeaponSpeedMult(Handle);

    /// <summary><c>RE::Projectile::Handle3DLoaded()</c></summary>
    public void Handle3DLoaded() =>
        Bindings.Projectile.Handle3DLoaded(Handle);

    /// <summary><c>RE::Projectile::HandleHits(const RE::hknpAllHitsCollector&amp;, const RE::NiPoint3&amp;, const RE::NiPoint3&amp;)</c></summary>
    public bool HandleHits(HknpAllHitsCollector collector, NiPoint3 from, NiPoint3 to)
    {
        ArgumentNullException.ThrowIfNull(collector);
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);

        return Bindings.Projectile.HandleHits(Handle, collector.Handle, from.Handle, to.Handle);
    }

    /// <summary><c>RE::Projectile::InitializeImpl()</c></summary>
    public void InitializeImpl() =>
        Bindings.Projectile.InitializeImpl(Handle);

    /// <summary><c>RE::Projectile::IsBarrierProjectile() const</c></summary>
    public bool IsBarrierProjectile() =>
        Bindings.Projectile.IsBarrierProjectile(Handle);

    /// <summary><c>RE::Projectile::IsBeamProjectile() const</c></summary>
    public bool IsBeamProjectile() =>
        Bindings.Projectile.IsBeamProjectile(Handle);

    /// <summary><c>RE::Projectile::IsFlameProjectile() const</c></summary>
    public bool IsFlameProjectile() =>
        Bindings.Projectile.IsFlameProjectile(Handle);

    /// <summary><c>RE::Projectile::IsFogProjectile() const</c></summary>
    public bool IsFogProjectile() =>
        Bindings.Projectile.IsFogProjectile(Handle);

    /// <summary><c>RE::Projectile::IsGrenadeProjectile() const</c></summary>
    public bool IsGrenadeProjectile() =>
        Bindings.Projectile.IsGrenadeProjectile(Handle);

    /// <summary><c>RE::Projectile::IsMine() const</c></summary>
    public bool IsMine() =>
        Bindings.Projectile.IsMine(Handle);

    /// <summary><c>RE::Projectile::IsMissileProjectile() const</c></summary>
    public bool IsMissileProjectile() =>
        Bindings.Projectile.IsMissileProjectile(Handle);

    /// <summary><c>RE::Projectile::IsPermanent()</c></summary>
    public bool IsPermanent() =>
        Bindings.Projectile.IsPermanent(Handle);

    /// <summary><c>RE::Projectile::OnEnterTrigger()</c></summary>
    public void OnEnterTrigger() =>
        Bindings.Projectile.OnEnterTrigger(Handle);

    /// <summary><c>RE::Projectile::OnKill()</c></summary>
    public void OnKill() =>
        Bindings.Projectile.OnKill(Handle);

    /// <summary><c>RE::Projectile::PostLoad3D(RE::NiAVObject*)</c></summary>
    public void PostLoad3D(NiAVObject? obj3D) =>
        Bindings.Projectile.PostLoad3D(Handle, obj3D?.Handle ?? 0);

    /// <summary><c>RE::Projectile::Process3D()</c></summary>
    public void Process3D() =>
        Bindings.Projectile.Process3D(Handle);

    /// <summary><c>RE::Projectile::ProcessImpacts()</c></summary>
    public bool ProcessImpacts() =>
        Bindings.Projectile.ProcessImpacts(Handle);

    /// <summary><c>RE::Projectile::Relaunch()</c></summary>
    public void Relaunch() =>
        Bindings.Projectile.Relaunch(Handle);

    /// <summary><c>RE::Projectile::ReportHavokDeactivation()</c></summary>
    public void ReportHavokDeactivation() =>
        Bindings.Projectile.ReportHavokDeactivation(Handle);

    /// <summary><c>RE::Projectile::RunTargetPick()</c></summary>
    public bool RunTargetPick() =>
        Bindings.Projectile.RunTargetPick(Handle);

    /// <summary><c>RE::Projectile::ShouldBeLimited() const</c></summary>
    public bool ShouldBeLimited() =>
        Bindings.Projectile.ShouldBeLimited(Handle);

    /// <summary><c>RE::Projectile::ShouldUseDesiredTarget()</c></summary>
    public bool ShouldUseDesiredTarget() =>
        Bindings.Projectile.ShouldUseDesiredTarget(Handle);

    /// <summary><c>RE::Projectile::TargetsWholeBody() const</c></summary>
    public bool TargetsWholeBody() =>
        Bindings.Projectile.TargetsWholeBody(Handle);

    /// <summary><c>RE::Projectile::TurnOff(RE::Actor*, bool)</c></summary>
    public bool TurnOff(Actor? actionActor, bool silent) =>
        Bindings.Projectile.TurnOff(Handle, actionActor?.Handle ?? 0, silent);

    /// <summary><c>RE::Projectile::Update3D(RE::CELLJobs::AnimatedRefJobData *)</c></summary>
    public void Update3D(nint data) =>
        Bindings.Projectile.Update3D(Handle, data);

    /// <summary><c>RE::Projectile::UpdateImpl(float)</c></summary>
    public void UpdateImpl(float delta) =>
        Bindings.Projectile.UpdateImpl(Handle, delta);
}
