namespace F4Forge.Actors;

using F4Forge.Bridge;

public sealed partial class PlayerCharacter
{
    /// <inheritdoc cref="Bindings.PlayerCharacter.ClearAllCrimeGold"/>
    public void ClearAllCrimeGold(Faction faction)
    {
        ArgumentNullException.ThrowIfNull(faction);
        Bindings.PlayerCharacter.ClearAllCrimeGold(Actor.Handle, faction.Handle);
    }

    /// <inheritdoc cref="Bindings.PlayerCharacter.ClearPrison"/>
    public void ClearPrison() =>
        Bindings.PlayerCharacter.ClearPrison(Actor.Handle);

    /// <inheritdoc cref="Bindings.PlayerCharacter.EnableRadio"/>
    public void EnableRadio(bool enable) =>
        Bindings.PlayerCharacter.EnableRadio(Actor.Handle, enable);

    /// <inheritdoc cref="Bindings.PlayerCharacter.GetDifficultyLevel"/>
    public PlayerDifficulty Difficulty =>
        (PlayerDifficulty)Bindings.PlayerCharacter.GetDifficultyLevel(Actor.Handle);

    /// <inheritdoc cref="Bindings.PlayerCharacter.GetNonViolentCrimeGoldValue"/>
    public uint GetNonViolentCrimeGoldValue(Faction faction)
    {
        ArgumentNullException.ThrowIfNull(faction);
        return Bindings.PlayerCharacter.GetNonViolentCrimeGoldValue(Actor.Handle, faction.Handle);
    }

    /// <inheritdoc cref="Bindings.PlayerCharacter.GetPlayerHandle"/>
    /// <returns>An owned native value. Dispose it on the appropriate engine thread.</returns>
    public static NativeValue GetPlayerHandle() =>
        Bindings.PlayerCharacter.GetPlayerHandle();

    /// <inheritdoc cref="Bindings.PlayerCharacter.GetViolentCrimeGoldValue"/>
    public uint GetViolentCrimeGoldValue(Faction faction)
    {
        ArgumentNullException.ThrowIfNull(faction);
        return Bindings.PlayerCharacter.GetViolentCrimeGoldValue(Actor.Handle, faction.Handle);
    }

    /// <inheritdoc cref="Bindings.PlayerCharacter.HandlePositionPlayerRequest"/>
    public bool HandlePositionPlayerRequest() =>
        Bindings.PlayerCharacter.HandlePositionPlayerRequest(Actor.Handle);

    /// <inheritdoc cref="Bindings.PlayerCharacter.InitiateSpectator"/>
    public void InitiateSpectator(Actor? target) =>
        Bindings.PlayerCharacter.InitiateSpectator(Actor.Handle, target?.Handle ?? 0);

    /// <inheritdoc cref="Bindings.PlayerCharacter.IsGodMode"/>
    public bool IsGodMode =>
        Bindings.PlayerCharacter.IsGodMode(Actor.Handle);

    /// <inheritdoc cref="Bindings.PlayerCharacter.IsHolotapePlaying"/>
    /// <remarks>Native arguments: holotape — RE::BGSNote*. Addresses are borrowed for the call.</remarks>
    public bool IsHolotapePlaying(nint holotape) =>
        Bindings.PlayerCharacter.IsHolotapePlaying(Actor.Handle, holotape);

    /// <inheritdoc cref="Bindings.PlayerCharacter.IsImmortal"/>
    public bool IsImmortal =>
        Bindings.PlayerCharacter.IsImmortal(Actor.Handle);

    /// <inheritdoc cref="Bindings.PlayerCharacter.IsLockedOutOfTerminal"/>
    /// <remarks>Native arguments: handle — RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;. Addresses are borrowed for the call.</remarks>
    public bool IsLockedOutOfTerminal(nint handle) =>
        Bindings.PlayerCharacter.IsLockedOutOfTerminal(Actor.Handle, handle);

    /// <inheritdoc cref="Bindings.PlayerCharacter.IsPipboyLightOn"/>
    public bool IsPipboyLightOn =>
        Bindings.PlayerCharacter.IsPipboyLightOn(Actor.Handle);

