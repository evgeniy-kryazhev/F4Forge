namespace F4Forge.Actors;

using F4Forge.Bridge;

public sealed partial record Actor
{
    /// <inheritdoc cref="Bindings.Actor.CalculateCachedOwnerIsInCombatantFaction"/>
    public bool CalculateCachedOwnerIsInCombatantFaction() =>
        Bindings.Actor.CalculateCachedOwnerIsInCombatantFaction(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetCrimeGoldValue"/>
    public uint GetCrimeGoldValue(Faction faction)
    {
        ArgumentNullException.ThrowIfNull(faction);
        return Bindings.Actor.GetCrimeGoldValue(Handle, faction.Handle);
    }

    /// <inheritdoc cref="Bindings.Actor.GetCrimeTrackingFaction"/>
    public Faction? CrimeTrackingFaction =>
        Faction.FromHandle(Bindings.Actor.GetCrimeTrackingFaction(Handle));

    /// <inheritdoc cref="Bindings.Actor.GoToPrison"/>
    public void GoToPrison(Faction faction, bool removeItems, bool realJail)
    {
        ArgumentNullException.ThrowIfNull(faction);
        Bindings.Actor.GoToPrison(Handle, faction.Handle, removeItems, realJail);
    }

    /// <inheritdoc cref="Bindings.Actor.IsInFaction"/>
    public bool IsInFaction(Faction faction)
    {
        ArgumentNullException.ThrowIfNull(faction);
        return Bindings.Actor.IsInFaction(Handle, faction.Handle);
    }

    /// <inheritdoc cref="Bindings.Actor.ModCrimeGoldValue"/>
    public uint ModCrimeGoldValue(Faction faction, bool violent, int value)
    {
        ArgumentNullException.ThrowIfNull(faction);
        return Bindings.Actor.ModCrimeGoldValue(Handle, faction.Handle, violent, value);
    }

    /// <inheritdoc cref="Bindings.Actor.PayFine"/>
    public void PayFine(Faction faction, bool movetoMarker, bool removeStolenItems)
    {
        ArgumentNullException.ThrowIfNull(faction);
        Bindings.Actor.PayFine(Handle, faction.Handle, movetoMarker, removeStolenItems);
    }

    /// <inheritdoc cref="Bindings.Actor.RemoveCrimeGoldValue"/>
    public void RemoveCrimeGoldValue(Faction faction, bool violent, int value)
    {
        ArgumentNullException.ThrowIfNull(faction);
        Bindings.Actor.RemoveCrimeGoldValue(Handle, faction.Handle, violent, value);
    }

    /// <inheritdoc cref="Bindings.Actor.ServePrisonTime"/>
    public void ServePrisonTime() =>
        Bindings.Actor.ServePrisonTime(Handle);

    /// <inheritdoc cref="Bindings.Actor.SetCrimeGoldValue"/>
    public void SetCrimeGoldValue(Faction faction, bool violent, uint value)
    {
        ArgumentNullException.ThrowIfNull(faction);
        Bindings.Actor.SetCrimeGoldValue(Handle, faction.Handle, violent, value);
    }

    /// <inheritdoc cref="Bindings.Actor.TrespassAlarm"/>
    /// <remarks>Native arguments: refr — RE::TESObjectREFR*; owner — RE::TESForm*. Addresses are borrowed for the call.</remarks>
    public void TrespassAlarm(nint refr, nint owner, int crime) =>
        Bindings.Actor.TrespassAlarm(Handle, refr, owner, crime);
}
