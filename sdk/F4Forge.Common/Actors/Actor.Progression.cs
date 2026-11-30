namespace F4Forge.Actors;

using F4Forge.Bridge;

public sealed partial record Actor
{
    /// <inheritdoc cref="Bindings.Actor.AddPerk"/>
    public void AddPerk(Perk perk, byte rank = 0)
    {
        ArgumentNullException.ThrowIfNull(perk);
        Bindings.Actor.AddPerk(Handle, perk.Handle, rank);
    }

    /// <inheritdoc cref="Bindings.Actor.ApplyPerksFromBase"/>
    public void ApplyPerksFromBase() =>
        Bindings.Actor.ApplyPerksFromBase(Handle);

    /// <inheritdoc cref="Bindings.Actor.CheckClampDamageModifier"/>
    public float CheckClampDamageModifier(ActorAttribute info, float delta)
    {
        ArgumentNullException.ThrowIfNull(info);
        return Bindings.Actor.CheckClampDamageModifier(Handle, info.Handle, delta);
    }

    /// <inheritdoc cref="Bindings.Actor.CheckTempModifiers"/>
    public void CheckTempModifiers() =>
        Bindings.Actor.CheckTempModifiers(Handle);

    /// <inheritdoc cref="Bindings.Actor.ForEachPerkEntry"/>
    /// <remarks>Native arguments: visitor — RE::PerkEntryVisitor&amp;. Addresses are borrowed for the call.</remarks>
    public void ForEachPerkEntry(byte entryPoint, nint visitor) =>
        Bindings.Actor.ForEachPerkEntry(Handle, entryPoint, visitor);

    /// <inheritdoc cref="Bindings.Actor.GetPerkRank"/>
    public byte GetPerkRank(Perk perk)
    {
        ArgumentNullException.ThrowIfNull(perk);
        return Bindings.Actor.GetPerkRank(Handle, perk.Handle);
    }

    /// <inheritdoc cref="Bindings.Actor.HasPerkEntries"/>
    public bool HasPerkEntries(byte entryPoint) =>
        Bindings.Actor.HasPerkEntries(Handle, entryPoint);

    /// <inheritdoc cref="Bindings.Actor.RemovePerk"/>
    public void RemovePerk(Perk perk)
    {
        ArgumentNullException.ThrowIfNull(perk);
        Bindings.Actor.RemovePerk(Handle, perk.Handle);
    }

    /// <inheritdoc cref="Bindings.Actor.RewardExperience"/>
    /// <remarks>Native arguments: actionTarget — RE::TESObjectREFR*; killWeapon — RE::TESObjectREFR*. Addresses are borrowed for the call.</remarks>
    public void RewardExperience(float amount, bool direct, nint actionTarget, nint killWeapon) =>
        Bindings.Actor.RewardExperience(Handle, amount, direct, actionTarget, killWeapon);

    /// <inheritdoc cref="Bindings.Actor.SPECIALModifiedCallback"/>
    public void SPECIALModifiedCallback(ActorAttribute info, float originalValue, float delta)
    {
        ArgumentNullException.ThrowIfNull(info);
        Bindings.Actor.SPECIALModifiedCallback(Handle, info.Handle, originalValue, delta);
    }

    /// <inheritdoc cref="Bindings.Actor.UseSkill"/>
    /// <remarks>Native arguments: source — RE::TESForm*. Addresses are borrowed for the call.</remarks>
    public void UseSkill(ActorAttribute attribute, float amount, nint source)
    {
        ArgumentNullException.ThrowIfNull(attribute);
        Bindings.Actor.UseSkill(Handle, attribute.Handle, amount, source);
    }
}
