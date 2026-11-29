namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESObjectWEAP</c>.</summary>
public sealed class TESObjectWEAP : CommonLibObject, IGameForm<TESObjectWEAP>
{
    internal TESObjectWEAP(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESObjectWEAP? FromHandle(nint address) => address == 0 ? null : new TESObjectWEAP(address);

    /// <summary>Views the same native address as its primary TESBoundObject base subobject.</summary>
    public TESBoundObject AsTESBoundObject() => ShareLifetime(new TESBoundObject(Handle));

    /// <summary>Views the same native address as its primary TESObject base subobject.</summary>
    public TESObject AsTESObject() => ShareLifetime(new TESObject(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x2B;

    /// <summary><c>RE::TESObjectWEAP::GetMeleeAttackSpeed()</c></summary>
    public int GetMeleeAttackSpeed() =>
        Bindings.TESObjectWEAP.GetMeleeAttackSpeed(Handle);

    /// <summary><c>RE::TESObjectWEAP::GetMeleeAttackSpeedLabel(RE::MELEE_ATTACK_SPEED)</c></summary>
    public static nint GetMeleeAttackSpeedLabel(int speed) =>
        Bindings.TESObjectWEAP.GetMeleeAttackSpeedLabel(speed);

    /// <summary><c>RE::TESObjectWEAP::IsBoundWeapon() const</c></summary>
    public bool IsBoundWeapon() =>
        Bindings.TESObjectWEAP.IsBoundWeapon(Handle);

    /// <summary><c>RE::TESObjectWEAP::IsEmbeddedWeapon() const</c></summary>
    public bool IsEmbeddedWeapon() =>
        Bindings.TESObjectWEAP.IsEmbeddedWeapon(Handle);

    /// <summary><c>RE::TESObjectWEAP::IsGunWeapon() const</c></summary>
    public bool IsGunWeapon() =>
        Bindings.TESObjectWEAP.IsGunWeapon(Handle);

    /// <summary><c>RE::TESObjectWEAP::IsMeleeWeapon() const</c></summary>
    public bool IsMeleeWeapon() =>
        Bindings.TESObjectWEAP.IsMeleeWeapon(Handle);

    /// <summary><c>RE::TESObjectWEAP::IsOneHandedWeapon() const</c></summary>
    public bool IsOneHandedWeapon() =>
        Bindings.TESObjectWEAP.IsOneHandedWeapon(Handle);

    /// <summary><c>RE::TESObjectWEAP::IsRangedWeapon() const</c></summary>
    public bool IsRangedWeapon() =>
        Bindings.TESObjectWEAP.IsRangedWeapon(Handle);

    /// <summary><c>RE::TESObjectWEAP::IsThrownWeapon() const</c></summary>
    public bool IsThrownWeapon() =>
        Bindings.TESObjectWEAP.IsThrownWeapon(Handle);

    /// <summary><c>RE::TESObjectWEAP::IsTwoHandedWeapon() const</c></summary>
    public bool IsTwoHandedWeapon() =>
        Bindings.TESObjectWEAP.IsTwoHandedWeapon(Handle);
}
