namespace F4Forge.Combat;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSProjectile</c>.</summary>
public sealed class BGSProjectile : CommonLibObject, IGameForm<BGSProjectile>
{
    internal BGSProjectile(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSProjectile? FromHandle(nint address) => address == 0 ? null : new BGSProjectile(address);

    /// <summary>Views the same native address as its primary TESBoundObject base subobject.</summary>
    public TESBoundObject AsTESBoundObject() => ShareLifetime(new TESBoundObject(Handle));

    /// <summary>Views the same native address as its primary TESObject base subobject.</summary>
    public TESObject AsTESObject() => ShareLifetime(new TESObject(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x33;

    /// <summary><c>RE::BGSProjectile::CollidesWithSmallTransparentLayer()</c></summary>
    public bool CollidesWithSmallTransparentLayer() =>
        Bindings.BGSProjectile.CollidesWithSmallTransparentLayer(Handle);
}
