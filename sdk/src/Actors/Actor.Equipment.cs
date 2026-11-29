namespace F4Forge.Actors;

using F4Forge.Bridge;

public sealed partial record Actor
{
    /// <inheritdoc cref="Bindings.Actor.AttachArrow"/>
    /// <remarks>Native arguments: biped — const RE::BSTSmartPointer&lt;RE::BipedAnim, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;. Addresses are borrowed for the call.</remarks>
    public unsafe void AttachArrow(nint biped, uint equipIndex) =>
        Bindings.Actor.AttachArrow(Handle, biped, (nint)(&equipIndex));

    /// <inheritdoc cref="Bindings.Actor.DetachArrow"/>
    /// <remarks>Native arguments: biped — const RE::BSTSmartPointer&lt;RE::BipedAnim, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;. Addresses are borrowed for the call.</remarks>
    public unsafe void DetachArrow(nint biped, uint equipIndex) =>
        Bindings.Actor.DetachArrow(Handle, biped, (nint)(&equipIndex));

    /// <inheritdoc cref="Bindings.Actor.DoReparentWeapon"/>
    /// <remarks>Native arguments: weapon — const RE::TESObjectWEAP*. Addresses are borrowed for the call.</remarks>
    public unsafe void DoReparentWeapon(nint weapon, uint equipIndex, bool weaponDrawn) =>
        Bindings.Actor.DoReparentWeapon(Handle, weapon, (nint)(&equipIndex), weaponDrawn);

    /// <inheritdoc cref="Bindings.Actor.DrawWeaponMagicHands"/>
    public void DrawWeaponMagicHands(bool draw) =>
        Bindings.Actor.DrawWeaponMagicHands(Handle, draw);

    /// <inheritdoc cref="Bindings.Actor.DrinkPotion"/>
    /// <remarks>Native arguments: potion — RE::AlchemyItem*. Addresses are borrowed for the call.</remarks>
    public bool DrinkPotion(nint potion, uint stackID) =>
        Bindings.Actor.DrinkPotion(Handle, potion, stackID);

    /// <inheritdoc cref="Bindings.Actor.GetCurrentAmmo"/>
    public unsafe nint GetCurrentAmmo(uint equipIndex) =>
        Bindings.Actor.GetCurrentAmmo(Handle, (nint)(&equipIndex));

    /// <inheritdoc cref="Bindings.Actor.GetEquippedItem"/>
    /// <remarks>Native arguments: result — RE::BGSObjectInstance*. Addresses are borrowed for the call.</remarks>
    public unsafe nint GetEquippedItem(nint result, uint equipIndex) =>
        Bindings.Actor.GetEquippedItem(Handle, result, (nint)(&equipIndex));

    /// <inheritdoc cref="Bindings.Actor.HandleItemEquip"/>
    public void HandleItemEquip(bool bCullBone) =>
        Bindings.Actor.HandleItemEquip(Handle, bCullBone);

    /// <inheritdoc cref="Bindings.Actor.PickUpObject"/>
    /// <remarks>Native arguments: objREFR — RE::TESObjectREFR*. Addresses are borrowed for the call.</remarks>
    public void PickUpObject(nint objREFR, int count, bool playPickUpSounds) =>
        Bindings.Actor.PickUpObject(Handle, objREFR, count, playPickUpSounds);

    /// <inheritdoc cref="Bindings.Actor.PlayPickUpSound"/>
    /// <remarks>Native arguments: boundObj — RE::TESBoundObject*. Addresses are borrowed for the call.</remarks>
    public void PlayPickUpSound(nint boundObj, bool pickUp, bool use) =>
        Bindings.Actor.PlayPickUpSound(Handle, boundObj, pickUp, use);

    /// <inheritdoc cref="Bindings.Actor.ReloadWeapon"/>
    /// <remarks>Native arguments: weapon — const RE::BGSObjectInstanceT&lt;RE::TESObjectWEAP&gt; &amp;. Addresses are borrowed for the call.</remarks>
    public unsafe bool ReloadWeapon(nint weapon, uint equipIndex) =>
        Bindings.Actor.ReloadWeapon(Handle, weapon, (nint)(&equipIndex));

    /// <inheritdoc cref="Bindings.Actor.SetCurrentAmmo"/>
    /// <remarks>Native arguments: ammo — RE::TESAmmo*. Addresses are borrowed for the call.</remarks>
    public unsafe void SetCurrentAmmo(uint equipIndex, nint ammo) =>
        Bindings.Actor.SetCurrentAmmo(Handle, (nint)(&equipIndex), ammo);

    /// <inheritdoc cref="Bindings.Actor.SetCurrentAmmoCount"/>
    public unsafe void SetCurrentAmmoCount(uint equipIndex, uint count) =>
        Bindings.Actor.SetCurrentAmmoCount(Handle, (nint)(&equipIndex), count);

    /// <inheritdoc cref="Bindings.Actor.ShouldHandleEquipNow"/>
    public bool ShouldHandleEquipNow() =>
        Bindings.Actor.ShouldHandleEquipNow(Handle);

    /// <inheritdoc cref="Bindings.Actor.UnequipObject"/>
    /// <remarks>Native arguments: item — RE::TESBoundObject*; equipParams — RE::ObjectEquipParams. Addresses are borrowed for the call.</remarks>
    public void UnequipObject(nint item, nint equipParams) =>
        Bindings.Actor.UnequipObject(Handle, item, equipParams);

    /// <inheritdoc cref="Bindings.Actor.UseAmmo"/>
    /// <remarks>Native arguments: weapon — const RE::BGSObjectInstanceT&lt;RE::TESObjectWEAP&gt; &amp;. Addresses are borrowed for the call.</remarks>
    public unsafe uint UseAmmo(nint weapon, uint equipIndex, uint shotCount) =>
        Bindings.Actor.UseAmmo(Handle, weapon, (nint)(&equipIndex), shotCount);

    /// <inheritdoc cref="Bindings.Actor.WeaponSwingCallBack"/>
    public unsafe void WeaponSwingCallBack(uint equipIndex) =>
        Bindings.Actor.WeaponSwingCallBack(Handle, (nint)(&equipIndex));

    /// <inheritdoc cref="Bindings.Actor.WornArmorChanged"/>
    /// <remarks>Native arguments: item — const RE::BGSObjectInstance&amp;. Addresses are borrowed for the call.</remarks>
    public void WornArmorChanged(nint item) =>
        Bindings.Actor.WornArmorChanged(Handle, item);
}
