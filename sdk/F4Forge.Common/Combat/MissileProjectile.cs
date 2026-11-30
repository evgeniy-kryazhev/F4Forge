namespace F4Forge.Combat;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Typed view of <c>RE::MissileProjectile</c>.</summary>
public sealed class MissileProjectile : CommonLibObject, IGameForm<MissileProjectile>
{
    internal MissileProjectile(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MissileProjectile? FromHandle(nint address) => address == 0 ? null : new MissileProjectile(address);

    /// <summary>Views the same native address as its primary Projectile base subobject.</summary>
    public Projectile AsProjectile() => ShareLifetime(new Projectile(Handle));

    /// <summary>Views the same native address as its primary TESObjectREFR base subobject.</summary>
    public TESObjectREFR AsTESObjectREFR() => ShareLifetime(new TESObjectREFR(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x42;

    /// <summary><c>RE::MissileProjectile::ShouldReorient() const</c></summary>
    public bool ShouldReorient() =>
        Bindings.MissileProjectile.ShouldReorient(Handle);
}
