namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSEncounterZone</c>.</summary>
public sealed class BGSEncounterZone : CommonLibObject, IGameForm<BGSEncounterZone>
{
    internal BGSEncounterZone(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSEncounterZone? FromHandle(nint address) => address == 0 ? null : new BGSEncounterZone(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x6A;

    /// <summary><c>RE::BGSEncounterZone::IsWorkshop() const</c></summary>
    public bool IsWorkshop() =>
        Bindings.BGSEncounterZone.IsWorkshop(Handle);

    /// <summary><c>RE::BGSEncounterZone::NeverResets() const</c></summary>
    public bool NeverResets() =>
        Bindings.BGSEncounterZone.NeverResets(Handle);

    /// <summary><c>RE::BGSEncounterZone::SetDetachTime(unsigned int)</c></summary>
    public void SetDetachTime(uint time) =>
        Bindings.BGSEncounterZone.SetDetachTime(Handle, time);
}
