namespace F4Forge.Magic;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Typed view of <c>RE::MagicTarget</c>.</summary>
public sealed class MagicTarget : CommonLibObject
{
    internal MagicTarget(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MagicTarget? FromHandle(nint address) => address == 0 ? null : new MagicTarget(address);

    /// <summary><c>RE::MagicTarget::AddTarget(RE::MagicTarget::AddTargetData &amp;)</c></summary>
    public bool AddTarget(nint data) =>
        Bindings.MagicTarget.AddTarget(Handle, data);

    /// <summary><c>RE::MagicTarget::CanAddActiveEffect() const</c></summary>
    public bool CanAddActiveEffect() =>
        Bindings.MagicTarget.CanAddActiveEffect(Handle);

    /// <summary><c>RE::MagicTarget::CheckAbsorb(RE::Actor*, RE::MagicItem*, const RE::EffectItem*)</c></summary>
    public bool CheckAbsorb(Actor? caster, MagicItem? spell, EffectItem? effectItem) =>
        Bindings.MagicTarget.CheckAbsorb(Handle, caster?.Handle ?? 0, spell?.Handle ?? 0, effectItem?.Handle ?? 0);

    /// <summary><c>RE::MagicTarget::CheckResistance(RE::MagicItem*, RE::EffectItem*, RE::TESBoundObject*) const</c></summary>
    public float CheckResistance(MagicItem? spell, EffectItem? effect, TESBoundObject? source) =>
        Bindings.MagicTarget.CheckResistance(Handle, spell?.Handle ?? 0, effect?.Handle ?? 0, source?.Handle ?? 0);

    /// <summary><c>RE::MagicTarget::EffectActiveStatusChanged(RE::ActiveEffect*)</c></summary>
    public void EffectActiveStatusChanged(ActiveEffect? effect) =>
        Bindings.MagicTarget.EffectActiveStatusChanged(Handle, effect?.Handle ?? 0);

    /// <summary><c>RE::MagicTarget::EffectAdded(RE::ActiveEffect*)</c></summary>
    public void EffectAdded(ActiveEffect? effect) =>
        Bindings.MagicTarget.EffectAdded(Handle, effect?.Handle ?? 0);

    /// <summary><c>RE::MagicTarget::EffectRemoved(RE::ActiveEffect*)</c></summary>
    public void EffectRemoved(ActiveEffect? effect) =>
        Bindings.MagicTarget.EffectRemoved(Handle, effect?.Handle ?? 0);

    /// <summary><c>RE::MagicTarget::GetActiveEffectList()</c></summary>
    public nint GetActiveEffectList() =>
        Bindings.MagicTarget.GetActiveEffectList(Handle);

    /// <summary><c>RE::MagicTarget::GetTargetStatsObject()</c></summary>
    public TESObjectREFR? GetTargetStatsObject()
    {
        var result = Bindings.MagicTarget.GetTargetStatsObject(Handle);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::MagicTarget::InvalidateCommandedActorEffect(RE::ActiveEffect*)</c></summary>
    public void InvalidateCommandedActorEffect(ActiveEffect? effect) =>
        Bindings.MagicTarget.InvalidateCommandedActorEffect(Handle, effect?.Handle ?? 0);

    /// <summary><c>RE::MagicTarget::IsInvulnerable() const</c></summary>
    public bool IsInvulnerable() =>
        Bindings.MagicTarget.IsInvulnerable(Handle);

    /// <summary><c>RE::MagicTarget::IsTakingHealthDamageFromActiveEffect()</c></summary>
    public bool IsTakingHealthDamageFromActiveEffect() =>
        Bindings.MagicTarget.IsTakingHealthDamageFromActiveEffect(Handle);

    /// <summary><c>RE::MagicTarget::IsTakingRadDamageFromActiveEffect()</c></summary>
    public bool IsTakingRadDamageFromActiveEffect() =>
        Bindings.MagicTarget.IsTakingRadDamageFromActiveEffect(Handle);

    /// <summary><c>RE::MagicTarget::MagicTargetIsActor()</c></summary>
    public bool MagicTargetIsActor() =>
        Bindings.MagicTarget.MagicTargetIsActor(Handle);
}