    /// <inheritdoc cref="Bindings.PlayerCharacter.LockOutOfTerminal"/>
    /// <remarks>Native arguments: handle — RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;. Addresses are borrowed for the call.</remarks>
    public void LockOutOfTerminal(nint handle) =>
        Bindings.PlayerCharacter.LockOutOfTerminal(Actor.Handle, handle);

    /// <inheritdoc cref="Bindings.PlayerCharacter.PauseHolotape"/>
    /// <remarks>Native arguments: holotape — RE::BGSNote*. Addresses are borrowed for the call.</remarks>
    public void PauseHolotape(nint holotape) =>
        Bindings.PlayerCharacter.PauseHolotape(Actor.Handle, holotape);

    /// <inheritdoc cref="Bindings.PlayerCharacter.PlayHolotape"/>
    /// <remarks>Native arguments: holotape — RE::BGSNote*. Addresses are borrowed for the call.</remarks>
    public void PlayHolotape(nint holotape) =>
        Bindings.PlayerCharacter.PlayHolotape(Actor.Handle, holotape);

    /// <inheritdoc cref="Bindings.PlayerCharacter.QueueFastTravel"/>
    /// <remarks>Native arguments: marker — RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;. Addresses are borrowed for the call.</remarks>
    public void QueueFastTravel(nint marker, bool allowAutoSave) =>
        Bindings.PlayerCharacter.QueueFastTravel(Actor.Handle, marker, allowAutoSave);

    /// <inheritdoc cref="Bindings.PlayerCharacter.ReloadWeapon"/>
    /// <remarks>Native arguments: weapon — const RE::BGSObjectInstanceT&lt;RE::TESObjectWEAP&gt; *. Addresses are borrowed for the call.</remarks>
    public unsafe bool ReloadWeapon(nint weapon, uint equipIndex) =>
        Bindings.PlayerCharacter.ReloadWeapon(Actor.Handle, weapon, (nint)(&equipIndex));

    /// <inheritdoc cref="Bindings.PlayerCharacter.RemoveLastUsedPowerArmor"/>
    public void RemoveLastUsedPowerArmor() =>
        Bindings.PlayerCharacter.RemoveLastUsedPowerArmor(Actor.Handle);

    /// <inheritdoc cref="Bindings.PlayerCharacter.SelectPerk"/>
    public void SelectPerk(uint formID, sbyte rank = 0) =>
        Bindings.PlayerCharacter.SelectPerk(Actor.Handle, formID, rank);

    /// <inheritdoc cref="Bindings.PlayerCharacter.SetAIControlledPackage"/>
    public void SetAIControlledPackage(bool enable) =>
        Bindings.PlayerCharacter.SetAIControlledPackage(Actor.Handle, enable);

    /// <inheritdoc cref="Bindings.PlayerCharacter.SetEscaping"/>
    public void SetEscaping(bool flag, bool escaped) =>
        Bindings.PlayerCharacter.SetEscaping(Actor.Handle, flag, escaped);

    /// <inheritdoc cref="Bindings.PlayerCharacter.SetLastDialogueInput"/>
    public void SetLastDialogueInput(uint dialogueOption) =>
        Bindings.PlayerCharacter.SetLastDialogueInput(Actor.Handle, dialogueOption);

    /// <inheritdoc cref="Bindings.PlayerCharacter.SetPerkCount"/>
    public void SetPerkCount(byte count) =>
        Bindings.PlayerCharacter.SetPerkCount(Actor.Handle, count);

    /// <inheritdoc cref="Bindings.PlayerCharacter.SetVATSCriticalCount"/>
    public void SetVATSCriticalCount(uint critCount) =>
        Bindings.PlayerCharacter.SetVATSCriticalCount(Actor.Handle, critCount);

    /// <inheritdoc cref="Bindings.PlayerCharacter.ShowPipboyLight"/>
    public void ShowPipboyLight(bool show, bool skipEffects) =>
        Bindings.PlayerCharacter.ShowPipboyLight(Actor.Handle, show, skipEffects);

    /// <inheritdoc cref="Bindings.PlayerCharacter.UpdateAnimation"/>
    public void UpdateAnimation(float delta) =>
        Bindings.PlayerCharacter.UpdateAnimation(Actor.Handle, delta);
}
