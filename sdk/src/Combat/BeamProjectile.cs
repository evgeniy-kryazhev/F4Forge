namespace F4Forge.Combat;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Typed view of <c>RE::BeamProjectile</c>.</summary>
public sealed class BeamProjectile : CommonLibObject, IGameForm<BeamProjectile>
{
    internal BeamProjectile(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BeamProjectile? FromHandle(nint address) => address == 0 ? null : new BeamProjectile(address);

    /// <summary>Views the same native address as its primary Projectile base subobject.</summary>
    public Projectile AsProjectile() => ShareLifetime(new Projectile(Handle));

    /// <summary>Views the same native address as its primary TESObjectREFR base subobject.</summary>
    public TESObjectREFR AsTESObjectREFR() => ShareLifetime(new TESObjectREFR(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x45;

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveBeamProjectileImpactEvent() =>
        Events.BeamProjectileImpactEvent.ObserveBeamProjectile(Handle);
}
