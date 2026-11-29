namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESActorBaseData</c>.</summary>
public sealed class TESActorBaseData : CommonLibObject
{
    internal TESActorBaseData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESActorBaseData? FromHandle(nint address) => address == 0 ? null : new TESActorBaseData(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESActorBaseData::AffectsStealthMeter() const</c></summary>
    public bool AffectsStealthMeter() =>
        Bindings.TESActorBaseData.AffectsStealthMeter(Handle);

    /// <summary><c>RE::TESActorBaseData::Bleeds() const</c></summary>
    public bool Bleeds() =>
        Bindings.TESActorBaseData.Bleeds(Handle);

    /// <summary><c>RE::TESActorBaseData::CopyFromTemplateForms(RE::TESActorBase **)</c></summary>
    public void CopyFromTemplateForms(nint forceTemplates) =>
        Bindings.TESActorBaseData.CopyFromTemplateForms(Handle, forceTemplates);

    /// <summary><c>RE::TESActorBaseData::GetInvulnerable() const</c></summary>
    public bool GetInvulnerable() =>
        Bindings.TESActorBaseData.GetInvulnerable(Handle);

    /// <summary><c>RE::TESActorBaseData::GetIsGhost() const</c></summary>
    public bool GetIsGhost() =>
        Bindings.TESActorBaseData.GetIsGhost(Handle);

    /// <summary><c>RE::TESActorBaseData::GetLevel() const</c></summary>
    public ushort GetLevel() =>
        Bindings.TESActorBaseData.GetLevel(Handle);

    /// <summary><c>RE::TESActorBaseData::HasAutoCalcStats() const</c></summary>
    public bool HasAutoCalcStats() =>
        Bindings.TESActorBaseData.HasAutoCalcStats(Handle);

    /// <summary><c>RE::TESActorBaseData::HasBleedoutOverride() const</c></summary>
    public bool HasBleedoutOverride() =>
        Bindings.TESActorBaseData.HasBleedoutOverride(Handle);

    /// <summary><c>RE::TESActorBaseData::HasPCLevelMult() const</c></summary>
    public bool HasPCLevelMult() =>
        Bindings.TESActorBaseData.HasPCLevelMult(Handle);

    /// <summary><c>RE::TESActorBaseData::IsEssential() const</c></summary>
    public bool IsEssential() =>
        Bindings.TESActorBaseData.IsEssential(Handle);

    /// <summary><c>RE::TESActorBaseData::IsFemale() const</c></summary>
    public bool IsFemale() =>
        Bindings.TESActorBaseData.IsFemale(Handle);

    /// <summary><c>RE::TESActorBaseData::IsGhost() const</c></summary>
    public bool IsGhost() =>
        Bindings.TESActorBaseData.IsGhost(Handle);

    /// <summary><c>RE::TESActorBaseData::IsInvulnerable() const</c></summary>
    public bool IsInvulnerable() =>
        Bindings.TESActorBaseData.IsInvulnerable(Handle);

    /// <summary><c>RE::TESActorBaseData::IsPreset() const</c></summary>
    public bool IsPreset() =>
        Bindings.TESActorBaseData.IsPreset(Handle);

    /// <summary><c>RE::TESActorBaseData::IsProtected() const</c></summary>
    public bool IsProtected() =>
        Bindings.TESActorBaseData.IsProtected(Handle);

    /// <summary><c>RE::TESActorBaseData::IsSimpleActor() const</c></summary>
    public bool IsSimpleActor() =>
        Bindings.TESActorBaseData.IsSimpleActor(Handle);

    /// <summary><c>RE::TESActorBaseData::IsSummonable() const</c></summary>
    public bool IsSummonable() =>
        Bindings.TESActorBaseData.IsSummonable(Handle);

    /// <summary><c>RE::TESActorBaseData::IsUnique() const</c></summary>
    public bool IsUnique() =>
        Bindings.TESActorBaseData.IsUnique(Handle);

    /// <summary><c>RE::TESActorBaseData::Respawns() const</c></summary>
    public bool Respawns() =>
        Bindings.TESActorBaseData.Respawns(Handle);

    /// <summary><c>RE::TESActorBaseData::UsesOppositeGenderAnims() const</c></summary>
    public bool UsesOppositeGenderAnims() =>
        Bindings.TESActorBaseData.UsesOppositeGenderAnims(Handle);

    /// <summary><c>RE::TESActorBaseData::UsesTemplate() const</c></summary>
    public bool UsesTemplate() =>
        Bindings.TESActorBaseData.UsesTemplate(Handle);
}
