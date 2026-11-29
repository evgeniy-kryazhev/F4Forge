namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESRaceForm</c>.</summary>
public sealed class TESRaceForm : CommonLibObject
{
    internal TESRaceForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESRaceForm? FromHandle(nint address) => address == 0 ? null : new TESRaceForm(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESRaceForm::GetFormRace() const</c></summary>
    public TESRace? GetFormRace()
    {
        var result = Bindings.TESRaceForm.GetFormRace(Handle);
        return ShareLifetime(TESRace.FromHandle(result));
    }

    /// <summary><c>RE::TESRaceForm::SetFormRace(RE::TESRace*)</c></summary>
    public void SetFormRace(TESRace? race) =>
        Bindings.TESRaceForm.SetFormRace(Handle, race?.Handle ?? 0);

    /// <summary><c>RE::TESRaceForm::SwitchRace(RE::TESRace*)</c></summary>
    public bool SwitchRace(TESRace? race) =>
        Bindings.TESRaceForm.SwitchRace(Handle, race?.Handle ?? 0);
}
