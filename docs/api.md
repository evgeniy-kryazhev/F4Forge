# API

CommonLibF4 public methods and namespace functions visible through `RE/Fallout.h`.
This is a manual implementation checklist for F4Forge.
Check an entry when it is implemented; regenerating preserves checked entries with the same signature.
An unchecked entry has not been marked as implemented.
Expand a header to see its methods.

Declarations: 5586.

Events: [CommonLibF4 event candidates](#commonlibf4-event-candidates) · [SDK events](#sdk-events).

<details>
<summary><code>RE/A/AIFormulas.h</code></summary>

## [`RE/A/AIFormulas.h`](../native/lib/commonlibf4/include/RE/A/AIFormulas.h)

### `RE::AIFormulas`

- [ ] `ComputePickpocketSuccess` — `std::uint32_t (float, float, std::int32_t, float, Actor *, Actor *, TESForm *, bool)`
- [ ] `GetBarterValue` — `float (float, float, bool, TESObjectREFR *)`

</details>

<details>
<summary><code>RE/A/AIProcess.h</code></summary>

## [`RE/A/AIProcess.h`](../native/lib/commonlibf4/include/RE/A/AIProcess.h)

### `RE::AIProcess`

- [ ] `AddToProcedureIndexRunning` — `void (Actor *, std::int32_t)`
- [ ] `ComputeLastTimeProcessed` — `void ()`
- [ ] `GetActorLightLevel` — `float ()`
- [ ] `GetCommandType` — `COMMAND_TYPE ()`
- [ ] `GetCurrentAmmo` — `TESAmmo *(BGSEquipIndex) const`
- [ ] `GetOccupiedFurniture` — `ObjectRefHandle ()`
- [ ] `IsWeaponSubgraphFinishedLoading` — `bool (const Actor &)`
- [ ] `KnockExplosion` — `void (Actor *, const NiPoint3 &, float)`
- [ ] `PlayIdle` — `bool (Actor &, TESIdleForm *, TESObjectREFR *)`
- [ ] `ProcessGreet` — `bool (Actor *, DIALOGUE_TYPE, DIALOGUE_SUBTYPE, TESObjectREFR *, BGSDialogueBranch *, bool, bool, bool, bool)`
- [ ] `RequestLoadAnimationsForWeaponChange` — `bool (Actor &)`
- [ ] `SetActorsDetectionEvent` — `void (Actor *, const NiPoint3 &, std::int32_t, TESObjectREFR *)`
- [ ] `SetCommandType` — `void (COMMAND_TYPE)`
- [ ] `SetCurrentAmmo` — `void (BGSEquipIndex, TESAmmo *)`
- [ ] `SetEquippedItem` — `void (Actor *, const BGSObjectInstance &, const BGSEquipSlot *)`
- [ ] `SetRunOncePackage` — `void (TESPackage *, Actor *)`
- [ ] `SetWeaponBonesCulled` — `bool (const Actor &, bool, WEAPON_CULL_TYPE)`
- [ ] `SetupSpecialIdle` — `bool (Actor &, DEFAULT_OBJECT, TESIdleForm *, bool, TESObjectREFR *)`
- [ ] `StopCurrentIdle` — `void (Actor *, bool, bool)`

</details>

<details>
<summary><code>RE/A/AITimer.h</code></summary>

## [`RE/A/AITimer.h`](../native/lib/commonlibf4/include/RE/A/AITimer.h)

### `RE::AITimer`

- [ ] `fTimer` — `static float ()`

</details>

<details>
<summary><code>RE/A/ActiveEffect.h</code></summary>

## [`RE/A/ActiveEffect.h`](../native/lib/commonlibf4/include/RE/A/ActiveEffect.h)

### `RE::ActiveEffect`

- [ ] `CheckDisplacementSpellOnTarget` — `bool ()`

</details>

<details>
<summary><code>RE/A/ActiveEffectReferenceEffectController.h</code></summary>

## [`RE/A/ActiveEffectReferenceEffectController.h`](../native/lib/commonlibf4/include/RE/A/ActiveEffectReferenceEffectController.h)

### `RE::ActiveEffectReferenceEffectController`

- [ ] `EffectShouldFaceTarget` — `virtual bool ()`
- [ ] `GetAllowNo3D` — `virtual bool ()`
- [ ] `GetEffectPersists` — `virtual bool ()`
- [ ] `GetElapsedTime` — `virtual float ()`
- [ ] `GetFacingTarget` — `virtual TESObjectREFR *()`
- [ ] `GetGoryVisuals` — `virtual bool ()`
- [ ] `GetHitEffectArt` — `virtual BGSArtObject *()`
- [ ] `GetHitEffectShader` — `virtual TESEffectShader *()`
- [ ] `GetManagerHandlesSaveLoad` — `virtual bool ()`
- [ ] `GetNoInitialFlare` — `virtual bool ()`
- [ ] `GetScale` — `virtual float ()`
- [ ] `GetSourcePosition` — `virtual const NiPoint3 &()`
- [ ] `GetTargetReference` — `virtual TESObjectREFR *()`
- [ ] `GetUseSourcePosition` — `virtual bool ()`
- [ ] `GetWindPoint` — `virtual const NiPoint3 &()`
- [ ] `HandleEvent` — `virtual void (const BSFixedString &)`
- [ ] `LoadGame` — `virtual void (BGSLoadGameBuffer *)`
- [ ] `RemoveHitEffect` — `virtual void (ReferenceEffect *)`
- [ ] `SaveGame` — `virtual void (BGSSaveGameBuffer *)`
- [ ] `SetWindPoint` — `virtual void (const NiPoint3 &)`
- [ ] `SwitchAttachedRoot` — `virtual void (NiNode *, NiNode *)`

</details>

<details>
<summary><code>RE/A/Actor.h</code></summary>

## [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)

### `RE::Actor`

- [ ] `AddPerk` — `void (BGSPerk *, std::uint8_t)`
- [ ] `ApplyPerksFromBase` — `virtual void ()`
- [ ] `AttachArrow` — `virtual void (const BSTSmartPointer<BipedAnim> &, BGSEquipIndex)`
- [ ] `CalculateCachedOwnerIsInCombatantFaction` — `virtual bool () const`
- [ ] `CalculateCachedOwnerIsNPC` — `virtual bool () const`
- [ ] `CalculateCachedOwnerIsUndead` — `virtual bool () const`
- [ ] `CalculateDetectionFormula` — `void (Actor *, DetectionData *)`
- [ ] `CalculateLOSLocation` — `virtual NiPoint3 (ACTOR_LOS_LOCATION) const`
- [ ] `CanUseIdle` — `bool (TESIdleForm *) const`
- [ ] `CheckCast` — `virtual bool (MagicItem *, bool, MagicSystem::CannotCastReason *)`
- [ ] `CheckClampDamageModifier` — `virtual float (ActorValueInfo &, float)`
- [ ] `CheckTempModifiers` — `virtual void ()`
- [ ] `CheckValidTarget` — `virtual bool (TESObjectREFR &) const`
- [ ] `ClearAttackStates` — `void ()`
- [ ] `ComputeMotionFeedbackSpeedAndDirection` — `virtual bool (const ActorMotionFeedbackData &, float, ActorMotionFeedbackOutput &)`
- [ ] `CreateActorMover` — `virtual void ()`
- [ ] `CreateMovementController` — `virtual void ()`
- [ ] `DestroyActorMover` — `virtual void ()`
- [ ] `DetachArrow` — `virtual void (const BSTSmartPointer<BipedAnim> &, BGSEquipIndex)`
- [ ] `DoHitMe` — `void (const HitData *)`
- [ ] `DoReparentWeapon` — `virtual void (const TESObjectWEAP *, BGSEquipIndex, bool)`
- [ ] `DrawWeaponMagicHands` — `virtual void (bool)`
- [ ] `DrinkPotion` — `virtual bool (AlchemyItem *, std::uint32_t)`
- [ ] `DropObject` — `virtual ObjectRefHandle (const BGSObjectInstance &, BSTSmallArray<std::uint32_t, 4> *, std::int32_t, const NiPoint3 *, const NiPoint3 *)`
- [ ] `EndDialogue` — `virtual void ()`
- [ ] `EndInterruptPackage` — `void (bool)`
- [ ] `ExitCover` — `void ()`
- [ ] `ForEachPerkEntry` — `virtual void (std::uint8_t, PerkEntryVisitor &) const`
- [ ] `ForceDetect` — `void (Actor *, bool, float)`
- [ ] `Get3DUpdateFlag` — `virtual bool (RESET_3D_FLAGS) const`
- [ ] `GetAcrobatics` — `virtual float () const`
- [ ] `GetAimVector` — `void (NiPoint3 &)`
- [ ] `GetAlpha` — `virtual float ()`
- [ ] `GetAnimationCanBeInterpolated` — `virtual bool () const`
- [ ] `GetBodyPartData` — `BGSBodyPartData *()`
- [ ] `GetCannibal` — `virtual bool ()`
- [ ] `GetClosestBone` — `NiAVObject *(NiPoint3, NiPoint3)`
- [ ] `GetCollisionFilter` — `CFilter ()`
- [ ] `GetCombatGroup` — `virtual CombatGroup *() const`
- [ ] `GetCombatStyle` — `TESCombatStyle *()`
- [ ] `GetCrimeGoldValue` — `virtual std::uint32_t (const TESFaction *) const`
- [ ] `GetCrimeTrackingFaction` — `TESFaction *()`
- [ ] `GetCurrentAmmo` — `TESAmmo *(BGSEquipIndex) const`
- [ ] `GetCurrentCollisionGroup` — `std::uint32_t ()`
- [ ] `GetCurrentEyeLevel` — `virtual float () const`
- [ ] `GetCurrentFireLocation` — `bool (BGSEquipIndex, NiPoint3 &)`
- [ ] `GetDesiredSpeed` — `float ()`
- [ ] `GetEquippedItem` — `BGSObjectInstance *(BGSObjectInstance *, BGSEquipIndex)`
- [ ] `GetEyeAngles` — `virtual void (float &, float &) const`
- [ ] `GetEyeHeading` — `virtual float () const`
- [ ] `GetEyeVector` — `virtual void (NiPoint3 &, NiPoint3 &, bool) const`
- [ ] `GetGhost` — `bool ()`
- [ ] `GetHeading` — `virtual float () const`
- [ ] `GetHostileToActor` — `bool (Actor *)`
- [ ] `GetLevel` — `std::int16_t ()`
- [ ] `GetMobilityCrippled` — `std::uint8_t ()`
- [ ] `GetMountHandle` — `ActorHandle ()`
- [ ] `GetNPC` — `TESNPC *() const noexcept`
- [ ] `GetPerkRank` — `std::uint8_t (BGSPerk *)`
- [ ] `GetPowerAttackPercent` — `virtual std::uint8_t (POWER_ATTACK_TYPE)`
- [ ] `GetResponseString` — `virtual const BSFixedString &() const`
- [ ] `GetSex` — `SEX ()`
- [ ] `GetSpeakingAnimArchType` — `virtual BGSKeyword *()`
- [ ] `GetUsesAttackPercents` — `virtual bool ()`
- [ ] `GetVampireFeed` — `virtual bool ()`
- [ ] `GoToPrison` — `virtual void (TESFaction *, bool, bool)`
- [ ] `HandleDefaultAnimationSwitch` — `void ()`
- [ ] `HandleHealthDamage` — `virtual void (Actor *, float)`
- [ ] `HandleItemEquip` — `void (bool)`
- [ ] `HasBeenAttacked` — `virtual bool ()`
- [ ] `HasObjects` — `bool (TESBoundObject *, PACKAGE_OBJECT_TYPE, std::int32_t, std::uint32_t, PACKAGE_OBJECT_TYPE &)`
- [ ] `HasPerkEntries` — `virtual bool (std::uint8_t) const`
- [ ] `InitiateCannibalPackage` — `virtual void (Actor *)`
- [ ] `InitiateDialogue` — `virtual bool (Actor *, PackageLocation *, PackageLocation *)`
- [ ] `InitiateDoNothingPackage` — `void ()`
- [ ] `InitiateFlee` — `virtual void (TESObjectREFR *, bool, bool, bool, TESObjectCELL *, TESObjectREFR *, float, float)`
- [ ] `InitiateGetUpPackage` — `virtual void ()`
- [ ] `InitiateVampireFeedPackage` — `virtual void (Actor *, TESObjectREFR *)`
- [ ] `IsAtPoint` — `virtual bool (const NiPoint3 &, float, bool, bool)`
- [ ] `IsCrippled` — `bool ()`
- [ ] `IsFollowing` — `bool ()`
- [ ] `IsInCombat` — `virtual bool () const`
- [ ] `IsInFaction` — `virtual bool (const TESFaction *) const`
- [ ] `IsJumping` — `bool ()`
- [ ] `IsPathValid` — `bool ()`
- [ ] `IsPathing` — `bool ()`
- [ ] `IsPathingComplete` — `bool ()`
- [ ] `IsPowerAttackCoolingDown` — `virtual bool () const`
- [ ] `IsQuadruped` — `bool ()`
- [ ] `IsSneaking` — `bool ()`
- [ ] `IsVisible` — `bool () const`
- [ ] `KillDying` — `virtual void ()`
- [ ] `KillImpl` — `virtual void (Actor *, float, bool, bool)`
- [ ] `ModCrimeGoldValue` — `virtual std::uint32_t (TESFaction *, bool, std::int32_t)`
- [ ] `ModifyMovementData` — `virtual void (float, NiPoint3 &, NiPoint3 &)`
- [ ] `Move` — `bhkCharacterController *(float, NiPoint3, bool)`
- [ ] `PayFine` — `virtual void (TESFaction *, bool, bool)`
- [ ] `PerformAction` — `bool (BGSAction *, TESObjectREFR *)`
- [ ] `PickUpObject` — `virtual void (TESObjectREFR *, std::int32_t, bool)`
- [ ] `PlayPickUpSound` — `virtual void (TESBoundObject *, bool, bool)`
- [ ] `PlaySoundByEditorName` — `BSSoundHandle &(BSSoundHandle &, const char *, bool, std::uint32_t) const`
- [ ] `PotentiallyFixRagdollState` — `virtual void ()`
- [ ] `PrecacheData` — `virtual void ()`
- [ ] `ProcessTracking` — `virtual void (float, NiAVObject *)`
- [ ] `PutActorInChairBedQuick` — `virtual bool (TESObjectREFR *, std::uint32_t)`
- [ ] `PutActorOnMountQuick` — `virtual bool ()`
- [ ] `PutCreatedPackage` — `virtual void (TESPackage *, bool, bool, bool)`
- [ ] `QLastRiddenMount` — `virtual ActorHandle () const`
- [ ] `QSpeakingDone` — `virtual bool () const`
- [ ] `ReloadWeapon` — `virtual bool (const BGSObjectInstanceT<TESObjectWEAP> &, BGSEquipIndex)`
- [ ] `RemoveCrimeGoldValue` — `virtual void (TESFaction *, bool, std::int32_t)`
- [ ] `RemovePerk` — `void (BGSPerk *)`
- [ ] `Reset3D` — `void (bool, std::uint32_t, bool, std::uint32_t)`
- [ ] `ResetHavokPhysics` — `virtual void ()`
- [ ] `Resurrect` — `virtual void (bool, bool)`
- [ ] `RewardExperience` — `void (float, bool, TESObjectREFR *, TESObjectREFR *)`
- [ ] `SPECIALModifiedCallback` — `void (const ActorValueInfo *, float, float)`
- [ ] `ServePrisonTime` — `virtual void ()`
- [ ] `SetActorStartingPosition` — `virtual void ()`
- [ ] `SetAlpha` — `virtual void (float)`
- [ ] `SetAvoidanceDisabled` — `virtual void (bool)`
- [ ] `SetBeenAttacked` — `virtual void (bool)`
- [ ] `SetCannibal` — `virtual void (bool)`
- [ ] `SetCombatGroup` — `virtual void (CombatGroup *)`
- [ ] `SetCrimeGoldValue` — `virtual void (TESFaction *, bool, std::uint32_t)`
- [ ] `SetCurrentAmmo` — `void (BGSEquipIndex, TESAmmo *)`
- [ ] `SetCurrentAmmoCount` — `void (BGSEquipIndex, std::uint32_t)`
- [ ] `SetGunState` — `void (GUN_STATE, bool)`
- [ ] `SetHeading` — `void (float)`
- [ ] `SetInDialoguewithPlayer` — `virtual void (bool)`
- [ ] `SetLastRiddenMount` — `virtual void (ActorHandle)`
- [ ] `SetLifeState` — `virtual void (ACTOR_LIFE_STATE)`
- [ ] `SetPosition` — `virtual void (const NiPoint3 &, bool)`
- [ ] `SetRefraction` — `virtual void (bool, float)`
- [ ] `SetSneaking` — `virtual bool (bool)`
- [ ] `SetSpeakingDone` — `virtual void (bool)`
- [ ] `SetUpTalkingActivatorActor` — `virtual Actor *(Actor *, Actor *&)`
- [ ] `SetVampireFeed` — `virtual void (bool)`
- [ ] `ShouldDoCharacterUpdate` — `virtual bool () const`
- [ ] `ShouldHandleEquipNow` — `virtual bool () const`
- [ ] `ShouldPivotToFaceCamera` — `virtual bool () const`
- [ ] `ShouldRespondToActorCollision` — `virtual bool (const MovementMessageActorCollision &, const BSPointerHandleSmartPointer<BSPointerHandleManagerInterface<Actor, HandleManager>> &) const`
- [ ] `StartPowerAttackCoolDown` — `virtual void ()`
- [ ] `StopCombat` — `virtual void ()`
- [ ] `StopInteractingQuick` — `void (bool, bool, bool)`
- [ ] `TrespassAlarm` — `void (TESObjectREFR *, TESForm *, std::int32_t)`
- [ ] `UnequipObject` — `void (TESBoundObject *, ObjectEquipParams)`
- [ ] `Update` — `virtual void (float)`
- [ ] `UpdateActor3DPosition` — `virtual void ()`
- [ ] `UpdateAlpha` — `virtual void ()`
- [ ] `UpdateCharacterControllerSimulationSettings` — `virtual void (bhkCharacterController &)`
- [ ] `UpdateCombat` — `virtual void ()`
- [ ] `UpdateCombatControllerSettings` — `virtual void ()`
- [ ] `UpdateFadeSettings` — `virtual void (bhkCharacterController *)`
- [ ] `UpdateFeedbackGraphSpeedAndDirection` — `virtual bool (const ActorMotionFeedbackOutput &)`
- [ ] `UpdateMotionDrivenState` — `virtual void ()`
- [ ] `UpdateNoAI` — `virtual void (float)`
- [ ] `UpdateNonRenderSafe` — `virtual void (float)`
- [ ] `UpdateSprinting` — `void ()`
- [ ] `UpdateVoiceTimer` — `void (bool)`
- [ ] `UseAmmo` — `virtual std::uint32_t (const BGSObjectInstanceT<TESObjectWEAP> &, BGSEquipIndex, std::uint32_t)`
- [ ] `UseSkill` — `virtual void (ActorValueInfo *, float, TESForm *)`
- [ ] `ValidateNewPath` — `virtual void (const MovementMessageNewPath &)`
- [ ] `WeaponSwingCallBack` — `virtual void (BGSEquipIndex)`
- [ ] `WornArmorChanged` — `virtual void (const BGSObjectInstance &)`

</details>

<details>
<summary><code>RE/A/ActorEquipManager.h</code></summary>

## [`RE/A/ActorEquipManager.h`](../native/lib/commonlibf4/include/RE/A/ActorEquipManager.h)

### `RE::ActorEquipManager`

- [ ] `EquipObject` — `bool (Actor *, const BGSObjectInstance &, std::uint32_t, std::uint32_t, const BGSEquipSlot *, bool, bool, bool, bool, bool)`
- [ ] `GetSingleton` — `static ActorEquipManager *()`
- [ ] `UnequipItem` — `void (Actor *, const EquippedItem *, bool)`
- [ ] `UnequipObject` — `bool (Actor *, const BGSObjectInstance *, std::uint32_t, const BGSEquipSlot *, std::uint32_t, bool, bool, bool, bool, const BGSEquipSlot *)`

</details>

<details>
<summary><code>RE/A/ActorPackageData.h</code></summary>

## [`RE/A/ActorPackageData.h`](../native/lib/commonlibf4/include/RE/A/ActorPackageData.h)

### `RE::ActorPackageData`

- [ ] `ClearProcedureExecState` — `virtual void ()`
- [ ] `GetPackageType` — `virtual PTYPE ()`
- [ ] `GetProcedureExecState` — `virtual IProcedureTreeExecState *()`
- [ ] `InitLoadGame` — `virtual void (ActorPackageLoadFormBuffer *)`
- [ ] `LoadGame` — `virtual void (ActorPackageLoadFormBuffer *)`
- [ ] `ResetPackData` — `virtual void (TESPackage *)`
- [ ] `SaveGame` — `virtual void (BGSSaveFormBuffer *)`
- [ ] `SetProcedureExecState` — `virtual void (IProcedureTreeExecState &)`

</details>

<details>
<summary><code>RE/A/ActorState.h</code></summary>

## [`RE/A/ActorState.h`](../native/lib/commonlibf4/include/RE/A/ActorState.h)

### `RE::ActorState`

- [ ] `DoGetSitSleepState` — `virtual SIT_SLEEP_STATE () const`
- [ ] `DoSetSitSleepState` — `virtual bool (SIT_SLEEP_STATE)`
- [ ] `GetWeaponMagicDrawn` — `bool () const noexcept`
- [ ] `IsSwimming` — `bool () const noexcept`
- [ ] `SetInIronSightsImpl` — `virtual bool (bool)`
- [ ] `SetReloadingImpl` — `virtual void (bool)`
- [ ] `SetWeaponMagicDrawn` — `virtual bool (bool)`
- [ ] `SetWeaponState` — `virtual bool (WEAPON_STATE)`

</details>

<details>
<summary><code>RE/A/ActorUtils.h</code></summary>

## [`RE/A/ActorUtils.h`](../native/lib/commonlibf4/include/RE/A/ActorUtils.h)

### `RE::ActorUtils`

- [ ] `GetEquippedArmorDamageResistance` — `float (Actor *, const ActorValueInfo *)`

### `RE::ActorUtils::ArmorRatingVisitorBase`

- [ ] `PostProcess` — `virtual void (TESBoundObject *)`
- [ ] `ShouldProcess` — `virtual bool (TESBoundObject *)`
- [ ] `operator()` — `std::int64_t (const BGSInventoryItem *, std::uint32_t)`

</details>

<details>
<summary><code>RE/A/ActorValue.h</code></summary>

## [`RE/A/ActorValue.h`](../native/lib/commonlibf4/include/RE/A/ActorValue.h)

### `RE::ActorValue`

- [ ] `GetSingleton` — `static ActorValue *()`

</details>

<details>
<summary><code>RE/A/ActorValueOwner.h</code></summary>

## [`RE/A/ActorValueOwner.h`](../native/lib/commonlibf4/include/RE/A/ActorValueOwner.h)

### `RE::ActorValueOwner`

- [ ] `GetActorValue` — `virtual float (const ActorValueInfo &) const`
- [ ] `GetBaseActorValue` — `virtual float (const ActorValueInfo &) const`
- [ ] `GetIsPlayerOwner` — `virtual bool () const`
- [ ] `GetModifier` — `virtual float (ACTOR_VALUE_MODIFIER, const ActorValueInfo &) const`
- [ ] `GetPermanentActorValue` — `virtual float (const ActorValueInfo &) const`
- [ ] `ModActorValue` — `virtual void (ACTOR_VALUE_MODIFIER, const ActorValueInfo &, float)`
- [ ] `ModBaseActorValue` — `virtual void (const ActorValueInfo &, float)`
- [ ] `RestoreActorValue` — `virtual void (const ActorValueInfo &, float)`
- [ ] `SetActorValue` — `virtual void (const ActorValueInfo &, float)`
- [ ] `SetBaseActorValue` — `virtual void (const ActorValueInfo &, float)`

</details>

<details>
<summary><code>RE/A/AnimationSystemUtils.h</code></summary>

## [`RE/A/AnimationSystemUtils.h`](../native/lib/commonlibf4/include/RE/A/AnimationSystemUtils.h)

### `RE::AnimationSystemUtils`

- [ ] `WillEventChangeState` — `bool (const TESObjectREFR &, const BSFixedString &)`

</details>

<details>
<summary><code>RE/A/ApplyChangesFunctor.h</code></summary>

## [`RE/A/ApplyChangesFunctor.h`](../native/lib/commonlibf4/include/RE/A/ApplyChangesFunctor.h)

### `RE::ApplyChangesFunctor`

- [ ] `WriteDataImpl` — `virtual void (TESBoundObject &, BGSInventoryItem::Stack &)`

</details>

<details>
<summary><code>RE/A/ApplyColorUpdateEvent.h</code></summary>

## [`RE/A/ApplyColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/A/ApplyColorUpdateEvent.h)

### `RE::ApplyColorUpdateEvent`

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/A/AttachTechniqueInput.h</code></summary>

## [`RE/A/AttachTechniqueInput.h`](../native/lib/commonlibf4/include/RE/A/AttachTechniqueInput.h)

### `RE::BSAttachTechniques::AttachTechniqueInput`

- [ ] `Clear` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BGSAnimationSystemUtils.h</code></summary>

## [`RE/B/BGSAnimationSystemUtils.h`](../native/lib/commonlibf4/include/RE/B/BGSAnimationSystemUtils.h)

### `RE::BGSAnimationSystemUtils`

- [ ] `GetActiveSyncInfo` — `bool (const IAnimationGraphManagerHolder *, ActiveSyncInfo &)`
- [ ] `InitializeActorInstant` — `bool (Actor &, bool)`
- [ ] `IsActiveGraphInTransition` — `bool (const TESObjectREFR *)`

</details>

<details>
<summary><code>RE/B/BGSAttachParentArray.h</code></summary>

## [`RE/B/BGSAttachParentArray.h`](../native/lib/commonlibf4/include/RE/B/BGSAttachParentArray.h)

### `RE::BGSAttachParentArray`

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *, TESForm *)`
- [ ] `GetFormComponentType` — `virtual std::uint32_t () const`
- [ ] `InitializeDataComponent` — `virtual void ()`
- [ ] `SetParentGroupNumber` — `void (BGSKeyword *, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSAudio.h</code></summary>

## [`RE/B/BGSAudio.h`](../native/lib/commonlibf4/include/RE/B/BGSAudio.h)

### `RE::BGSAudio`

- [ ] `GetSoundDescriptor` — `static BGSSoundDescriptorForm *(const char *)`
- [ ] `GetUIOutputModel` — `static const BGSSoundOutput *()`

</details>

<details>
<summary><code>RE/B/BGSBaseAlias.h</code></summary>

## [`RE/B/BGSBaseAlias.h`](../native/lib/commonlibf4/include/RE/B/BGSBaseAlias.h)

### `RE::BGSBaseAlias`

- [ ] `ClearExternalQuest` — `virtual void ()`
- [ ] `GetLinkedAlias` — `virtual BGSBaseAlias *() const`
- [ ] `InitItem` — `virtual void ()`
- [ ] `IsQuestObject` — `bool () const noexcept`
- [ ] `Load` — `virtual bool ()`
- [ ] `QExternalQuest` — `virtual TESQuest *() const`
- [ ] `QType` — `virtual const BSFixedString &() const`
- [ ] `UpdateFromExternalAlias` — `virtual void () const`

</details>

<details>
<summary><code>RE/B/BGSBipedObjectForm.h</code></summary>

## [`RE/B/BGSBipedObjectForm.h`](../native/lib/commonlibf4/include/RE/B/BGSBipedObjectForm.h)

### `RE::BGSBipedObjectForm`

- [ ] `FillsBipedSlot` — `virtual bool (std::int32_t) const`

</details>

<details>
<summary><code>RE/B/BGSCharacterTint.h</code></summary>

## [`RE/B/BGSCharacterTint.h`](../native/lib/commonlibf4/include/RE/B/BGSCharacterTint.h)

### `RE::BGSCharacterTint::Entry`

- [ ] `CopyData` — `virtual bool (const Entry)`
- [ ] `GetIsIdentical` — `virtual bool (const Entry *)`
- [ ] `GetMatchesTemplateDefault` — `virtual bool (const Template::Entry *)`
- [ ] `GetType` — `virtual EntryType ()`
- [ ] `SetFromTemplateDefault` — `virtual bool (const Template::Entry *)`

### `RE::BGSCharacterTint::Template::Entry`

- [ ] `CopyData` — `virtual void (BGSCharacterTint::Template::Entry *)`
- [ ] `GetDefaultValue` — `virtual float ()`
- [ ] `InitItem` — `virtual void (TESForm *)`
- [ ] `LoadImpl` — `virtual void (TESFile *)`

</details>

<details>
<summary><code>RE/B/BGSConstructibleObject.h</code></summary>

## [`RE/B/BGSConstructibleObject.h`](../native/lib/commonlibf4/include/RE/B/BGSConstructibleObject.h)

### `RE::BGSConstructibleObject`

- [ ] `GetCreatedItem` — `TESForm *() const noexcept`
- [ ] `GetWorkshopPriority` — `std::uint16_t () const noexcept`
- [ ] `PlayerPassesConditions` — `bool ()`

</details>

<details>
<summary><code>RE/B/BGSCraftItemEvent.h</code></summary>

## [`RE/B/BGSCraftItemEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSCraftItemEvent.h)

### `RE::BGSCraftItemEvent`

- [ ] `EVENT_INDEX` — `static std::uint32_t ()`

</details>

<details>
<summary><code>RE/B/BGSCreatedObjectManager.h</code></summary>

## [`RE/B/BGSCreatedObjectManager.h`](../native/lib/commonlibf4/include/RE/B/BGSCreatedObjectManager.h)

### `RE::BGSCreatedObjectManager`

- [ ] `DecrementRef` — `void (AlchemyItem *)`
- [ ] `GetSingleton` — `static BGSCreatedObjectManager *()`
- [ ] `IncrementRef` — `void (AlchemyItem *)`

### `RE::BGSCreatedObjectManager::BSTCreatedObjectSmartPointerPolicy<T>`

- [ ] `Acquire` — `static void (T *)`
- [ ] `Release` — `static void (T *)`

</details>

<details>
<summary><code>RE/B/BGSDefaultObject.h</code></summary>

## [`RE/B/BGSDefaultObject.h`](../native/lib/commonlibf4/include/RE/B/BGSDefaultObject.h)

### `RE::BGSDefaultObject`

- [ ] `GetForm` — `template: T *()`
- [ ] `GetSingleton` — `static BSTArray<BGSDefaultObject *> *()`

</details>

<details>
<summary><code>RE/B/BGSDefaultObjectManager.h</code></summary>

## [`RE/B/BGSDefaultObjectManager.h`](../native/lib/commonlibf4/include/RE/B/BGSDefaultObjectManager.h)

### `RE::BGSDefaultObjectManager`

- [ ] `GetDefaultObject` — `TESForm *(DEFAULT_OBJECT) const noexcept`
- [ ] `GetDefaultObject` — `template: T *(DEFAULT_OBJECT) const`
- [ ] `GetSingleton` — `static BGSDefaultObjectManager *()`

</details>

<details>
<summary><code>RE/B/BGSDynamicPersistenceManager.h</code></summary>

## [`RE/B/BGSDynamicPersistenceManager.h`](../native/lib/commonlibf4/include/RE/B/BGSDynamicPersistenceManager.h)

### `RE::BGSDynamicPersistenceManager`

- [ ] `DemoteReference` — `bool (TESObjectREFR *, TESForm *, bool)`
- [ ] `GetSingleton` — `static BGSDynamicPersistenceManager *()`
- [ ] `PromoteReference` — `bool (TESObjectREFR *, TESForm *)`

</details>

<details>
<summary><code>RE/B/BGSEncounterZone.h</code></summary>

## [`RE/B/BGSEncounterZone.h`](../native/lib/commonlibf4/include/RE/B/BGSEncounterZone.h)

### `RE::BGSEncounterZone`

- [ ] `IsWorkshop` — `bool () const noexcept`
- [ ] `NeverResets` — `bool () const noexcept`
- [ ] `SetDetachTime` — `void (std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSEntryPoint.h</code></summary>

## [`RE/B/BGSEntryPoint.h`](../native/lib/commonlibf4/include/RE/B/BGSEntryPoint.h)

### `RE::BGSEntryPoint`

- [ ] `HandleEntryPoint` — `template: void (ENTRY_POINT, Actor *, Args...)`

</details>

<details>
<summary><code>RE/B/BGSEquipType.h</code></summary>

## [`RE/B/BGSEquipType.h`](../native/lib/commonlibf4/include/RE/B/BGSEquipType.h)

### `RE::BGSEquipType`

- [ ] `GetEquipSlot` — `virtual BGSEquipSlot *(const TBO_InstanceData *) const`
- [ ] `SetEquipSlot` — `virtual void (BGSEquipSlot *)`

</details>

<details>
<summary><code>RE/B/BGSHackTerminal.h</code></summary>

## [`RE/B/BGSHackTerminal.h`](../native/lib/commonlibf4/include/RE/B/BGSHackTerminal.h)

### `RE::BGSHackTerminal`

- [ ] `EVENT_INDEX` — `static std::uint32_t ()`

</details>

<details>
<summary><code>RE/B/BGSHeadPart.h</code></summary>

## [`RE/B/BGSHeadPart.h`](../native/lib/commonlibf4/include/RE/B/BGSHeadPart.h)

### `RE::BGSHeadPart`

- [ ] `IsExtraPart` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/B/BGSInventoryInterface.h</code></summary>

## [`RE/B/BGSInventoryInterface.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryInterface.h)

### `RE::BGSInventoryInterface`

- [ ] `ForceMergeStacks` — `bool (const std::uint32_t &)`
- [ ] `GetSingleton` — `static BGSInventoryInterface *()`
- [ ] `RequestInventoryItem` — `const BGSInventoryItem *(const std::uint32_t &) const`

</details>

<details>
<summary><code>RE/B/BGSInventoryItem.h</code></summary>

## [`RE/B/BGSInventoryItem.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryItem.h)

### `RE::BGSInventoryItem`

- [ ] `FindAndWriteStackData` — `bool (StackDataCompareFunctor &, StackDataWriteFunctor &, bool, ObjectRefHandle)`
- [ ] `GetCount` — `std::uint32_t () const noexcept`
- [ ] `GetDisplayFullName` — `const char *(const ExtraDataList *) const`
- [ ] `GetDisplayFullName` — `const char *(std::uint32_t) const`
- [ ] `GetExtraDataAt` — `ExtraDataList (std::uint32_t)`
- [ ] `GetInstanceData` — `TBO_InstanceData *(std::uint32_t) const`
- [ ] `GetInventoryValue` — `std::int32_t (std::uint32_t, bool) const`
- [ ] `GetStackByID` — `Stack *(std::uint32_t) const`
- [ ] `GetStackCount` — `int64_t ()`
- [ ] `GetTotalWeight` — `float ()`
- [ ] `IsEquipped` — `bool (std::uint32_t)`
- [ ] `IsQuestObject` — `bool (std::uint32_t)`
- [ ] `MergeStacks` — `void ()`

### `RE::BGSInventoryItem::CheckExtraDataFunctor`

- [ ] `CompareData` — `virtual bool (const BGSInventoryItem::Stack &)`

### `RE::BGSInventoryItem::CheckStackIDFunctor`

- [ ] `CompareData` — `virtual bool (const BGSInventoryItem::Stack &)`

### `RE::BGSInventoryItem::ModifyModDataFunctor`

- [ ] `WriteDataImpl` — `virtual void (TESBoundObject &, BGSInventoryItem::Stack &)`

### `RE::BGSInventoryItem::SetHealthFunctor`

- [ ] `WriteDataImpl` — `virtual void (TESBoundObject &, BGSInventoryItem::Stack &)`

### `RE::BGSInventoryItem::Stack`

- [ ] `GetCount` — `std::uint32_t () const noexcept`
- [ ] `IsEquipped` — `bool () const noexcept`

### `RE::BGSInventoryItem::StackDataCompareFunctor`

- [ ] `CompareData` — `virtual bool (const BGSInventoryItem::Stack &)`
- [ ] `UseDefaultStackIfNoMatch` — `virtual bool () const`

### `RE::BGSInventoryItem::StackDataWriteFunctor`

- [ ] `WriteDataImpl` — `virtual void (TESBoundObject &, BGSInventoryItem::Stack &)`

</details>

<details>
<summary><code>RE/B/BGSInventoryList.h</code></summary>

## [`RE/B/BGSInventoryList.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryList.h)

### `RE::BGSInventoryList`

- [ ] `AddItem2` — `void (TESBoundObject *, std::uint32_t, ExtraDataList *, std::uint16_t) noexcept`
- [ ] `AddItem2` — `void (TESBoundObject *, std::uint32_t, std::uint16_t) noexcept`
- [ ] `BuildFromContainer` — `void (const TESContainer *)`
- [ ] `Clear` — `void () noexcept`
- [ ] `FindAndWriteStackDataForItem` — `void (TESBoundObject *, BGSInventoryItem::StackDataCompareFunctor &, BGSInventoryItem::StackDataWriteFunctor &, bool (*)(TESBoundObject *, TESBoundObject *), bool)`
- [ ] `FindItemIndex` — `std::uint32_t (TESBoundObject *) const noexcept`
- [ ] `ForEachStack` — `void (std::function<bool (BGSInventoryItem &)>, std::function<bool (BGSInventoryItem &, BGSInventoryItem::Stack &)>)`
- [ ] `GetItemCount` — `std::uint32_t (TESBoundObject *) const noexcept`
- [ ] `GetQuestItemCount` — `std::uint32_t (TESBoundObject *) const noexcept`
- [ ] `RemoveItem1` — `void (TESBoundObject *, std::uint32_t, bool) noexcept`
- [ ] `RemoveItem1` — `void (TESBoundObject *, std::uint32_t, std::uint32_t, bool) noexcept`
- [ ] `StandardObjectCompareCallbackFn` — `static bool (TESBoundObject *, TESBoundObject *)`

</details>

<details>
<summary><code>RE/B/BGSKeyword.h</code></summary>

## [`RE/B/BGSKeyword.h`](../native/lib/commonlibf4/include/RE/B/BGSKeyword.h)

### `RE::BGSKeyword`

- [ ] `GetIndexForTypedKeyword` — `static uint16_t (const BGSKeyword *, KeywordType)`
- [ ] `GetTypedKeywordByIndex` — `static BGSKeyword *(KeywordType, std::uint16_t)`
- [ ] `GetTypedKeywords` — `static auto () -> std::optional<std::span<BSTArray<BGSKeyword *>, std::to_underlying(KeywordType::kTotal)>>`

</details>

<details>
<summary><code>RE/B/BGSKeywordForm.h</code></summary>

## [`RE/B/BGSKeywordForm.h`](../native/lib/commonlibf4/include/RE/B/BGSKeywordForm.h)

### `RE::BGSKeywordForm`

- [ ] `AddKeyword` — `void (BGSKeyword *)`
- [ ] `AddKeywords` — `bool (const std::vector<BGSKeyword *> &)`
- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CollectAllKeywords` — `virtual void (BSScrapArray<const BGSKeyword *> &, const TBO_InstanceData *) const`
- [ ] `ContainsKeywordString` — `bool (std::string_view) const`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CopyKeywords` — `void (const std::vector<BGSKeyword *> &)`
- [ ] `ForEachKeyword` — `void (std::function<BSContainer::ForEachResult (BGSKeyword *)>) const`
- [ ] `GetDefaultKeyword` — `virtual BGSKeyword *() const`
- [ ] `GetKeywordAt` — `std::optional<BGSKeyword *> (std::uint32_t) const`
- [ ] `GetKeywordIndex` — `std::optional<std::uint32_t> (BGSKeyword *) const`
- [ ] `GetNumKeywords` — `std::uint32_t () const`
- [ ] `HasKeyword` — `virtual bool (const BGSKeyword *, const TBO_InstanceData *) const`
- [ ] `HasKeywordID` — `bool (TESFormID) const`
- [ ] `HasKeywordString` — `bool (std::string_view) const`
- [ ] `InitComponent` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`
- [ ] `RemoveKeyword` — `void (BGSKeyword *)`
- [ ] `RemoveKeywords` — `bool (const std::vector<BGSKeyword *> &)`

</details>

<details>
<summary><code>RE/B/BGSListForm.h</code></summary>

## [`RE/B/BGSListForm.h`](../native/lib/commonlibf4/include/RE/B/BGSListForm.h)

### `RE::BGSListForm`

- [ ] `AddScriptAddedForm` — `void (TESForm *)`
- [ ] `ContainsItem` — `bool (const TESForm *) const noexcept`
- [ ] `ForEachForm` — `void (std::function<BSContainer::ForEachResult (TESForm *)>) const`
- [ ] `GetItemIndex` — `std::optional<std::uint32_t> (const TESForm &) const noexcept`

</details>

<details>
<summary><code>RE/B/BGSLoadGameBuffer.h</code></summary>

## [`RE/B/BGSLoadGameBuffer.h`](../native/lib/commonlibf4/include/RE/B/BGSLoadGameBuffer.h)

### `RE::BGSLoadGameBuffer`

- [ ] `GetVersion` — `virtual std::uint8_t ()`
- [ ] `LoadDataEndian` — `void (void *, std::uint32_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSLocalizedString.h</code></summary>

## [`RE/B/BGSLocalizedString.h`](../native/lib/commonlibf4/include/RE/B/BGSLocalizedString.h)

### `RE::BGSLocalizedString`

- [ ] `c_str` — `const_pointer () const noexcept`
- [ ] `data` — `const_pointer () const noexcept`
- [ ] `empty` — `bool () const noexcept`
- [ ] `length` — `size_type () const noexcept`
- [ ] `operator basic_string_view` — `std::basic_string_view<value_type> () const`
- [ ] `operator=` — `BGSLocalizedString &(std::basic_string_view<value_type>)`
- [ ] `size` — `size_type () const noexcept`

### `RE::BGSLocalizedStringDL`

- [ ] `GetText` — `BGSLocalizedStrings::ScrapStringBuffer (TESFile &) const`

### `RE::BGSLocalizedStrings::ScrapStringBuffer`

- [ ] `GetString` — `const char *() const noexcept`

### `RE::BSCRC32<BGSLocalizedString>`

- [ ] `operator()` — `std::uint32_t (const BGSLocalizedString &) const noexcept`

</details>

<details>
<summary><code>RE/B/BGSLocation.h</code></summary>

## [`RE/B/BGSLocation.h`](../native/lib/commonlibf4/include/RE/B/BGSLocation.h)

### `RE::BGSLocation`

- [ ] `IsChild` — `bool (const BGSLocation *) const`
- [ ] `IsParent` — `bool (const BGSLocation *) const`

</details>

<details>
<summary><code>RE/B/BGSMessage.h</code></summary>

## [`RE/B/BGSMessage.h`](../native/lib/commonlibf4/include/RE/B/BGSMessage.h)

### `RE::BGSMessage`

- [ ] `AddButton` — `void (MESSAGEBOX_BUTTON *)`
- [ ] `GetConvertedDescription` — `std::uint32_t (BSFixedString &)`

</details>

<details>
<summary><code>RE/B/BGSMessageIcon.h</code></summary>

## [`RE/B/BGSMessageIcon.h`](../native/lib/commonlibf4/include/RE/B/BGSMessageIcon.h)

### `RE::BGSMessageIcon`

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `GetMessageIconTextureName` — `const BSFixedString &() const noexcept`
- [ ] `InitializeDataComponent` — `virtual void ()`
- [ ] `SetMessageIconTextureName` — `void (BSFixedString)`

</details>

<details>
<summary><code>RE/B/BGSMod.h</code></summary>

## [`RE/B/BGSMod.h`](../native/lib/commonlibf4/include/RE/B/BGSMod.h)

### `RE::BGSMod::Attachment`

- [ ] `GetAllLooseMods` — `BSTHashMap<const Mod *, TESObjectMISC *> &()`

### `RE::BGSMod::Attachment::Mod`

- [ ] `FindModsForLooseMod` — `static void (TESObjectMISC *, BSScrapArray<BGSMod::Attachment::Mod *> &)`
- [ ] `GetData` — `void (Data &) const`
- [ ] `GetLooseMod` — `TESObjectMISC *()`
- [ ] `SetLooseMod` — `void (TESObjectMISC *)`

### `RE::BGSMod::Container`

- [ ] `GetData` — `Data *(Data *) const`

### `RE::BGSMod::Template::Items`

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *, TESForm *)`
- [ ] `CreateInstanceDataForObjectAndExtra` — `static void (TESBoundObject &, ExtraDataList &, const INSTANCE_FILTER *, bool)`
- [ ] `GetFormComponentType` — `virtual std::uint32_t () const`
- [ ] `InitComponent` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BGSNote.h</code></summary>

## [`RE/B/BGSNote.h`](../native/lib/commonlibf4/include/RE/B/BGSNote.h)

### `RE::BGSNote`

- [ ] `GetNoteProgram` — `const BSFixedString ()`
- [ ] `GetNoteScene` — `BGSScene *()`
- [ ] `GetNoteSound` — `BGSSoundDescriptorForm *()`
- [ ] `GetNoteTerminal` — `BGSTerminal *()`

</details>

<details>
<summary><code>RE/B/BGSNumericIDIndex.h</code></summary>

## [`RE/B/BGSNumericIDIndex.h`](../native/lib/commonlibf4/include/RE/B/BGSNumericIDIndex.h)

### `RE::BGSNumericIDIndex`

- [ ] `GetNumericID` — `std::uint32_t () const`
- [ ] `IsCreated` — `bool () const noexcept`
- [ ] `IsDefault` — `bool () const noexcept`
- [ ] `SetNumericID` — `void (std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSObjectInstanceExtra.h</code></summary>

## [`RE/B/BGSObjectInstanceExtra.h`](../native/lib/commonlibf4/include/RE/B/BGSObjectInstanceExtra.h)

### `RE::BGSObjectInstanceExtra`

- [ ] `AddMod` — `void (const BGSMod::Attachment::Mod &, std::uint8_t, std::uint8_t, bool)`
- [ ] `AttachModToReference` — `static bool (TESObjectREFR &, BGSMod::Attachment::Mod &, std::uint8_t, std::uint8_t)`
- [ ] `CreateBaseInstanceData` — `void (const TESBoundObject &, BSTSmartPointer<TBO_InstanceData> &) const`
- [ ] `GetIndexData` — `std::span<BGSMod::ObjectIndexData> () const noexcept`
- [ ] `GetNumMods` — `std::uint32_t (bool)`
- [ ] `HasMod` — `bool (const BGSMod::Attachment::Mod &)`
- [ ] `RemoveInvalidMods` — `std::uint32_t (const BGSAttachParentArray *)`
- [ ] `RemoveMod` — `std::uint32_t (const BGSMod::Attachment::Mod *, std::uint8_t)`

</details>

<details>
<summary><code>RE/B/BGSOpenCloseForm.h</code></summary>

## [`RE/B/BGSOpenCloseForm.h`](../native/lib/commonlibf4/include/RE/B/BGSOpenCloseForm.h)

### `RE::BGSOpenCloseForm`

- [ ] `AutoCloseRef` — `static void (const TESObjectREFR *)`
- [ ] `GetOpenState` — `static OPEN_STATE (const TESObjectREFR *)`
- [ ] `HandleCloseFinish` — `virtual void (TESObjectREFR *, TESObjectREFR *)`
- [ ] `HandleCloseStart` — `virtual void (TESObjectREFR *, TESObjectREFR *, bool)`
- [ ] `HandleOpenFinish` — `virtual void (TESObjectREFR *, TESObjectREFR *)`
- [ ] `HandleOpenStart` — `virtual void (TESObjectREFR *, TESObjectREFR *, bool)`
- [ ] `HasOnlyOpenCloseAnims` — `static bool (const TESObjectREFR *)`
- [ ] `IsAnimating` — `static bool (const TESObjectREFR *)`
- [ ] `IsOpenCloseEvent` — `static bool (const BSFixedString &, const bool &)`
- [ ] `IsOpenCloseForm` — `static bool (TESForm *)`
- [ ] `SetOpenState` — `static bool (const TESObjectREFR *, bool, bool)`

</details>

<details>
<summary><code>RE/B/BGSPerkRankArray.h</code></summary>

## [`RE/B/BGSPerkRankArray.h`](../native/lib/commonlibf4/include/RE/B/BGSPerkRankArray.h)

### `RE::BGSPerkRankArray`

- [ ] `AllocatePerkRankArray` — `void (std::uint32_t)`
- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `ClearPerks` — `void (bool)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `InitComponent` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BGSPickLockEvent.h</code></summary>

## [`RE/B/BGSPickLockEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSPickLockEvent.h)

### `RE::BGSPickLockEvent`

- [ ] `EVENT_INDEX` — `static std::uint32_t ()`

</details>

<details>
<summary><code>RE/B/BGSPreloadable.h</code></summary>

## [`RE/B/BGSPreloadable.h`](../native/lib/commonlibf4/include/RE/B/BGSPreloadable.h)

### `RE::BGSPreloadable`

- [ ] `QueueModelsImpl` — `virtual void (void *, IO_TASK_PRIORITY, QueuedFile *, const TBO_InstanceData *)`

</details>

<details>
<summary><code>RE/B/BGSPreviewTransform.h</code></summary>

## [`RE/B/BGSPreviewTransform.h`](../native/lib/commonlibf4/include/RE/B/BGSPreviewTransform.h)

### `RE::BGSPreviewTransform`

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *, TESForm *)`
- [ ] `GetFormComponentType` — `virtual std::uint32_t () const`
- [ ] `InitComponent` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BGSPrimitive.h</code></summary>

## [`RE/B/BGSPrimitive.h`](../native/lib/commonlibf4/include/RE/B/BGSPrimitive.h)

### `RE::BGSPrimitive`

- [ ] `CreateAbstract` — `static BGSPrimitiveLine *(PRIMITIVE_TYPE, const NiPoint3 *, const NiColorA *)`
- [ ] `IsInside` — `virtual bool (const NiPoint3 &) const`
- [ ] `MakeMultiBoundShape` — `virtual BSMultiBoundShape *(const NiPoint3 &) const`
- [ ] `SetColor` — `virtual void (const NiColorA &)`
- [ ] `SetRadii` — `virtual void (const NiPoint3 &)`

</details>

<details>
<summary><code>RE/B/BGSProjectile.h</code></summary>

## [`RE/B/BGSProjectile.h`](../native/lib/commonlibf4/include/RE/B/BGSProjectile.h)

### `RE::BGSProjectile`

- [ ] `CollidesWithSmallTransparentLayer` — `bool ()`

</details>

<details>
<summary><code>RE/B/BGSQuestInstanceText.h</code></summary>

## [`RE/B/BGSQuestInstanceText.h`](../native/lib/commonlibf4/include/RE/B/BGSQuestInstanceText.h)

### `RE::BGSQuestInstanceText`

- [ ] `ParseString` — `static void (BSString *, const TESQuest *, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSSaveGameBuffer.h</code></summary>

## [`RE/B/BGSSaveGameBuffer.h`](../native/lib/commonlibf4/include/RE/B/BGSSaveGameBuffer.h)

### `RE::BGSSaveGameBuffer`

- [ ] `GetActor` — `virtual Actor *()`
- [ ] `GetForm` — `virtual TESForm *()`
- [ ] `GetReference` — `virtual TESObjectREFR *()`
- [ ] `SaveDataEndian` — `void (const void *, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSSaveLoadFileEntry.h</code></summary>

## [`RE/B/BGSSaveLoadFileEntry.h`](../native/lib/commonlibf4/include/RE/B/BGSSaveLoadFileEntry.h)

### `RE::BGSSaveLoadFileEntry`

- [ ] `DeleteGame` — `void ()`
- [ ] `LoadData` — `void ()`

</details>

<details>
<summary><code>RE/B/BGSSaveLoadManager.h</code></summary>

## [`RE/B/BGSSaveLoadManager.h`](../native/lib/commonlibf4/include/RE/B/BGSSaveLoadManager.h)

### `RE::BGSSaveLoadManager`

- [ ] `BuildSaveGameList` — `void (std::uint64_t)`
- [ ] `GetSaveDirectoryPath` — `void (char *)`
- [ ] `GetSingleton` — `static BGSSaveLoadManager *()`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const SPECIALMenuEvent::NameChangedEvent &, BSTEventSource<SPECIALMenuEvent::NameChangedEvent> *)`
- [ ] `QueueSaveLoadTask` — `void (QUEUED_TASK)`

</details>

<details>
<summary><code>RE/B/BGSScene.h</code></summary>

## [`RE/B/BGSScene.h`](../native/lib/commonlibf4/include/RE/B/BGSScene.h)

### `RE::BGSScene`

- [ ] `ResetAllSceneActions` — `void ()`
- [ ] `SetSceneActive` — `void (bool)`

</details>

<details>
<summary><code>RE/B/BGSSceneAction.h</code></summary>

## [`RE/B/BGSSceneAction.h`](../native/lib/commonlibf4/include/RE/B/BGSSceneAction.h)

### `RE::BGSSceneAction`

- [ ] `CleanUpActionActor` — `virtual void (BGSScene *)`
- [ ] `ClearData` — `virtual void ()`
- [ ] `Copy` — `virtual void ()`
- [ ] `EndAction` — `virtual void (BGSScene *)`
- [ ] `GetActionPercentDone` — `virtual float (const BGSScene *)`
- [ ] `GetActionType` — `virtual SCENE_ACTION_TYPE () const`
- [ ] `InitItem` — `virtual void ()`
- [ ] `InitLoadGame` — `virtual void ()`
- [ ] `IsPackageActive` — `virtual bool (BGSScene *, TESPackage *, Actor *)`
- [ ] `Load` — `virtual void ()`
- [ ] `LoadGame` — `virtual void ()`
- [ ] `OnDelete` — `virtual void ()`
- [ ] `QActionCanEnd` — `virtual bool ()`
- [ ] `QFaceHeadTrackTarget` — `virtual bool (const BGSScene *)`
- [ ] `QIsLooping` — `virtual bool ()`
- [ ] `ResetActionData` — `virtual void ()`
- [ ] `Revert` — `virtual void ()`
- [ ] `SaveGame` — `virtual void ()`
- [ ] `SetInput` — `virtual void ()`
- [ ] `StartAction` — `virtual void (BGSScene *)`
- [ ] `UpdateAction` — `virtual void (BGSScene *)`

</details>

<details>
<summary><code>RE/B/BGSSceneActionNPCResponseDialogue.h</code></summary>

## [`RE/B/BGSSceneActionNPCResponseDialogue.h`](../native/lib/commonlibf4/include/RE/B/BGSSceneActionNPCResponseDialogue.h)

### `RE::BGSSceneActionNPCResponseDialogue`

- [ ] `GetCurrentTopicInfo` — `TESTopicInfo *(BGSScene *)`

</details>

<details>
<summary><code>RE/B/BGSSceneActionPlayerDialogue.h</code></summary>

## [`RE/B/BGSSceneActionPlayerDialogue.h`](../native/lib/commonlibf4/include/RE/B/BGSSceneActionPlayerDialogue.h)

### `RE::BGSSceneActionPlayerDialogue`

- [ ] `GetCurrentTopicInfo` — `TESTopicInfo *(BGSScene *, TESObjectREFR *, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BGSSoundTagComponent.h</code></summary>

## [`RE/B/BGSSoundTagComponent.h`](../native/lib/commonlibf4/include/RE/B/BGSSoundTagComponent.h)

### `RE::BGSSoundTagComponent`

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *, TESForm *)`
- [ ] `GetFormComponentType` — `virtual std::uint32_t () const`
- [ ] `InitComponent` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BGSStoryEventManager.h</code></summary>

## [`RE/B/BGSStoryEventManager.h`](../native/lib/commonlibf4/include/RE/B/BGSStoryEventManager.h)

### `RE::BGSStoryEventManager`

- [ ] `AddEvent` — `std::uint32_t (std::uint32_t, const void *)`
- [ ] `AddEvent` — `template: std::uint32_t (const T &)`
- [ ] `GetSingleton` — `static BGSStoryEventManager *()`

</details>

<details>
<summary><code>RE/B/BGSStoryManagerNodeBase.h</code></summary>

## [`RE/B/BGSStoryManagerNodeBase.h`](../native/lib/commonlibf4/include/RE/B/BGSStoryManagerNodeBase.h)

### `RE::BGSStoryManagerNodeBase`

- [ ] `GetQuestsStarted` — `virtual std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BGSStoryManagerTreeForm.h</code></summary>

## [`RE/B/BGSStoryManagerTreeForm.h`](../native/lib/commonlibf4/include/RE/B/BGSStoryManagerTreeForm.h)

### `RE::BGSStoryManagerTreeForm`

- [ ] `AcceptVisitor` — `virtual BGSStoryManagerTreeVisitor::VisitControl (BGSStoryManagerTreeVisitor &)`
- [ ] `GetChild` — `virtual BGSStoryManagerTreeForm *(std::uint32_t) const`
- [ ] `QChildCount` — `virtual std::uint32_t () const`
- [ ] `QConditions` — `virtual TESCondition *()`

</details>

<details>
<summary><code>RE/B/BGSStoryManagerTreeVisitor.h</code></summary>

## [`RE/B/BGSStoryManagerTreeVisitor.h`](../native/lib/commonlibf4/include/RE/B/BGSStoryManagerTreeVisitor.h)

### `RE::BGSStoryManagerTreeVisitor`

- [ ] `Revert` — `virtual void ()`
- [ ] `VisitBranchNode` — `virtual VisitControl (BGSStoryManagerBranchNode &)`
- [ ] `VisitQuest` — `virtual VisitControl (TESQuest &)`
- [ ] `VisitQuestNode` — `virtual VisitControl (BGSStoryManagerQuestNode &, bool)`

</details>

<details>
<summary><code>RE/B/BGSSynchronizedAnimationManager.h</code></summary>

## [`RE/B/BGSSynchronizedAnimationManager.h`](../native/lib/commonlibf4/include/RE/B/BGSSynchronizedAnimationManager.h)

### `RE::BGSSynchronizedAnimationManager`

- [ ] `GetSingleton` — `static BGSSynchronizedAnimationManager *()`
- [ ] `IsReferenceInSynchronizedScene` — `bool (ObjectRefHandle)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const AnimationDataCleanupEvent &, BSTEventSource<AnimationDataCleanupEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const AnimationDataSetupEvent &, BSTEventSource<AnimationDataSetupEvent> *)`

</details>

<details>
<summary><code>RE/B/BGSTalkingActivator.h</code></summary>

## [`RE/B/BGSTalkingActivator.h`](../native/lib/commonlibf4/include/RE/B/BGSTalkingActivator.h)

### `RE::BGSTalkingActivator`

- [ ] `GetReflectedByAutoWater` — `virtual bool ()`

</details>

<details>
<summary><code>RE/B/BGSTerminal.h</code></summary>

## [`RE/B/BGSTerminal.h`](../native/lib/commonlibf4/include/RE/B/BGSTerminal.h)

### `RE::BGSTerminal`

- [ ] `GetHackDifficultyLockLevel` — `LOCK_LEVEL (TESObjectREFR *)`
- [ ] `IsTerminalRefInUse` — `static bool (TESObjectREFR *)`
- [ ] `Show` — `static void (TESObjectREFR *)`

</details>

<details>
<summary><code>RE/B/BGSTerrainManager.h</code></summary>

## [`RE/B/BGSTerrainManager.h`](../native/lib/commonlibf4/include/RE/B/BGSTerrainManager.h)

### `RE::BGSTerrainManager`

- [ ] `RecomputeQuickCullData` — `void (const NiCamera *)`

</details>

<details>
<summary><code>RE/B/BGSTypedKeywordValue.h</code></summary>

## [`RE/B/BGSTypedKeywordValue.h`](../native/lib/commonlibf4/include/RE/B/BGSTypedKeywordValue.h)

### `RE::BGSTypedKeywordValueArray<TYPE>`

- [ ] `AddKeyword` — `void (BGSKeyword *)`
- [ ] `HasKeyword` — `bool (BGSKeyword *)`

### `RE::detail`

- [ ] `BGSKeywordGetIndexForTypedKeyword` — `std::uint16_t (BGSKeyword *, KeywordType)`
- [ ] `BGSKeywordGetTypedKeywordByIndex` — `BGSKeyword *(KeywordType, std::uint16_t)`

</details>

<details>
<summary><code>RE/B/BSAudio.h</code></summary>

## [`RE/B/BSAudio.h`](../native/lib/commonlibf4/include/RE/B/BSAudio.h)

### `RE::BSAudio`

- [ ] `ApplyReverbType` — `virtual void (const std::uint8_t, const BSIReverbType *, std::uint32_t)`
- [ ] `CreateMonitor` — `virtual std::uint32_t (float)`
- [ ] `GetDeviceInfo` — `virtual void ()`
- [ ] `GetGameSound` — `virtual BSGameSound *(const BSResource::ID &)`
- [ ] `GetReceiver` — `virtual const BSAudioMonitor::Receiver *(std::uint32_t)`
- [ ] `GetSystemName` — `virtual const BSFixedString &()`
- [ ] `Init` — `virtual bool ()`
- [ ] `Initialize3D` — `virtual void ()`
- [ ] `ReleaseGameSound` — `virtual void (BSGameSound *)`
- [ ] `ReleaseMonitor` — `virtual void (std::uint32_t)`
- [ ] `Shutdown` — `virtual void ()`
- [ ] `nullfunc_40` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSAudioListener.h</code></summary>

## [`RE/B/BSAudioListener.h`](../native/lib/commonlibf4/include/RE/B/BSAudioListener.h)

### `RE::BSAudioListener`

- [ ] `Reset` — `virtual void (float)`
- [ ] `SetPosition` — `virtual void (const NiPoint3 &)`

</details>

<details>
<summary><code>RE/B/BSAudioManager.h</code></summary>

## [`RE/B/BSAudioManager.h`](../native/lib/commonlibf4/include/RE/B/BSAudioManager.h)

### `RE::BSAudioManager`

- [ ] `GetPlatformSingleton` — `static BSAudioManager *()`
- [ ] `GetSingleton` — `static BSAudioManager *()`
- [ ] `GetSoundHandle` — `bool (BSSoundHandle &, const BSISoundDescriptor *, float, std::uint32_t, BSISoundDescriptor::ExtraResolutionData *)`
- [ ] `GetSoundHandleByFile` — `void (BSSoundHandle &, const BSResource::ID &, std::uint32_t, std::uint8_t)`
- [ ] `GetSoundHandleByName` — `void (BSSoundHandle &, const char *, float, std::uint32_t, BSISoundDescriptor::ExtraResolutionData *)`

</details>

<details>
<summary><code>RE/B/BSAudioMonitor.h</code></summary>

## [`RE/B/BSAudioMonitor.h`](../native/lib/commonlibf4/include/RE/B/BSAudioMonitor.h)

### `RE::BSAudioMonitor::Receiver`

- [ ] `GetAmplitude` — `float () const noexcept`

### `RE::BSAudioMonitor::Request`

- [ ] `GetID` — `std::uint16_t () const noexcept`
- [ ] `GetSendLevel` — `float () const noexcept`

</details>

<details>
<summary><code>RE/B/BSAudioUtil.h</code></summary>

## [`RE/B/BSAudioUtil.h`](../native/lib/commonlibf4/include/RE/B/BSAudioUtil.h)

### `RE::BSAudioUtil`

- [ ] `ClampFadeTimeSeconds` — `std::uint16_t (float)`

</details>

<details>
<summary><code>RE/B/BSAwardsSystemUtility.h</code></summary>

## [`RE/B/BSAwardsSystemUtility.h`](../native/lib/commonlibf4/include/RE/B/BSAwardsSystemUtility.h)

### `RE::BSAwardsSystemUtility`

- [ ] `DoClearAward` — `virtual void (std::int32_t)`
- [ ] `DoDestroy` — `virtual void ()`
- [ ] `DoGetUltimateAwardEarned` — `virtual bool () const`
- [ ] `DoInitialize` — `virtual void ()`
- [ ] `DoRegister` — `virtual void ()`
- [ ] `DoUnlockAward` — `virtual void (std::int32_t)`
- [ ] `GetSingleton` — `static BSAwardsSystemUtility &()`

</details>

<details>
<summary><code>RE/B/BSCRC32.h</code></summary>

## [`RE/B/BSCRC32.h`](../native/lib/commonlibf4/include/RE/B/BSCRC32.h)

### `RE::BSCRC32<Key>`

- [ ] `operator()` — `std::uint32_t (Key) const noexcept`

### `RE::BSCRC32<std::basic_string_view<CharT>>`

- [ ] `operator()` — `std::uint32_t (std::basic_string_view<CharT>) const noexcept`

### `RE::BSCRC32<std::nullptr_t>`

- [ ] `operator()` — `std::uint32_t (std::nullptr_t) const noexcept`

### `RE::detail`

- [ ] `GenerateCRC32` — `std::uint32_t (std::span<const std::uint8_t>) noexcept`

</details>

<details>
<summary><code>RE/B/BSCubeMapCamera.h</code></summary>

## [`RE/B/BSCubeMapCamera.h`](../native/lib/commonlibf4/include/RE/B/BSCubeMapCamera.h)

### `RE::BSCubeMapCamera`

- [ ] `Click` — `virtual void (FaceEnableFlags, bool, bool, bool)`

</details>

<details>
<summary><code>RE/B/BSCullingProcess.h</code></summary>

## [`RE/B/BSCullingProcess.h`](../native/lib/commonlibf4/include/RE/B/BSCullingProcess.h)

### `RE::BSCullingProcess`

- [ ] `AppendNonAccum` — `virtual void (NiAVObject *)`
- [ ] `TestBaseVisibility` — `virtual void (BSMultiBound *)`
- [ ] `TestBaseVisibility` — `virtual void (BSOcclusionPlane *)`
- [ ] `TestBaseVisibility` — `virtual void (const NiBound *)`

</details>

<details>
<summary><code>RE/B/BSExternalAudioIO.h</code></summary>

## [`RE/B/BSExternalAudioIO.h`](../native/lib/commonlibf4/include/RE/B/BSExternalAudioIO.h)

### `RE::BSExternalAudioIO::ExternalIOInterface`

- [ ] `Request` — `virtual BSResource::ErrorCode (const BSResource::ID *, BSExternalAudioIO::ExternalLoad **)`

</details>

<details>
<summary><code>RE/B/BSExtraData.h</code></summary>

## [`RE/B/BSExtraData.h`](../native/lib/commonlibf4/include/RE/B/BSExtraData.h)

### `RE::BSExtraData`

- [ ] `CompareForUI` — `virtual bool (const BSExtraData *) const`
- [ ] `CompareImpl` — `virtual bool (const BSExtraData &) const`
- [ ] `GetExtraType` — `EXTRA_DATA_TYPE () const noexcept`

</details>

<details>
<summary><code>RE/B/BSFixedString.h</code></summary>

## [`RE/B/BSFixedString.h`](../native/lib/commonlibf4/include/RE/B/BSFixedString.h)

### `RE::BSCRC32<detail::BSFixedString<CharT, CS>>`

- [ ] `operator()` — `std::uint32_t (const detail::BSFixedString<CharT, CS> &) const noexcept`

### `RE::detail::BSFixedString<CharT, CS>`

- [ ] `BSFixedString<CharT, CS>` — `template: void (BSFixedString<value_type, B> &&) noexcept`
- [ ] `BSFixedString<CharT, CS>` — `template: void (const BSFixedString<value_type, B> &)`
- [ ] `BSFixedString<CharT, CS>` — `template: void (const T &)`
- [ ] `back` — `const_reference () const noexcept`
- [ ] `c_str` — `const_pointer () const noexcept`
- [ ] `contains` — `bool (std::basic_string_view<value_type>) const`
- [ ] `data` — `const_pointer () const noexcept`
- [ ] `empty` — `bool () const noexcept`
- [ ] `front` — `const_reference () const noexcept`
- [ ] `length` — `size_type () const noexcept`
- [ ] `operator basic_string_view<type-parameter-0-0, char_traits<type-parameter-0-0>>` — `std::basic_string_view<value_type> () const noexcept`
- [ ] `operator=` — `BSFixedString<CharT, CS> &(const volatile BSFixedString<CharT, CS> &)`
- [ ] `operator=` — `BSFixedString<CharT, CS> &(const_pointer)`
- [ ] `operator=` — `template: BSFixedString<CharT, CS> &(BSFixedString<value_type, B> &&)`
- [ ] `operator=` — `template: BSFixedString<CharT, CS> &(const BSFixedString<value_type, B> &)`
- [ ] `operator=` — `template: BSFixedString<CharT, CS> &(const T &)`
- [ ] `size` — `size_type () const noexcept`

### `formatter<RE::detail::BSFixedString<CharT, CS>, CharT>`

- [ ] `format` — `template: auto (const RE::detail::BSFixedString<CharT, CS> &, FormatContext &) const`

</details>

<details>
<summary><code>RE/B/BSGFxDisplayObject.h</code></summary>

## [`RE/B/BSGFxDisplayObject.h`](../native/lib/commonlibf4/include/RE/B/BSGFxDisplayObject.h)

### `RE::BSGFxDisplayObject`

- [ ] `RemoveChild` — `void (const BSGFxDisplayObject &) const`

</details>

<details>
<summary><code>RE/B/BSGFxFunctionBase.h</code></summary>

## [`RE/B/BSGFxFunctionBase.h`](../native/lib/commonlibf4/include/RE/B/BSGFxFunctionBase.h)

### `RE::BSGFxFunctionBase`

- [ ] `CallFlashFunction` — `virtual void (const Scaleform::GFx::FunctionHandler::Params &)`

</details>

<details>
<summary><code>RE/B/BSGFxFunctionHandler.h</code></summary>

## [`RE/B/BSGFxFunctionHandler.h`](../native/lib/commonlibf4/include/RE/B/BSGFxFunctionHandler.h)

### `RE::BSGFxFunctionHandler`

- [ ] `Call` — `virtual void (const Scaleform::GFx::FunctionHandler::Params &)`

</details>

<details>
<summary><code>RE/B/BSGFxObject.h</code></summary>

## [`RE/B/BSGFxObject.h`](../native/lib/commonlibf4/include/RE/B/BSGFxObject.h)

### `RE::BSGFxObject`

- [ ] `AcquireFlashObjectByMemberName` — `Scaleform::GFx::Value *(const Scaleform::GFx::Value &, const char *)`
- [ ] `AcquireFlashObjectByPath` — `Scaleform::GFx::Value *(const Scaleform::GFx::Movie &, const char *)`

</details>

<details>
<summary><code>RE/B/BSGFxShaderFXTarget.h</code></summary>

## [`RE/B/BSGFxShaderFXTarget.h`](../native/lib/commonlibf4/include/RE/B/BSGFxShaderFXTarget.h)

### `RE::BSGFxShaderFXTarget`

- [ ] `AppendShaderFXInfos` — `virtual void (BSTArray<UIShaderFXInfo> &, BSTArray<UIShaderFXInfo> &)`
- [ ] `CreateAndSetFiltersToColor` — `void (const NiColor &, float)`
- [ ] `CreateAndSetFiltersToColor` — `void (std::uint8_t, std::uint8_t, std::uint8_t, float)`
- [ ] `CreateAndSetFiltersToHUD` — `void (HUDColorTypes, float)`
- [ ] `EnableShadedBackground` — `void (HUDColorTypes, float)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ApplyColorUpdateEvent &, BSTEventSource<ApplyColorUpdateEvent> *)`
- [ ] `SetToHUDColor` — `void (bool)`

</details>

<details>
<summary><code>RE/B/BSGeometry.h</code></summary>

## [`RE/B/BSGeometry.h`](../native/lib/commonlibf4/include/RE/B/BSGeometry.h)

### `RE::BSGeometry`

- [ ] `GetCustomIndexBuffer` — `virtual BSGraphics::IndexBuffer *()`
- [ ] `GetRenderableTris` — `virtual std::uint32_t (std::uint32_t)`
- [ ] `GetSegmentData` — `virtual BSGeometrySegmentData *()`
- [ ] `IsBSCombinedTriShape` — `virtual BSCombinedTriShape *()`
- [ ] `IsBSMergeInstancedTriShape` — `virtual BSMergeInstancedTriShape *()`
- [ ] `IsMultiIndexTriShape` — `virtual BSMultiIndexTriShape *()`
- [ ] `SetSegmentData` — `virtual void (BSGeometrySegmentData *)`
- [ ] `UpdatePropertyControllers` — `virtual void (NiUpdateData &)`

</details>

<details>
<summary><code>RE/B/BSGraphics.h</code></summary>

## [`RE/B/BSGraphics.h`](../native/lib/commonlibf4/include/RE/B/BSGraphics.h)

### `RE::BSGraphics`

- [ ] `GetCurrentRendererWindow` — `RendererWindow *()`
- [ ] `GetRendererData` — `RendererData *()`

### `RE::BSGraphics::RenderTargetManager`

- [ ] `GetSingleton` — `static RenderTargetManager *()`
- [ ] `SetEnableDynamicResolution` — `void (bool)`

### `RE::BSGraphics::Renderer`

- [ ] `Begin` — `void (std::uint32_t)`
- [ ] `DecRef` — `void (Buffer *)`
- [ ] `End` — `void ()`
- [ ] `IncRef` — `void (Buffer *)`
- [ ] `Lock` — `void ()`
- [ ] `Unlock` — `void ()`

### `RE::BSGraphics::RendererWindow`

- [ ] `GetWindowRect` — `template: NiRect<T> () const`

### `RE::BSGraphics::State`

- [ ] `GetSingleton` — `static State *()`

### `RE::BSGraphics::Utility`

- [ ] `ConvertHALFToNiPoint3Stream` — `void (const std::uint16_t *, NiPoint3 *, std::uint32_t, std::uint32_t)`
- [ ] `ConvertNiPoint3ToHALFStream` — `void (const NiPoint3 *, std::uint16_t *, std::uint32_t)`
- [ ] `PackVertexData` — `std::uint64_t (std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *, void *, std::uint32_t *, std::uint16_t *, std::uint32_t, std::uint16_t *, std::uint32_t)`
- [ ] `UnpackVertexData` — `void (const std::uint8_t *, const std::uint16_t, const std::uint64_t, NiPoint3 *, NiPoint2 *, NiPoint2 *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, std::uint8_t *, std::uint8_t *, std::uint8_t *)`

### `RE::BSGraphics::VertexDesc`

- [ ] `ClearAttributeOffsets` — `void ()`
- [ ] `ClearFlag` — `void (Vertex::Flags)`
- [ ] `GetAttributeOffset` — `std::uint32_t (Vertex::Attribute) const`
- [ ] `GetFlags` — `Vertex::Flags () const`
- [ ] `GetSize` — `std::uint32_t ()`
- [ ] `HasFlag` — `bool (Vertex::Flags) const`
- [ ] `SetAttributeOffset` — `void (Vertex::Attribute, std::uint32_t)`
- [ ] `SetFlag` — `void (Vertex::Flags)`
- [ ] `SetFlags` — `void (Vertex::Flags)`

</details>

<details>
<summary><code>RE/B/BSHandleRefObject.h</code></summary>

## [`RE/B/BSHandleRefObject.h`](../native/lib/commonlibf4/include/RE/B/BSHandleRefObject.h)

### `RE::BSHandleRefObject`

- [ ] `DecRefCount` — `std::uint32_t ()`
- [ ] `IncRefCount` — `void ()`
- [ ] `QRefCount` — `std::uint32_t () const noexcept`

</details>

<details>
<summary><code>RE/B/BSHavok.h</code></summary>

## [`RE/B/BSHavok.h`](../native/lib/commonlibf4/include/RE/B/BSHavok.h)

### `RE`

- [ ] `HK_TO_NI` — `template: T1 (const T2 &) noexcept`
- [ ] `NI_TO_HK` — `template: T1 (const T2 &) noexcept`

</details>

<details>
<summary><code>RE/B/BSIAudioEffectChain.h</code></summary>

## [`RE/B/BSIAudioEffectChain.h`](../native/lib/commonlibf4/include/RE/B/BSIAudioEffectChain.h)

### `RE::BSIAudioEffectChain`

- [ ] `ForEachEffectImpl` — `virtual void (const BSIAudioEffectVisitorBase &) const`
- [ ] `GetDebugID` — `virtual const char *() const`
- [ ] `QEffectCount` — `virtual std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BSIMusicTrack.h</code></summary>

## [`RE/B/BSIMusicTrack.h`](../native/lib/commonlibf4/include/RE/B/BSIMusicTrack.h)

### `RE::BSIMusicTrack`

- [ ] `DoClearDucking` — `virtual void ()`
- [ ] `DoFinish` — `virtual void (bool, float)`
- [ ] `DoPause` — `virtual void ()`
- [ ] `DoPlay` — `virtual void ()`
- [ ] `DoSetDuckingAttenuation` — `virtual void (std::uint16_t)`
- [ ] `DoUpdate` — `virtual void ()`
- [ ] `GetDurationImpl` — `virtual float () const`
- [ ] `GetMusicStatus` — `virtual MUSIC_STATUS () const`
- [ ] `GetType` — `virtual std::uint32_t () const`
- [ ] `TestCanPlay` — `virtual bool () const`

</details>

<details>
<summary><code>RE/B/BSIMusicType.h</code></summary>

## [`RE/B/BSIMusicType.h`](../native/lib/commonlibf4/include/RE/B/BSIMusicType.h)

### `RE::BSIMusicType`

- [ ] `DoApplyDuckingAttenuation` — `virtual void (std::uint16_t)`
- [ ] `DoClearDucking` — `virtual void ()`
- [ ] `DoFinish` — `virtual void (bool)`
- [ ] `DoPause` — `virtual void ()`
- [ ] `DoPlay` — `virtual void ()`
- [ ] `DoPrepare` — `virtual void ()`
- [ ] `DoUpdate` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSIReverbType.h</code></summary>

## [`RE/B/BSIReverbType.h`](../native/lib/commonlibf4/include/RE/B/BSIReverbType.h)

### `RE::BSIReverbType`

- [ ] `DoGetDecayHFRatio` — `virtual float () const`
- [ ] `DoGetDecayTime` — `virtual float () const`
- [ ] `DoGetDensity` — `virtual float () const`
- [ ] `DoGetDiffusion` — `virtual float () const`
- [ ] `DoGetHFReference` — `virtual float () const`
- [ ] `DoGetReflectionDelay` — `virtual float () const`
- [ ] `DoGetReflectionLevel` — `virtual std::int32_t () const`
- [ ] `DoGetReverbDelay` — `virtual float () const`
- [ ] `DoGetReverbLevel` — `virtual std::int32_t () const`
- [ ] `DoGetRoomHFLevel` — `virtual std::int32_t () const`
- [ ] `DoGetRoomLevel` — `virtual std::int32_t () const`

</details>

<details>
<summary><code>RE/B/BSISoundCategory.h</code></summary>

## [`RE/B/BSISoundCategory.h`](../native/lib/commonlibf4/include/RE/B/BSISoundCategory.h)

### `RE::BSISoundCategory`

- [ ] `CategoryMute` — `virtual bool () const`
- [ ] `CategoryPaused` — `virtual bool () const`
- [ ] `GetBlockSpeedChange` — `virtual bool () const`
- [ ] `GetCategoryAttenuation` — `virtual std::uint16_t (BSISoundCategoryUtils::FadeType) const`
- [ ] `GetCategoryFrequency` — `virtual float () const`
- [ ] `GetCategoryVolume` — `virtual float () const`
- [ ] `GetDebugID` — `virtual const char *() const`
- [ ] `GetMinFrequencyMult` — `virtual float () const`
- [ ] `GetSkipOPMOverrides` — `virtual bool () const`
- [ ] `Matches` — `virtual bool (BSISoundCategory *, bool) const`
- [ ] `SetCategoryAttenuation` — `virtual void (BSISoundCategoryUtils::FadeType, std::uint16_t)`
- [ ] `SetCategoryFrequency` — `virtual void (float)`
- [ ] `SetCategoryMute` — `virtual void (bool, bool)`
- [ ] `SetCategoryPaused` — `virtual void (bool, bool)`
- [ ] `SetCategoryVolume` — `virtual void (float)`

</details>

<details>
<summary><code>RE/B/BSISoundDescriptor.h</code></summary>

## [`RE/B/BSISoundDescriptor.h`](../native/lib/commonlibf4/include/RE/B/BSISoundDescriptor.h)

### `RE::BSISoundDescriptor`

- [ ] `DoAudibilityTest` — `virtual bool (float) const`
- [ ] `DoGetMultiResolves` — `virtual bool () const`
- [ ] `DoMultiResolve` — `virtual bool (BSScrapArray<Resolution> &, ExtraResolutionData *) const`
- [ ] `DoResolve` — `virtual bool (Resolution &, float, ExtraResolutionData *) const`

</details>

<details>
<summary><code>RE/B/BSISoundOutputModel.h</code></summary>

## [`RE/B/BSISoundOutputModel.h`](../native/lib/commonlibf4/include/RE/B/BSISoundOutputModel.h)

### `RE::BSISoundOutputModel`

- [ ] `DoGetAttenuatesWithDistance` — `virtual bool () const`
- [ ] `DoGetAttenuation` — `virtual const BSIAttenuationCharacteristics *() const`
- [ ] `DoGetAudibility` — `virtual bool (float) const`
- [ ] `DoGetDebugID` — `virtual const char *() const`
- [ ] `DoGetEffectChain` — `virtual const BSIAudioEffectChain *() const`
- [ ] `DoGetHasSpeakerBias` — `virtual bool () const`
- [ ] `DoGetReverbSendLevel` — `virtual float () const`
- [ ] `DoGetSpeakerBias` — `virtual bool (std::uint32_t, std::uint32_t, float (&)[8]) const`
- [ ] `DoGetStaticAttenuation` — `virtual std::uint16_t () const`
- [ ] `DoGetSupportedInputChannels` — `virtual std::uint32_t () const`
- [ ] `DoGetSupportsMonitor` — `virtual bool (std::uint32_t) const`
- [ ] `DoGetTryPlayThroughController` — `virtual bool () const`
- [ ] `DoGetUseDoppler` — `virtual bool () const`
- [ ] `DoGetUseSoSDelay` — `virtual bool () const`
- [ ] `DoGetUsesHRTF` — `virtual bool () const`

</details>

<details>
<summary><code>RE/B/BSIdleInputWatcher.h</code></summary>

## [`RE/B/BSIdleInputWatcher.h`](../native/lib/commonlibf4/include/RE/B/BSIdleInputWatcher.h)

### `RE::BSIdleInputWatcher`

- [ ] `GetSingleton` — `static BSIdleInputWatcher *()`

</details>

<details>
<summary><code>RE/B/BSInputDevice.h</code></summary>

## [`RE/B/BSInputDevice.h`](../native/lib/commonlibf4/include/RE/B/BSInputDevice.h)

### `RE::BSInputDevice`

- [ ] `ClearInputState` — `virtual void ()`
- [ ] `Initialize` — `virtual void ()`
- [ ] `IsConnected` — `virtual bool () const`
- [ ] `Poll` — `virtual void (float)`
- [ ] `Shutdown` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSInputDeviceManager.h</code></summary>

## [`RE/B/BSInputDeviceManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputDeviceManager.h)

### `RE::BSInputDeviceManager`

- [ ] `GetGamepad` — `BSInputDevice *() const noexcept`
- [ ] `GetSingleton` — `static BSInputDeviceManager *()`
- [ ] `IsGamepadConnected` — `bool () const`

</details>

<details>
<summary><code>RE/B/BSInputEnableLayer.h</code></summary>

## [`RE/B/BSInputEnableLayer.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableLayer.h)

### `RE::BSInputEnableLayer`

- [ ] `DecRef` — `std::uint32_t () const`
- [ ] `IncRef` — `std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BSInputEnableManager.h</code></summary>

## [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)

### `RE::BSInputEnableManager`

- [ ] `AllocateNewLayer` — `bool (BSTSmartPointer<BSInputEnableLayer> &, const char *)`
- [ ] `ClearForcedState` — `void ()`
- [ ] `EnableOtherEvent` — `bool (std::uint32_t, OtherInputEvents::OTHER_EVENT_FLAG, bool, UserEvents::SENDER_ID)`
- [ ] `EnableUserEvent` — `bool (std::uint32_t, UserEvents::USER_EVENT_FLAG, bool, UserEvents::SENDER_ID)`
- [ ] `ForceOtherEventEnabled` — `void (OtherInputEvents::OTHER_EVENT_FLAG, bool)`
- [ ] `ForceUserEventEnabled` — `void (UserEvents::USER_EVENT_FLAG, bool)`
- [ ] `GetSingleton` — `static BSInputEnableManager *()`

</details>

<details>
<summary><code>RE/B/BSInputEventReceiver.h</code></summary>

## [`RE/B/BSInputEventReceiver.h`](../native/lib/commonlibf4/include/RE/B/BSInputEventReceiver.h)

### `RE::BSInputEventReceiver`

- [ ] `PerformInputProcessing` — `virtual void (const InputEvent *)`

</details>

<details>
<summary><code>RE/B/BSInputEventUser.h</code></summary>

## [`RE/B/BSInputEventUser.h`](../native/lib/commonlibf4/include/RE/B/BSInputEventUser.h)

### `RE::BSInputEventUser`

- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnCharacterEvent` — `virtual void (const CharacterEvent *)`
- [ ] `OnCursorMoveEvent` — `virtual void (const CursorMoveEvent *)`
- [ ] `OnDeviceConnectEvent` — `virtual void (const DeviceConnectEvent *)`
- [ ] `OnKinectEvent` — `virtual void (const KinectEvent *)`
- [ ] `OnMouseMoveEvent` — `virtual void (const MouseMoveEvent *)`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`

</details>

<details>
<summary><code>RE/B/BSIntrusiveRefCounted.h</code></summary>

## [`RE/B/BSIntrusiveRefCounted.h`](../native/lib/commonlibf4/include/RE/B/BSIntrusiveRefCounted.h)

### `RE::BSIntrusiveRefCounted`

- [ ] `DecRef` — `std::uint32_t () const`
- [ ] `IncRef` — `std::uint32_t () const`
- [ ] `QRefCount` — `std::uint32_t () const noexcept`

</details>

<details>
<summary><code>RE/B/BSLightingShaderMaterialBase.h</code></summary>

## [`RE/B/BSLightingShaderMaterialBase.h`](../native/lib/commonlibf4/include/RE/B/BSLightingShaderMaterialBase.h)

### `RE::BSLightingShaderMaterialBase`

- [ ] `ClearTextures` — `virtual void ()`
- [ ] `DoReceiveValuesFromRootMaterial` — `virtual void (const BSShaderData &)`
- [ ] `GetTextures` — `virtual std::uint32_t (NiTexture **, std::uint32_t)`
- [ ] `IsLightingShaderMaterialEnvmap` — `virtual const BSLightingShaderMaterialEnvmap *()`
- [ ] `LoadBinary` — `virtual void (NiStream *)`
- [ ] `OnLoadTextureSet` — `void (const BSTextureSet *)`
- [ ] `OnLoadTextureSet` — `void (const BSTextureSet *, void *)`
- [ ] `OnLoadTextureSet1` — `virtual void (const BSTextureSet *, void *)`
- [ ] `OnLoadTextureSet2` — `virtual void (const BSTextureSet *)`
- [ ] `OnPrefetchTextures` — `virtual void (void *, const BSTextureSet *)`
- [ ] `SaveBinary` — `virtual void (NiStream *)`

</details>

<details>
<summary><code>RE/B/BSMaterialObject.h</code></summary>

## [`RE/B/BSMaterialObject.h`](../native/lib/commonlibf4/include/RE/B/BSMaterialObject.h)

### `RE::BSMaterialObject`

- [ ] `EnsureLoaded` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSMemStorage.h</code></summary>

## [`RE/B/BSMemStorage.h`](../native/lib/commonlibf4/include/RE/B/BSMemStorage.h)

### `RE::BSMemStorage`

- [ ] `GetPosition` — `virtual std::size_t () const`
- [ ] `GetSize` — `virtual std::size_t () const`
- [ ] `Read` — `virtual BSStorageDefs::ErrorCode (std::size_t, std::byte *) const`
- [ ] `Seek` — `virtual BSStorageDefs::ErrorCode (std::size_t, BSStorageDefs::SeekMode) const`
- [ ] `Write` — `virtual BSStorageDefs::ErrorCode (std::size_t, const std::byte *)`

</details>

<details>
<summary><code>RE/B/BSModelDB.h</code></summary>

## [`RE/B/BSModelDB.h`](../native/lib/commonlibf4/include/RE/B/BSModelDB.h)

### `RE::BSModelDB`

- [ ] `Demand` — `static BSResource::ErrorCode (const char *, Handle &, const DBTraits::ArgsType &)`
- [ ] `Demand` — `static BSResource::ErrorCode (const char *, NiPointer<NiNode> *, const DBTraits::ArgsType &)`

</details>

<details>
<summary><code>RE/B/BSMultiBoundAABB.h</code></summary>

## [`RE/B/BSMultiBoundAABB.h`](../native/lib/commonlibf4/include/RE/B/BSMultiBoundAABB.h)

### `RE::BSMultiBoundAABB`

- [ ] `IntersectPlane` — `virtual bool (const NiPlane *)`

</details>

<details>
<summary><code>RE/B/BSMultiBoundNode.h</code></summary>

## [`RE/B/BSMultiBoundNode.h`](../native/lib/commonlibf4/include/RE/B/BSMultiBoundNode.h)

### `RE::BSMultiBoundNode`

- [ ] `CheckBound` — `virtual BSMultiBoundShape::BSMBIntersectResult (const BSMultiBound *)`
- [ ] `CheckBound` — `virtual BSMultiBoundShape::BSMBIntersectResult (const NiBound *)`
- [ ] `GetMultiBoundRoom` — `virtual BSMultiBoundRoom *()`
- [ ] `QPointWithin` — `virtual bool (const NiPoint3 *)`

</details>

<details>
<summary><code>RE/B/BSMultiBoundShape.h</code></summary>

## [`RE/B/BSMultiBoundShape.h`](../native/lib/commonlibf4/include/RE/B/BSMultiBoundShape.h)

### `RE::BSMultiBoundShape`

- [ ] `CheckBound` — `virtual BSMBIntersectResult (const BSMultiBound *)`
- [ ] `CheckBound` — `virtual BSMBIntersectResult (const NiBound *)`
- [ ] `CompletelyWithinFrustum` — `virtual bool (const NiFrustumPlanes *)`
- [ ] `GetNiBound` — `virtual bool (NiBound *)`
- [ ] `GetPointWithin` — `virtual bool (const NiPoint3 *)`
- [ ] `MoveToWorld` — `virtual bool (const NiTransform *)`
- [ ] `QMultiBoundRadius` — `virtual float ()`
- [ ] `QType` — `virtual BSMBShapeType ()`
- [ ] `SetCenter` — `virtual bool (const NiPoint3 *)`
- [ ] `WithinFrustum` — `virtual bool (const NiFrustumPlanes *)`

</details>

<details>
<summary><code>RE/B/BSNavmesh.h</code></summary>

## [`RE/B/BSNavmesh.h`](../native/lib/commonlibf4/include/RE/B/BSNavmesh.h)

### `RE::BSNavmesh`

- [ ] `QNavmeshID` — `virtual std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BSNavmeshInfoMap.h</code></summary>

## [`RE/B/BSNavmeshInfoMap.h`](../native/lib/commonlibf4/include/RE/B/BSNavmeshInfoMap.h)

### `RE::BSNavmeshInfoMap`

- [ ] `BuildListOfConnectedInfos` — `virtual void (const BSNavmeshInfo *, BSTArray<BSNavmeshInfo *> *)`
- [ ] `ForEach` — `virtual void (IVisitor &)`
- [ ] `GetAllNavMeshInfo` — `virtual void (BSTArray<BSNavmeshInfo *> *)`
- [ ] `GetNavMeshInfoFixID` — `virtual BSNavmeshInfo *(std::uint32_t)`
- [ ] `GetNavmeshInfo` — `virtual BSNavmeshInfo *(std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSOcclusionShape.h</code></summary>

## [`RE/B/BSOcclusionShape.h`](../native/lib/commonlibf4/include/RE/B/BSOcclusionShape.h)

### `RE::BSOcclusionShape`

- [ ] `GetIsBox` — `virtual bool () const`
- [ ] `GetIsPlane` — `virtual bool () const`

</details>

<details>
<summary><code>RE/B/BSPointerHandle.h</code></summary>

## [`RE/B/BSPointerHandle.h`](../native/lib/commonlibf4/include/RE/B/BSPointerHandle.h)

### `RE::BSCRC32<BSPointerHandle<T>>`

- [ ] `operator()` — `std::uint32_t (const BSPointerHandle<T> &) const noexcept`

### `RE::BSPointerHandle<T, Handle>`

- [ ] `BSPointerHandle<type-parameter-0-0, type-parameter-0-1>` — `template: void (BSPointerHandle<Y, Handle>) noexcept`
- [ ] `BSPointerHandle<type-parameter-0-0, type-parameter-0-1>` — `template: void (Y *)`
- [ ] `get` — `NiPointer<T> () const`
- [ ] `get_handle` — `Handle::HandleType () noexcept`
- [ ] `operator bool` — `bool () const noexcept`
- [ ] `operator*` — `NiPointer<T> () const noexcept`
- [ ] `operator->` — `NiPointer<T> () const noexcept`
- [ ] `operator=` — `template: BSPointerHandle<type-parameter-0-0, type-parameter-0-1> &(BSPointerHandle<Y, Handle>) noexcept`
- [ ] `operator=` — `template: BSPointerHandle<type-parameter-0-0, type-parameter-0-1> &(Y *)`
- [ ] `reset` — `void () noexcept`

### `RE::BSPointerHandleManagerInterface<T, Manager>`

- [ ] `CreateHandle` — `static BSPointerHandle<T> (T *)`
- [ ] `GetHandle` — `static BSPointerHandle<T> (T *)`
- [ ] `GetSmartPointer` — `static NiPointer<T> (const BSPointerHandle<T> &)`
- [ ] `GetSmartPointer` — `static bool (const BSPointerHandle<T> &, NiPointer<T> &)`

### `RE::BSUntypedPointerHandle<FREE_LIST_BITS, AGE_SHIFT>`

- [ ] `has_value` — `bool () const noexcept`
- [ ] `operator bool` — `bool () const noexcept`
- [ ] `operator=` — `BSUntypedPointerHandle<value-parameter-0-0, value-parameter-0-1> &(HandleType) noexcept`
- [ ] `operator=` — `BSUntypedPointerHandle<value-parameter-0-0, value-parameter-0-1> &(const BSUntypedPointerHandle<value-parameter-0-0, value-parameter-0-1> &) noexcept`
- [ ] `reset` — `void () noexcept`
- [ ] `value` — `HandleType () const noexcept`

</details>

<details>
<summary><code>RE/B/BSRandom.h</code></summary>

## [`RE/B/BSRandom.h`](../native/lib/commonlibf4/include/RE/B/BSRandom.h)

### `RE::BSRandom`

- [ ] `Float` — `float (float, float)`
- [ ] `Float0To1` — `float ()`
- [ ] `Int` — `std::int32_t (std::int32_t, std::int32_t)`
- [ ] `UnsignedInt` — `std::uint32_t (std::uint32_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSReloadShaderI.h</code></summary>

## [`RE/B/BSReloadShaderI.h`](../native/lib/commonlibf4/include/RE/B/BSReloadShaderI.h)

### `RE::BSReloadShaderI`

- [ ] `ReloadShaders` — `virtual void (BSIStream *)`

</details>

<details>
<summary><code>RE/B/BSResource.h</code></summary>

## [`RE/B/BSResource.h`](../native/lib/commonlibf4/include/RE/B/BSResource.h)

### `RE::BSResource`

- [ ] `GetOrCreateStream` — `ErrorCode (const char *, BSTSmartPointer<Stream> &, bool, Location *)`
- [ ] `RegisterLocation` — `void (Location *, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSResourceNiBinaryStream.h</code></summary>

## [`RE/B/BSResourceNiBinaryStream.h`](../native/lib/commonlibf4/include/RE/B/BSResourceNiBinaryStream.h)

### `RE::BSResourceNiBinaryStream`

- [ ] `BinaryStreamWithRescan` — `static BSResourceNiBinaryStream *(const char *)`
- [ ] `DoRead` — `virtual std::size_t (void *, std::size_t)`
- [ ] `DoWrite` — `virtual std::size_t (const void *, std::size_t)`
- [ ] `GetBufferInfo` — `virtual void (BufferInfo &)`
- [ ] `GetPosition` — `virtual std::size_t () const noexcept`
- [ ] `Seek` — `virtual void (std::ptrdiff_t)`
- [ ] `operator bool` — `virtual bool () const noexcept`

</details>

<details>
<summary><code>RE/B/BSResourceStreamParser.h</code></summary>

## [`RE/B/BSResourceStreamParser.h`](../native/lib/commonlibf4/include/RE/B/BSResourceStreamParser.h)

### `RE::BSResourceStreamParser`

- [ ] `Begin` — `virtual bool ()`
- [ ] `End` — `virtual void ()`
- [ ] `GetStream` — `virtual NiBinaryStream *()`

</details>

<details>
<summary><code>RE/B/BSResource_Archive2_AsyncReaderStream.h</code></summary>

## [`RE/B/BSResource_Archive2_AsyncReaderStream.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_AsyncReaderStream.h)

### `RE::BSResource::Archive2::AsyncReaderStream`

- [ ] `DoClone` — `virtual void (BSTSmartPointer<AsyncStream> &) const`
- [ ] `DoClose` — `virtual void ()`
- [ ] `DoOpen` — `virtual ErrorCode ()`
- [ ] `DoStartPacketAlignedBufferedRead` — `virtual ErrorCode (PacketAlignedBuffer *, std::uint64_t, std::uint64_t) const`
- [ ] `DoStartRead` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t) const`
- [ ] `DoStartWrite` — `virtual ErrorCode (const void *, std::uint64_t, std::uint64_t) const`
- [ ] `DoTruncate` — `virtual ErrorCode (std::uint64_t) const`
- [ ] `DoWait` — `virtual ErrorCode (std::uint64_t &, bool)`

</details>

<details>
<summary><code>RE/B/BSResource_Archive2_Index.h</code></summary>

## [`RE/B/BSResource_Archive2_Index.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_Index.h)

### `RE::BSResource::Archive2::Index::EntryHeader`

- [ ] `IsChunk` — `bool () const noexcept`
- [ ] `IsLoose` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/B/BSResource_Archive2_ReaderStream.h</code></summary>

## [`RE/B/BSResource_Archive2_ReaderStream.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_ReaderStream.h)

### `RE::BSResource::Archive2::ReaderStream`

- [ ] `CtxInFullRead` — `bool () const noexcept`
- [ ] `CtxInScrapHeap` — `bool () const noexcept`
- [ ] `CtxMultiplexed` — `bool () const noexcept`
- [ ] `DoClone` — `virtual void (BSTSmartPointer<Stream> &) const`
- [ ] `DoClose` — `virtual void ()`
- [ ] `DoCreateAsync` — `virtual ErrorCode (BSTSmartPointer<AsyncStream> &) const`
- [ ] `DoGetIsFromArchive` — `virtual bool () const`
- [ ] `DoGetKey` — `virtual std::uint64_t () const`
- [ ] `DoGetName` — `virtual bool (BSFixedString &) const`
- [ ] `DoOpen` — `virtual ErrorCode ()`
- [ ] `DoPrefetchAll` — `virtual ErrorCode (std::uint32_t) const`
- [ ] `DoRead` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t &) const`
- [ ] `DoSeek` — `virtual ErrorCode (std::int64_t, SeekMode, std::uint64_t &) const`
- [ ] `DoWrite` — `virtual ErrorCode (const void *, std::uint64_t, std::uint64_t &) const`
- [ ] `HasEmbeddedName` — `bool () const noexcept`
- [ ] `IsCompressed` — `bool () const noexcept`
- [ ] `IsCompressedPlatform` — `bool () const noexcept`
- [ ] `IsCompressedStandard` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/B/BSResource_AsyncStream.h</code></summary>

## [`RE/B/BSResource_AsyncStream.h`](../native/lib/commonlibf4/include/RE/B/BSResource_AsyncStream.h)

### `RE::BSResource::AsyncStream`

- [ ] `DoClone` — `virtual void (BSTSmartPointer<AsyncStream> &) const`
- [ ] `DoPrefetchAt` — `virtual ErrorCode (std::uint64_t, std::uint64_t, std::uint32_t) const`
- [ ] `DoStartPacketAlignedBufferedRead` — `virtual ErrorCode (PacketAlignedBuffer *, std::uint64_t, std::uint64_t) const`
- [ ] `DoStartRead` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t) const`
- [ ] `DoStartWrite` — `virtual ErrorCode (const void *, std::uint64_t, std::uint64_t) const`
- [ ] `DoTruncate` — `virtual ErrorCode (std::uint64_t) const`
- [ ] `DoWait` — `virtual ErrorCode (std::uint64_t &, bool)`

</details>

<details>
<summary><code>RE/B/BSResource_EntryDBBaseUtil.h</code></summary>

## [`RE/B/BSResource_EntryDBBaseUtil.h`](../native/lib/commonlibf4/include/RE/B/BSResource_EntryDBBaseUtil.h)

### `RE::BSResource::EntryDBBaseUtil`

- [ ] `ReleaseEntryAction` — `static bool (EntryBase *)`

</details>

<details>
<summary><code>RE/B/BSResource_FileID.h</code></summary>

## [`RE/B/BSResource_FileID.h`](../native/lib/commonlibf4/include/RE/B/BSResource_FileID.h)

### `RE::BSResource::FileID`

- [ ] `operator==` — `bool (const FileID &) const noexcept`

</details>

<details>
<summary><code>RE/B/BSResource_GlobalLocations.h</code></summary>

## [`RE/B/BSResource_GlobalLocations.h`](../native/lib/commonlibf4/include/RE/B/BSResource_GlobalLocations.h)

### `RE::BSResource::GlobalLocations`

- [ ] `GetSingleton` — `static GlobalLocations *()`

</details>

<details>
<summary><code>RE/B/BSResource_GlobalPaths.h</code></summary>

## [`RE/B/BSResource_GlobalPaths.h`](../native/lib/commonlibf4/include/RE/B/BSResource_GlobalPaths.h)

### `RE::BSResource::GlobalPaths`

- [ ] `GetSingleton` — `static GlobalPaths *()`

</details>

<details>
<summary><code>RE/B/BSResource_ICacheDriveOp.h</code></summary>

## [`RE/B/BSResource_ICacheDriveOp.h`](../native/lib/commonlibf4/include/RE/B/BSResource_ICacheDriveOp.h)

### `RE::BSResource::ICacheDriveOp`

- [ ] `OnComplete` — `virtual void (CacheDrive &)`
- [ ] `OnError` — `virtual void (CacheDrive &)`
- [ ] `OnInit` — `virtual void (CacheDrive &)`
- [ ] `OnPacketWrite` — `virtual void (CacheDrive &, std::uint64_t)`
- [ ] `OnValid` — `virtual void (CacheDrive &)`

</details>

<details>
<summary><code>RE/B/BSResource_ID.h</code></summary>

## [`RE/B/BSResource_ID.h`](../native/lib/commonlibf4/include/RE/B/BSResource_ID.h)

### `RE::BSResource::ID`

- [ ] `GenerateFromPath` — `void (const char *)`
- [ ] `operator==` — `bool (const ID &) const noexcept`

</details>

<details>
<summary><code>RE/B/BSResource_IEntryDB.h</code></summary>

## [`RE/B/BSResource_IEntryDB.h`](../native/lib/commonlibf4/include/RE/B/BSResource_IEntryDB.h)

### `RE::BSResource::IEntryDB`

- [ ] `CancelLoads` — `virtual void ()`
- [ ] `DoLoadIfSameOrBetter` — `virtual bool (std::uint32_t)`
- [ ] `DoMergeLoadsFromTo` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `FlushReleases` — `virtual void ()`
- [ ] `UserFlush` — `virtual std::uint32_t (NotifyLoadDone *, std::uint32_t)`

### `RE::BSResource::IEntryDB::NotifyLoadDone`

- [ ] `operator()` — `virtual void ()`

### `RE::BSResource::IEntryDB::PostFlushNotify`

- [ ] `DoOnFinalize` — `virtual void ()`
- [ ] `DoOnNotify` — `virtual bool ()`

</details>

<details>
<summary><code>RE/B/BSResource_Location.h</code></summary>

## [`RE/B/BSResource_Location.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Location.h)

### `RE::BSResource::Location`

- [ ] `DoCreateAsyncStream` — `virtual ErrorCode (const char *, BSTSmartPointer<AsyncStream> &, Location *&, bool, LocationTraverser *)`
- [ ] `DoCreateStream` — `virtual ErrorCode (const char *, BSTSmartPointer<Stream> &, Location *&, bool, LocationTraverser *)`
- [ ] `DoDelete` — `virtual ErrorCode (const char *)`
- [ ] `DoGetInfo` — `virtual ErrorCode (const char *, Info &, Location *&)`
- [ ] `DoGetInfo` — `virtual ErrorCode (const char *, Info &, LocationTraverser *)`
- [ ] `DoGetMinimumAsyncPacketSize` — `virtual std::uint32_t () const`
- [ ] `DoGetName` — `virtual const char *() const`
- [ ] `DoMount` — `virtual ErrorCode ()`
- [ ] `DoQBufferHint` — `virtual std::uint32_t () const`
- [ ] `DoTraversePrefix` — `virtual ErrorCode (const char *, LocationTraverser &)`
- [ ] `DoUnmount` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSResource_LooseFileStreamBase.h</code></summary>

## [`RE/B/BSResource_LooseFileStreamBase.h`](../native/lib/commonlibf4/include/RE/B/BSResource_LooseFileStreamBase.h)

### `RE::BSResource::LooseFileStreamBase`

- [ ] `GetDirName` — `std::string_view () const`
- [ ] `GetFileName` — `std::string_view () const`
- [ ] `GetPrefix` — `std::string_view () const`

</details>

<details>
<summary><code>RE/B/BSResource_Stream.h</code></summary>

## [`RE/B/BSResource_Stream.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Stream.h)

### `RE::BSResource::Stream`

- [ ] `CreateAsync` — `ErrorCode (BSTSmartPointer<AsyncStream> &) const`
- [ ] `CreateOp` — `ErrorCode (BSTSmartPointer<ICacheDriveOp> &, const char *) const`
- [ ] `DoClone` — `virtual void (BSTSmartPointer<Stream> &) const`
- [ ] `DoCreateAsync` — `virtual ErrorCode (BSTSmartPointer<AsyncStream> &) const`
- [ ] `DoCreateOp` — `virtual ErrorCode (BSTSmartPointer<ICacheDriveOp> &, const char *) const`
- [ ] `DoGetIsFromArchive` — `virtual bool () const`
- [ ] `DoGetName` — `virtual bool (BSFixedString &) const`
- [ ] `DoPrefetchAll` — `virtual ErrorCode (std::uint32_t) const`
- [ ] `DoPrefetchAt` — `virtual ErrorCode (std::uint64_t, std::uint64_t, std::uint32_t) const`
- [ ] `DoQTaggedPrioritizedReadSupported` — `virtual bool () const`
- [ ] `DoRead` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t &) const`
- [ ] `DoReadAt` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t, std::uint64_t &) const`
- [ ] `DoSeek` — `virtual ErrorCode (std::int64_t, SeekMode, std::uint64_t &) const`
- [ ] `DoSetEndOfStream` — `virtual ErrorCode ()`
- [ ] `DoStartTaggedPrioritizedRead` — `virtual ErrorCode (void *, std::uint64_t, std::uint64_t, std::uint32_t, volatile std::uint32_t *, std::uint32_t &, BSEventFlag *) const`
- [ ] `DoWaitTags` — `virtual ErrorCode (volatile std::uint32_t *, std::uint32_t, BSEventFlag *) const`
- [ ] `DoWrite` — `virtual ErrorCode (const void *, std::uint64_t, std::uint64_t &) const`
- [ ] `GetName` — `bool (BSFixedString &) const`
- [ ] `Open` — `ErrorCode (bool, bool)`
- [ ] `PrefetchAll` — `ErrorCode (std::uint32_t) const`
- [ ] `PrefetchAt` — `ErrorCode (std::uint64_t, std::uint64_t, std::uint32_t) const`
- [ ] `QBuffered` — `std::uint32_t () const`
- [ ] `QFullReadHint` — `std::uint32_t () const`
- [ ] `QTaggedPrioritizedReadSupported` — `bool () const`
- [ ] `Read` — `ErrorCode (void *, std::uint64_t, std::uint64_t &) const`
- [ ] `ReadAt` — `ErrorCode (void *, std::uint64_t, std::uint64_t, std::uint64_t &) const`
- [ ] `Seek` — `ErrorCode (std::uint64_t, SeekMode, std::uint64_t &) const`
- [ ] `SetEndOfStream` — `ErrorCode ()`
- [ ] `StartTaggedPrioritizedRead` — `ErrorCode (void *, std::uint64_t, std::uint64_t, std::uint32_t, volatile std::uint32_t *, std::uint32_t &, BSEventFlag *) const`
- [ ] `WaitTags` — `ErrorCode (volatile std::uint32_t *, std::uint32_t, BSEventFlag *) const`
- [ ] `Write` — `ErrorCode (const void *, std::uint64_t, std::uint64_t &) const`

</details>

<details>
<summary><code>RE/B/BSResource_StreamBase.h</code></summary>

## [`RE/B/BSResource_StreamBase.h`](../native/lib/commonlibf4/include/RE/B/BSResource_StreamBase.h)

### `RE::BSResource::StreamBase`

- [ ] `DecRef` — `std::uint32_t ()`
- [ ] `DoClose` — `virtual void ()`
- [ ] `DoGetInfo` — `virtual ErrorCode (Info &)`
- [ ] `DoGetKey` — `virtual std::uint64_t () const`
- [ ] `DoOpen` — `virtual ErrorCode ()`
- [ ] `IncRef` — `std::uint32_t ()`
- [ ] `IsWritable` — `bool () const`

</details>

<details>
<summary><code>RE/B/BSScaleformManager.h</code></summary>

## [`RE/B/BSScaleformManager.h`](../native/lib/commonlibf4/include/RE/B/BSScaleformManager.h)

### `RE::BSScaleformManager`

- [ ] `GetSingleton` — `static BSScaleformManager *()`
- [ ] `GetTranslator` — `BSScaleformTranslator *() const`
- [ ] `IsNameValid` — `bool (const char *)`
- [ ] `LoadMovie` — `bool (IMenu &, Scaleform::Ptr<Scaleform::GFx::Movie> &, const char *, const char *, ScaleModeType, float)`
- [ ] `LoadMovieEx` — `bool (IMenu &, std::string_view, std::string_view, ScaleModeType, float)`

</details>

<details>
<summary><code>RE/B/BSScaleformRenderer.h</code></summary>

## [`RE/B/BSScaleformRenderer.h`](../native/lib/commonlibf4/include/RE/B/BSScaleformRenderer.h)

### `RE::BSScaleformRenderer`

- [ ] `Initialize` — `void ()`

</details>

<details>
<summary><code>RE/B/BSScaleformTranslator.h</code></summary>

## [`RE/B/BSScaleformTranslator.h`](../native/lib/commonlibf4/include/RE/B/BSScaleformTranslator.h)

### `RE::BSScaleformTranslator`

- [ ] `AddTranslations` — `void (BSStreamParser<wchar_t> *)`
- [ ] `AddTranslationsFile` — `void (const char *)`
- [ ] `AddTranslationsMod` — `void (const char *)`

</details>

<details>
<summary><code>RE/B/BSSceneGraph.h</code></summary>

## [`RE/B/BSSceneGraph.h`](../native/lib/commonlibf4/include/RE/B/BSSceneGraph.h)

### `RE::BSSceneGraph`

- [ ] `GetFarDistance` — `virtual float ()`
- [ ] `GetNearDistance` — `virtual float ()`
- [ ] `SetViewDistanceBasedOnFrameRate` — `virtual void (float)`

</details>

<details>
<summary><code>RE/B/BSScriptUtil.h</code></summary>

## [`RE/B/BSScriptUtil.h`](../native/lib/commonlibf4/include/RE/B/BSScriptUtil.h)

### `RE::BSScript`

- [ ] `<deduction guide for NativeFunction>` — `template: auto (std::string_view, std::string_view, R (*)(IVirtualMachine &, std::uint32_t, S, Args...), bool) -> NativeFunction<R (IVirtualMachine &, std::uint32_t, S, Args...), true, R, S, Args...>`
- [ ] `<deduction guide for NativeFunction>` — `template: auto (std::string_view, std::string_view, R (*)(S, Args...), bool) -> NativeFunction<R (S, Args...), false, R, S, Args...>`
- [ ] `GetTypeInfo` — `template: std::optional<TypeInfo> ()`
- [ ] `GetVMTypeID` — `template: std::uint32_t () noexcept`
- [ ] `PackVariable` — `template: void (Variable &, T &&)`
- [ ] `PackVariable` — `template: void (Variable &, T)`
- [ ] `PackVariable` — `template: void (Variable &, const volatile T *)`
- [ ] `UnpackVariable` — `template: T (const Variable &)`
- [ ] `UnpackVariable` — `template: T *(const Variable &)`
- [ ] `UnpackVariable` — `template: const T *(const Variable &)`
- [ ] `UnpackVariable` — `template: std::monostate (const Variable &)`

### `RE::BSScript::NativeFunction<F, LONG, R, S, Args>`

- [ ] `HasStub` — `virtual bool () const`
- [ ] `MarshallAndDispatch` — `virtual bool (Variable &, Internal::VirtualMachine &, std::uint32_t, Variable &, const StackFrame &) const`
- [ ] `NativeFunction<F, LONG, R, S, Args...>` — `template: void (std::string_view, std::string_view, Fn, bool)`

### `RE::BSScript::detail`

- [ ] `DispatchHelper` — `template: decltype(auto) (Variable &, Internal::VirtualMachine &, std::uint32_t, const StackFrame &, Stack &, const std::function<F> &, std::index_sequence<I...>)`
- [ ] `GetTypeInfo` — `template: std::optional<TypeInfo> ()`
- [ ] `PackVariable` — `template: void (Variable &, T &&)`
- [ ] `PackVariables` — `template: BSScrapArray<Variable> (Args &&...)`
- [ ] `UnpackVariable` — `template: T (const Variable &)`
- [ ] `ValidateParameter` — `template: bool () noexcept`
- [ ] `ValidateReturn` — `template: bool () noexcept`
- [ ] `make_structure_tag` — `template: auto (REX::TStaticString<CharT, N1>, REX::TStaticString<CharT, N2>) noexcept -> REX::TStaticString<CharT, N1 + 1 + N2>`

### `RE::BSScript::detail::wrapper_accessor`

- [ ] `construct` — `template: T (const Variable &)`
- [ ] `get_proxy` — `template: auto (T &&)`

### `RE::BSScript::structure_wrapper<Object, Structure>`

- [ ] `find` — `template: std::optional<T> (std::string_view, bool) const`
- [ ] `insert` — `template: bool (std::string_view, T &&)`

</details>

<details>
<summary><code>RE/B/BSScript_Array.h</code></summary>

## [`RE/B/BSScript_Array.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Array.h)

### `RE::BSScript::Array`

- [ ] `back` — `const_reference () const`
- [ ] `back` — `reference ()`
- [ ] `begin` — `const_iterator () const noexcept`
- [ ] `begin` — `iterator () noexcept`
- [ ] `cbegin` — `const_iterator () const noexcept`
- [ ] `cend` — `const_iterator () const noexcept`
- [ ] `crbegin` — `const_reverse_iterator () const noexcept`
- [ ] `crend` — `const_reverse_iterator () const noexcept`
- [ ] `data` — `const_pointer () const noexcept`
- [ ] `data` — `pointer () noexcept`
- [ ] `empty` — `bool () const noexcept`
- [ ] `end` — `const_iterator () const noexcept`
- [ ] `end` — `iterator () noexcept`
- [ ] `front` — `const_reference () const`
- [ ] `front` — `reference ()`
- [ ] `max_size` — `size_type () const noexcept`
- [ ] `operator[]` — `const_reference (size_type) const`
- [ ] `operator[]` — `reference (size_type)`
- [ ] `rbegin` — `const_reverse_iterator () const noexcept`
- [ ] `rbegin` — `reverse_iterator () noexcept`
- [ ] `rend` — `const_reverse_iterator () const noexcept`
- [ ] `rend` — `reverse_iterator () noexcept`
- [ ] `size` — `size_type () const noexcept`
- [ ] `type` — `TypeInfo::RawType () const`
- [ ] `type_info` — `TypeInfo &()`
- [ ] `type_info` — `const TypeInfo &() const`

</details>

<details>
<summary><code>RE/B/BSScript_ArrayWrapper.h</code></summary>

## [`RE/B/BSScript_ArrayWrapper.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ArrayWrapper.h)

### `RE::BSScript::ArrayWrapper<BSScript::Variable>`

- [ ] `ReplaceArray` — `void (BSScrapArray<Variable> &, IVirtualMachine &)`

</details>

<details>
<summary><code>RE/B/BSScript_CompiledScriptLoader.h</code></summary>

## [`RE/B/BSScript_CompiledScriptLoader.h`](../native/lib/commonlibf4/include/RE/B/BSScript_CompiledScriptLoader.h)

### `RE::BSScript::CompiledScriptLoader`

- [ ] `Clone` — `virtual ILoader *() const`
- [ ] `GetClass` — `virtual bool (const char *, UnlinkedTypes::Object &)`
- [ ] `SetScriptStore` — `virtual void (const BSTSmartPointer<IStore> &)`

</details>

<details>
<summary><code>RE/B/BSScript_ErrorLogger.h</code></summary>

## [`RE/B/BSScript_ErrorLogger.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ErrorLogger.h)

### `RE::BSScript::ErrorLogger`

- [ ] `PostErrorImpl` — `virtual void (const ICachedErrorMessage *, Severity)`
- [ ] `ResetImpl` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSScript_ICachedErrorMessage.h</code></summary>

## [`RE/B/BSScript_ICachedErrorMessage.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ICachedErrorMessage.h)

### `RE::BSScript::ICachedErrorMessage`

- [ ] `GetErrorMsg` — `virtual void (BSFixedString &) const`

</details>

<details>
<summary><code>RE/B/BSScript_IClientVM.h</code></summary>

## [`RE/B/BSScript_IClientVM.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IClientVM.h)

### `RE::BSScript::IClientVM`

- [ ] `IsVMFrozen` — `virtual bool () const`
- [ ] `PreSave` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSScript_IComplexType.h</code></summary>

## [`RE/B/BSScript_IComplexType.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IComplexType.h)

### `RE::BSScript::IComplexType`

- [ ] `GetRawType` — `virtual TypeInfo::RawType () const`
- [ ] `IsObject` — `bool () const`

</details>

<details>
<summary><code>RE/B/BSScript_IHandleReaderWriter.h</code></summary>

## [`RE/B/BSScript_IHandleReaderWriter.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IHandleReaderWriter.h)

### `RE::BSScript::IHandleReaderWriter`

- [ ] `GetHandleVersion` — `virtual std::uint16_t () const`
- [ ] `ReadHandle` — `virtual bool (const BSStorage &, std::uint64_t &) const`
- [ ] `ReadHandleNoRemap` — `virtual bool (const BSStorage &, std::uint64_t &) const`
- [ ] `WriteHandle` — `virtual bool (BSStorage &, std::uint64_t) const`

</details>

<details>
<summary><code>RE/B/BSScript_ILoader.h</code></summary>

## [`RE/B/BSScript_ILoader.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ILoader.h)

### `RE::BSScript::ILoader`

- [ ] `Clone` — `virtual ILoader *() const`
- [ ] `GetClass` — `virtual bool (const char *, UnlinkedTypes::Object &)`
- [ ] `SetScriptStore` — `virtual void (const BSTSmartPointer<IStore> &)`

</details>

<details>
<summary><code>RE/B/BSScript_IMemoryPagePolicy.h</code></summary>

## [`RE/B/BSScript_IMemoryPagePolicy.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IMemoryPagePolicy.h)

### `RE::BSScript::IMemoryPagePolicy`

- [ ] `AllocatePage` — `virtual AllocationStatus (std::uint32_t, NewPageStrategy, BSTAutoPointer<MemoryPage> &)`
- [ ] `DisposePage` — `virtual void (BSTAutoPointer<MemoryPage> &)`
- [ ] `GetLargestAvailablePage` — `virtual AllocationStatus (BSTAutoPointer<MemoryPage> &)`
- [ ] `MaximumPageSize` — `virtual std::uint32_t () const`
- [ ] `MaximumStackDepth` — `virtual std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BSScript_IObjectHandlePolicy.h</code></summary>

## [`RE/B/BSScript_IObjectHandlePolicy.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IObjectHandlePolicy.h)

### `RE::BSScript::IObjectHandlePolicy`

- [ ] `ConvertHandleToString` — `virtual void (std::size_t, BSFixedString &) const`
- [ ] `EmptyHandle` — `virtual std::size_t () const`
- [ ] `GetHandleForObject` — `virtual std::size_t (std::uint32_t, const void *) const`
- [ ] `GetHandleScriptsMovedFrom` — `virtual std::size_t (std::size_t) const`
- [ ] `GetHandleType` — `virtual bool (std::size_t, std::uint32_t &) const`
- [ ] `GetObjectForHandle` — `virtual void *(std::uint32_t, std::size_t) const`
- [ ] `GetParentHandle` — `virtual std::size_t (std::size_t) const`
- [ ] `GetSaveRemappedHandle` — `virtual std::size_t (std::size_t) const`
- [ ] `HandleIsType` — `virtual bool (std::uint32_t, std::size_t) const`
- [ ] `HasParent` — `virtual bool (std::size_t) const`
- [ ] `IsHandleLoaded` — `virtual bool (std::size_t) const`
- [ ] `IsHandleObjectAvailable` — `virtual bool (std::size_t) const`
- [ ] `PersistHandle` — `virtual void (std::size_t)`
- [ ] `ReleaseHandle` — `virtual void (std::size_t)`
- [ ] `ShouldAttemptToCleanHandle` — `virtual bool (std::size_t) const`

</details>

<details>
<summary><code>RE/B/BSScript_IObjectProcessor.h</code></summary>

## [`RE/B/BSScript_IObjectProcessor.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IObjectProcessor.h)

### `RE::BSScript::IObjectProcessor`

- [ ] `Clone` — `virtual IObjectProcessor *()`
- [ ] `Process` — `virtual bool (const BSFixedString &)`
- [ ] `SetLoader` — `virtual void (ILoader *)`

</details>

<details>
<summary><code>RE/B/BSScript_ISavePatcherInterface.h</code></summary>

## [`RE/B/BSScript_ISavePatcherInterface.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ISavePatcherInterface.h)

### `RE::BSScript::ISavePatcherInterface`

- [ ] `PatchStackFrame` — `virtual void (StackFrame &, IVirtualMachine &)`

</details>

<details>
<summary><code>RE/B/BSScript_IStackCallbackFunctor.h</code></summary>

## [`RE/B/BSScript_IStackCallbackFunctor.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IStackCallbackFunctor.h)

### `RE::BSScript::IStackCallbackFunctor`

- [ ] `CallCanceled` — `virtual void ()`
- [ ] `CallQueued` — `virtual void ()`
- [ ] `CanSave` — `virtual bool ()`
- [ ] `EndMultiDispatch` — `virtual void ()`
- [ ] `StartMultiDispatch` — `virtual void ()`
- [ ] `operator()` — `virtual void (BSScript::Variable)`

</details>

<details>
<summary><code>RE/B/BSScript_IStackCallbackSaveInterface.h</code></summary>

## [`RE/B/BSScript_IStackCallbackSaveInterface.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IStackCallbackSaveInterface.h)

### `RE::BSScript::IStackCallbackSaveInterface`

- [ ] `LoadStackCallback` — `virtual bool (const BSStorage &, bool &, BSTSmartPointer<IStackCallbackFunctor> &) const`
- [ ] `SaveStackCallback` — `virtual bool (BSStorage &, const BSTSmartPointer<IStackCallbackFunctor> &) const`

</details>

<details>
<summary><code>RE/B/BSScript_IVMDebugInterface.h</code></summary>

## [`RE/B/BSScript_IVMDebugInterface.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IVMDebugInterface.h)

### `RE::BSScript::IVMDebugInterface`

- [ ] `DumpEventRelayInformationToLog` — `virtual void (const char *, uint64_t, const BSFixedString &) const`
- [ ] `DumpPersistenceInformationToLog` — `virtual void (const char *, uint64_t) const`
- [ ] `DumpRunningStacksToLog` — `virtual void ()`
- [ ] `DumpStackFrameToLog` — `virtual void (std::uint32_t, std::uint32_t, bool)`
- [ ] `GetStackFrame` — `virtual void (std::uint32_t, std::uint32_t, bool, BSFixedString &)`

</details>

<details>
<summary><code>RE/B/BSScript_IVMObjectBindInterface.h</code></summary>

## [`RE/B/BSScript_IVMObjectBindInterface.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IVMObjectBindInterface.h)

### `RE::BSScript::IVMObjectBindInterface`

- [ ] `BindObject` — `virtual void (BSTSmartPointer<Object> &, std::uint64_t, bool)`
- [ ] `CreateObjectWithProperties` — `virtual bool (const BSFixedString &, std::uint32_t, BSTSmartPointer<Object> &)`
- [ ] `GetBoundHandle` — `virtual std::uint64_t (const BSTSmartPointer<Object> &) const`
- [ ] `HandleCObjectDeletion` — `virtual void (std::uint64_t)`
- [ ] `HandleLoadedBinding` — `virtual void (BSTSmartPointer<Object> &, std::uint64_t, bool)`
- [ ] `InitObjectProperties` — `virtual bool (BSTSmartPointer<Object> &, void *, bool)`
- [ ] `RemoveAllBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `RemoveAllDiskLoadedBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `TypeCanBeBound` — `virtual void (const BSFixedString &, std::uint64_t)`
- [ ] `UnbindObject` — `virtual void (const BSTSmartPointer<Object> &)`

</details>

<details>
<summary><code>RE/B/BSScript_IVirtualMachine.h</code></summary>

## [`RE/B/BSScript_IVirtualMachine.h`](../native/lib/commonlibf4/include/RE/B/BSScript_IVirtualMachine.h)

### `RE::BSScript::IVirtualMachine`

- [ ] `AddEventRelay` — `virtual bool (std::uint64_t, const BSFixedString &, const BSTSmartPointer<Object> &)`
- [ ] `BindNativeMethod` — `template: void (std::string_view, std::string_view, F, std::optional<bool>, bool)`
- [ ] `BindNativeMethod` — `virtual bool (IFunction *)`
- [ ] `CalculateFullReloadList` — `virtual void (const BSTSet<BSFixedString> &, BSTObjectArena<BSFixedString> &) const`
- [ ] `CastObject` — `virtual bool (const BSTSmartPointer<Object> &, const BSTSmartPointer<ObjectTypeInfo> &, BSTSmartPointer<Object> &)`
- [ ] `CreateArray` — `virtual bool (TypeInfo::RawType, const BSFixedString &, std::uint32_t, BSTSmartPointer<Array> &)`
- [ ] `CreateArray` — `virtual bool (const TypeInfo &, std::uint32_t, BSTSmartPointer<Array> &)`
- [ ] `CreateObject` — `virtual bool (const BSFixedString &, BSTSmartPointer<Object> &)`
- [ ] `CreateObject` — `virtual bool (const BSFixedString &, const BSTScrapHashMap<BSFixedString, Variable> &, BSTSmartPointer<Object> &)`
- [ ] `CreateStruct` — `virtual bool (const BSFixedString &, BSTSmartPointer<Struct> &)`
- [ ] `DispatchMethodCall` — `template: bool (std::uint64_t, const BSFixedString &, const BSFixedString &, const BSTSmartPointer<IStackCallbackFunctor> &, Args...)`
- [ ] `DispatchMethodCall` — `virtual bool (const BSTSmartPointer<Object> &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `DispatchMethodCall` — `virtual bool (std::uint64_t, const BSFixedString &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `DispatchStaticCall` — `template: bool (const BSFixedString &, const BSFixedString &, const BSTSmartPointer<IStackCallbackFunctor> &, Args...)`
- [ ] `DispatchStaticCall` — `virtual bool (const BSFixedString &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `DispatchUnboundMethodCall` — `virtual bool (std::uint64_t, const BSTSmartPointer<BoundScript> &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `FindBoundObject` — `virtual bool (std::uint64_t, const char *, bool, BSTSmartPointer<Object> &, bool) const`
- [ ] `ForEachBoundObject` — `virtual void (std::uint64_t, const BSTThreadScrapFunction<BSContainer::ForEachResult (Object *)> &)`
- [ ] `GetChildStructTypes` — `virtual bool (const BSFixedString &, BSTObjectArena<BSFixedString> &) const`
- [ ] `GetErrorLogger` — `virtual ErrorLogger &() const`
- [ ] `GetObjectBindPolicy` — `virtual ObjectBindPolicy &()`
- [ ] `GetObjectBindPolicy` — `virtual const ObjectBindPolicy &() const`
- [ ] `GetObjectHandlePolicy` — `virtual IObjectHandlePolicy &()`
- [ ] `GetObjectHandlePolicy` — `virtual const IObjectHandlePolicy &() const`
- [ ] `GetParentNativeType` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `GetPropertyValue` — `virtual bool (const BSTSmartPointer<Object> &, const char *, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `GetSavePatcherInterface` — `virtual ISavePatcherInterface &()`
- [ ] `GetScriptObjectType` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `GetScriptObjectType` — `virtual bool (std::uint32_t, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `GetScriptObjectTypeNoLoad` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &) const`
- [ ] `GetScriptObjectTypeNoLoad` — `virtual bool (std::uint32_t, BSTSmartPointer<ObjectTypeInfo> &) const`
- [ ] `GetScriptObjectsWithATypeID` — `virtual void (BSScrapArray<BSFixedString> &) const`
- [ ] `GetScriptStructType` — `virtual bool (const BSFixedString &, BSTSmartPointer<StructTypeInfo> &)`
- [ ] `GetScriptStructTypeNoLoad` — `virtual bool (const BSFixedString &, BSTSmartPointer<StructTypeInfo> &) const`
- [ ] `GetTypeIDForScriptObject` — `virtual bool (const BSFixedString &, std::uint32_t &) const`
- [ ] `GetVariableValue` — `virtual bool (const BSTSmartPointer<Object> &, std::uint32_t, Variable &) const`
- [ ] `GetVariableValue` — `virtual bool (std::uint64_t, const BSFixedString &, std::uint32_t, Variable &) const`
- [ ] `HandleImplementsEvent` — `virtual bool (std::uint64_t, const BSFixedString &) const`
- [ ] `IsCompletelyFrozen` — `virtual bool () const`
- [ ] `IsWaitingOnLatent` — `virtual bool (std::uint32_t) const`
- [ ] `MoveBoundObjects` — `virtual void (std::uint64_t, std::uint64_t)`
- [ ] `PostCachedErrorToLogger` — `virtual void (const ICachedErrorMessage &, ErrorLogger::Severity) const`
- [ ] `PostCachedErrorToLogger` — `virtual void (const ICachedErrorMessage &, std::uint32_t, ErrorLogger::Severity) const`
- [ ] `PostError` — `void (std::string_view, std::uint32_t, ErrorLogger::Severity)`
- [ ] `RegisterForLogEvent` — `virtual void (BSTEventSink<LogEvent> *)`
- [ ] `RegisterForStatsEvent` — `virtual void (BSTEventSink<StatsEvent> *)`
- [ ] `RegisterObjectType` — `virtual bool (std::uint32_t, const char *)`
- [ ] `ReloadType` — `virtual bool (const char *)`
- [ ] `RemoveAllEventRelays` — `virtual void (const BSTSmartPointer<Object> &)`
- [ ] `RemoveEventRelay` — `virtual void (std::uint64_t, const BSFixedString &, const BSTSmartPointer<Object> &)`
- [ ] `ResetAllBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `ReturnFromLatent` — `virtual void (std::uint32_t, const Variable &)`
- [ ] `SendEvent` — `virtual void (std::uint64_t, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTThreadScrapFunction<bool (const BSTSmartPointer<Object> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `SetCallableFromTasklets` — `virtual void (const char *, const char *, bool)`
- [ ] `SetCallableFromTasklets` — `virtual void (const char *, const char *, const char *, bool)`
- [ ] `SetLinkedCallback` — `virtual void (ITypeLinkedCallback *)`
- [ ] `SetLoader` — `virtual void (ILoader *)`
- [ ] `SetOverstressed` — `virtual void (bool)`
- [ ] `SetPropertyValue` — `virtual bool (const BSTSmartPointer<Object> &, const char *, const Variable &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `TasksToJobs` — `virtual void (JobList &)`
- [ ] `TypeIsValid` — `virtual bool (const BSFixedString &)`
- [ ] `UnregisterForLogEvent` — `virtual void (BSTEventSink<LogEvent> *)`
- [ ] `UnregisterForStatsEvent` — `virtual void (BSTEventSink<StatsEvent> *)`
- [ ] `Update` — `virtual void (float)`
- [ ] `UpdateTasklets` — `virtual void (float)`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_CodeTasklet.h</code></summary>

## [`RE/B/BSScript_Internal_CodeTasklet.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_CodeTasklet.h)

### `RE::BSScript::Internal::CodeTasklet`

- [ ] `GetFunctionCallInfo` — `virtual bool (CallType &, BSTSmartPointer<ObjectTypeInfo> &, BSFixedString &, Variable &, BSScrapArray<Variable> &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_IFuncCallQuery.h</code></summary>

## [`RE/B/BSScript_Internal_IFuncCallQuery.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_IFuncCallQuery.h)

### `RE::BSScript::Internal::IFuncCallQuery`

- [ ] `GetFunctionCallInfo` — `virtual bool (CallType &, BSTSmartPointer<ObjectTypeInfo> &, BSFixedString &, Variable &, BSScrapArray<Variable> &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_IFunction.h</code></summary>

## [`RE/B/BSScript_Internal_IFunction.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_IFunction.h)

### `RE::BSScript::IFunction`

- [ ] `Call` — `virtual CallResult (const BSTSmartPointer<Stack> &, ErrorLogger &, Internal::VirtualMachine &, bool) const`
- [ ] `CanBeCalledFromTasklets` — `virtual bool () const`
- [ ] `GetDocString` — `virtual const BSFixedString &() const`
- [ ] `GetFunctionType` — `virtual FunctionType () const`
- [ ] `GetIsEmpty` — `virtual bool () const`
- [ ] `GetIsNative` — `virtual bool () const`
- [ ] `GetIsStatic` — `virtual bool () const`
- [ ] `GetName` — `virtual const BSFixedString &() const`
- [ ] `GetObjectTypeName` — `virtual const BSFixedString &() const`
- [ ] `GetParam` — `virtual void (std::uint32_t, BSFixedString &, TypeInfo &) const`
- [ ] `GetParamCount` — `virtual std::uint32_t () const`
- [ ] `GetReturnType` — `virtual TypeInfo () const`
- [ ] `GetSourceFilename` — `virtual const BSFixedString &() const`
- [ ] `GetStackFrameSize` — `virtual std::uint32_t () const`
- [ ] `GetStateName` — `virtual const BSFixedString &() const`
- [ ] `GetUserFlags` — `virtual std::uint32_t () const`
- [ ] `GetVarNameForStackIndex` — `virtual bool (std::uint32_t, BSFixedString &) const`
- [ ] `InsertLocals` — `virtual void (StackFrame &) const`
- [ ] `SetCallableFromTasklets` — `virtual void (bool)`
- [ ] `TranslateIPToLineNumber` — `virtual bool (std::uint32_t, std::uint32_t &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_IProfilePolicy.h</code></summary>

## [`RE/B/BSScript_Internal_IProfilePolicy.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_IProfilePolicy.h)

### `RE::BSScript::IProfilePolicy`

- [ ] `StackFramePopQueued` — `virtual void (std::uint32_t, std::uint32_t, const Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`
- [ ] `StackFramePopped` — `virtual void (std::uint32_t, std::uint32_t, const Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`
- [ ] `StackFramePushQueued` — `virtual void (std::uint32_t, std::uint32_t, const BSTSmartPointer<Internal::IFuncCallQuery> &)`
- [ ] `StackFramePushed` — `virtual void (std::uint32_t, std::uint32_t, const Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_IVMSaveLoadInterface.h</code></summary>

## [`RE/B/BSScript_Internal_IVMSaveLoadInterface.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_IVMSaveLoadInterface.h)

### `RE::BSScript::IVMSaveLoadInterface`

- [ ] `CleanupLoad` — `virtual void ()`
- [ ] `CleanupSave` — `virtual void ()`
- [ ] `CreateEmptyTasklet` — `virtual bool (Stack *, BSTSmartPointer<Internal::CodeTasklet, BSTSmartPointerIntrusiveRefCount> &)`
- [ ] `DropAllRunningData` — `virtual void ()`
- [ ] `GetArrayBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<Array, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `GetObjectBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<Object, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `GetObjectBySaveHandle` — `virtual bool (std::uint64_t, const TypeInfo &, BSTSmartPointer<Object, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `GetReadableStringTable` — `virtual Internal::ReadableStringTable &() const`
- [ ] `GetReadableTypeTable` — `virtual const Internal::ReadableTypeTable &() const`
- [ ] `GetSaveGameVersion` — `virtual unsigned short () const`
- [ ] `GetSaveHandleForArray` — `virtual std::uint64_t (const Array *) const`
- [ ] `GetSaveHandleForObject` — `virtual std::uint64_t (const Object *) const`
- [ ] `GetSaveHandleForStruct` — `virtual std::uint64_t (const Struct *) const`
- [ ] `GetStackByID` — `virtual bool (std::uint32_t, BSTSmartPointer<Stack, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `GetStructBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<Struct, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `GetWritableStringTable` — `virtual const Internal::WritableStringTable &()`
- [ ] `GetWritableStringTable` — `virtual const Internal::WritableStringTable &() const`
- [ ] `GetWritableTypeTable` — `virtual Internal::WritableTypeTable &()`
- [ ] `GetWritableTypeTable` — `virtual const Internal::WritableTypeTable &() const`
- [ ] `LoadGame` — `virtual bool (const BSStorage &, const IHandleReaderWriter &, bool &, bool &)`
- [ ] `MarkSaveInvalid` — `virtual void (BSStorage &)`
- [ ] `SaveGame` — `virtual bool (BSStorage &, const IHandleReaderWriter &, bool)`
- [ ] `SetSaveHandleForArray` — `virtual void (const Array *, std::uint64_t)`
- [ ] `SetSaveHandleForObject` — `virtual void (const Object *, std::uint64_t)`
- [ ] `SetSaveHandleForStruct` — `virtual void (const Struct *, std::uint64_t)`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_LinkerProcessor.h</code></summary>

## [`RE/B/BSScript_Internal_LinkerProcessor.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_LinkerProcessor.h)

### `RE::BSScript::LinkerProcessor`

- [ ] `Clone` — `virtual IObjectProcessor *()`
- [ ] `Process` — `virtual bool (const BSFixedString &)`
- [ ] `SetLoader` — `virtual void (ILoader *)`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_NativeFunctionBase.h</code></summary>

## [`RE/B/BSScript_Internal_NativeFunctionBase.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_NativeFunctionBase.h)

### `RE::BSScript::NF_util::NativeFunctionBase`

- [ ] `Call` — `virtual CallResult (const BSTSmartPointer<Stack> &, ErrorLogger &, Internal::VirtualMachine &, bool) const`
- [ ] `CanBeCalledFromTasklets` — `virtual bool () const`
- [ ] `GetDocString` — `virtual const BSFixedString &() const`
- [ ] `GetFunctionType` — `virtual FunctionType () const`
- [ ] `GetIsEmpty` — `virtual bool () const`
- [ ] `GetIsNative` — `virtual bool () const`
- [ ] `GetIsStatic` — `virtual bool () const`
- [ ] `GetName` — `virtual const BSFixedString &() const`
- [ ] `GetObjectTypeName` — `virtual const BSFixedString &() const`
- [ ] `GetParam` — `virtual void (std::uint32_t, BSFixedString &, TypeInfo &) const`
- [ ] `GetParamCount` — `virtual std::uint32_t () const`
- [ ] `GetReturnType` — `virtual TypeInfo () const`
- [ ] `GetSourceFilename` — `virtual const BSFixedString &() const`
- [ ] `GetStackFrameSize` — `virtual std::uint32_t () const`
- [ ] `GetStateName` — `virtual const BSFixedString &() const`
- [ ] `GetUserFlags` — `virtual std::uint32_t () const`
- [ ] `GetVarNameForStackIndex` — `virtual bool (std::uint32_t, BSFixedString &) const`
- [ ] `HasStub` — `virtual bool () const`
- [ ] `InsertLocals` — `virtual void (StackFrame &) const`
- [ ] `MarshallAndDispatch` — `virtual bool (Variable &, Internal::VirtualMachine &, std::uint32_t, Variable &, const StackFrame &) const`
- [ ] `SetCallableFromTasklets` — `virtual void (bool)`
- [ ] `TranslateIPToLineNumber` — `virtual bool (std::uint32_t, std::uint32_t &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_RawFuncCallQuery.h</code></summary>

## [`RE/B/BSScript_Internal_RawFuncCallQuery.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_RawFuncCallQuery.h)

### `RE::BSScript::Internal::RawFuncCallQuery`

- [ ] `GetFunctionCallInfo` — `virtual bool (CallType &, BSTSmartPointer<ObjectTypeInfo> &, BSFixedString &, Variable &, BSScrapArray<Variable> &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_ScriptFunction.h</code></summary>

## [`RE/B/BSScript_Internal_ScriptFunction.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_ScriptFunction.h)

### `RE::BSScript::Internal::ScriptFunction`

- [ ] `Call` — `virtual CallResult (const BSTSmartPointer<Stack> &, ErrorLogger &, Internal::VirtualMachine &, bool) const`
- [ ] `CanBeCalledFromTasklets` — `virtual bool () const`
- [ ] `GetDocString` — `virtual const BSFixedString &() const`
- [ ] `GetFunctionType` — `virtual FunctionType () const`
- [ ] `GetIsEmpty` — `virtual bool () const`
- [ ] `GetIsNative` — `virtual bool () const`
- [ ] `GetIsStatic` — `virtual bool () const`
- [ ] `GetName` — `virtual const BSFixedString &() const`
- [ ] `GetObjectTypeName` — `virtual const BSFixedString &() const`
- [ ] `GetParam` — `virtual void (std::uint32_t, BSFixedString &, TypeInfo &) const`
- [ ] `GetParamCount` — `virtual std::uint32_t () const`
- [ ] `GetReturnType` — `virtual TypeInfo () const`
- [ ] `GetSourceFilename` — `virtual const BSFixedString &() const`
- [ ] `GetStackFrameSize` — `virtual std::uint32_t () const`
- [ ] `GetStateName` — `virtual const BSFixedString &() const`
- [ ] `GetUserFlags` — `virtual std::uint32_t () const`
- [ ] `GetVarNameForStackIndex` — `virtual bool (std::uint32_t, BSFixedString &) const`
- [ ] `InsertLocals` — `virtual void (StackFrame &) const`
- [ ] `SetCallableFromTasklets` — `virtual void (bool)`
- [ ] `TranslateIPToLineNumber` — `virtual bool (std::uint32_t, std::uint32_t &) const`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_Stack.h</code></summary>

## [`RE/B/BSScript_Internal_Stack.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_Stack.h)

### `RE::BSScript::Stack`

- [ ] `GetPageForFrame` — `std::uint32_t (const StackFrame *) const`
- [ ] `GetStackFrameVariable` — `Variable &(const StackFrame *, std::uint32_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSScript_Internal_VirtualMachine.h</code></summary>

## [`RE/B/BSScript_Internal_VirtualMachine.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_VirtualMachine.h)

### `RE::BSScript::Internal::VirtualMachine`

- [ ] `AddEventRelay` — `virtual bool (std::uint64_t, const BSFixedString &, const BSTSmartPointer<Object> &)`
- [ ] `BindNativeMethod` — `virtual bool (IFunction *)`
- [ ] `BindObject` — `virtual void (BSTSmartPointer<Object> &, std::uint64_t, bool)`
- [ ] `CalculateFullReloadList` — `virtual void (const BSTSet<BSFixedString> &, BSTObjectArena<BSFixedString> &) const`
- [ ] `CastObject` — `virtual bool (const BSTSmartPointer<Object> &, const BSTSmartPointer<ObjectTypeInfo> &, BSTSmartPointer<Object> &)`
- [ ] `CleanupLoad` — `virtual void ()`
- [ ] `CleanupSave` — `virtual void ()`
- [ ] `CreateArray` — `virtual bool (TypeInfo::RawType, const BSFixedString &, std::uint32_t, BSTSmartPointer<Array> &)`
- [ ] `CreateArray` — `virtual bool (const TypeInfo &, std::uint32_t, BSTSmartPointer<Array> &)`
- [ ] `CreateEmptyTasklet` — `virtual bool (BSScript::Stack *, BSTSmartPointer<BSScript::Internal::CodeTasklet, BSTSmartPointerIntrusiveRefCount> &)`
- [ ] `CreateObject` — `virtual bool (const BSFixedString &, BSTSmartPointer<Object> &)`
- [ ] `CreateObject` — `virtual bool (const BSFixedString &, const BSTScrapHashMap<BSFixedString, Variable> &, BSTSmartPointer<Object> &)`
- [ ] `CreateObjectWithProperties` — `virtual bool (const BSFixedString &, std::uint32_t, BSTSmartPointer<Object> &)`
- [ ] `CreateStruct` — `virtual bool (const BSFixedString &, BSTSmartPointer<Struct> &)`
- [ ] `DispatchMethodCall` — `virtual bool (const BSTSmartPointer<Object> &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `DispatchMethodCall` — `virtual bool (std::uint64_t, const BSFixedString &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `DispatchStaticCall` — `virtual bool (const BSFixedString &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `DispatchUnboundMethodCall` — `virtual bool (std::uint64_t, const BSTSmartPointer<BoundScript> &, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `DropAllRunningData` — `virtual void ()`
- [ ] `DumpEventRelayInformationToLog` — `virtual void (const char *, uint64_t, const BSFixedString &) const`
- [ ] `DumpPersistenceInformationToLog` — `virtual void (const char *, uint64_t) const`
- [ ] `DumpRunningStacksToLog` — `virtual void ()`
- [ ] `DumpStackFrameToLog` — `virtual void (std::uint32_t, std::uint32_t, bool)`
- [ ] `FindBoundObject` — `virtual bool (std::uint64_t, const char *, bool, BSTSmartPointer<Object> &, bool) const`
- [ ] `ForEachBoundObject` — `virtual void (std::uint64_t, const BSTThreadScrapFunction<BSContainer::ForEachResult (Object *)> &)`
- [ ] `GetArrayBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<BSScript::Array, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `GetBoundHandle` — `virtual std::uint64_t (const BSTSmartPointer<Object> &) const`
- [ ] `GetChildStructTypes` — `virtual bool (const BSFixedString &, BSTObjectArena<BSFixedString> &) const`
- [ ] `GetErrorLogger` — `virtual ErrorLogger &() const`
- [ ] `GetObjectBindPolicy` — `virtual ObjectBindPolicy &()`
- [ ] `GetObjectBindPolicy` — `virtual const ObjectBindPolicy &() const`
- [ ] `GetObjectBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<BSScript::Object, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `GetObjectBySaveHandle` — `virtual bool (std::uint64_t, const BSScript::TypeInfo &, BSTSmartPointer<BSScript::Object, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `GetObjectHandlePolicy` — `virtual IObjectHandlePolicy &()`
- [ ] `GetObjectHandlePolicy` — `virtual const IObjectHandlePolicy &() const`
- [ ] `GetParentNativeType` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `GetPropertyValue` — `virtual bool (const BSTSmartPointer<Object> &, const char *, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `GetReadableStringTable` — `virtual BSScript::Internal::ReadableStringTable &() const`
- [ ] `GetReadableTypeTable` — `virtual const BSScript::Internal::ReadableTypeTable &() const`
- [ ] `GetSaveGameVersion` — `virtual unsigned short () const`
- [ ] `GetSaveHandleForArray` — `virtual std::uint64_t (const BSScript::Array *) const`
- [ ] `GetSaveHandleForObject` — `virtual std::uint64_t (const BSScript::Object *) const`
- [ ] `GetSaveHandleForStruct` — `virtual std::uint64_t (const BSScript::Struct *) const`
- [ ] `GetSavePatcherInterface` — `virtual ISavePatcherInterface &()`
- [ ] `GetScriptObjectType` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `GetScriptObjectType` — `virtual bool (std::uint32_t, BSTSmartPointer<ObjectTypeInfo> &)`
- [ ] `GetScriptObjectTypeNoLoad` — `virtual bool (const BSFixedString &, BSTSmartPointer<ObjectTypeInfo> &) const`
- [ ] `GetScriptObjectTypeNoLoad` — `virtual bool (std::uint32_t, BSTSmartPointer<ObjectTypeInfo> &) const`
- [ ] `GetScriptObjectsWithATypeID` — `virtual void (BSScrapArray<BSFixedString> &) const`
- [ ] `GetScriptStructType` — `virtual bool (const BSFixedString &, BSTSmartPointer<StructTypeInfo> &)`
- [ ] `GetScriptStructTypeNoLoad` — `virtual bool (const BSFixedString &, BSTSmartPointer<StructTypeInfo> &) const`
- [ ] `GetSingleton` — `static VirtualMachine *()`
- [ ] `GetStackByID` — `virtual bool (std::uint32_t, BSTSmartPointer<BSScript::Stack, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `GetStackFrame` — `virtual void (std::uint32_t, std::uint32_t, bool, BSFixedString &)`
- [ ] `GetStructBySaveHandle` — `virtual bool (std::uint64_t, BSTSmartPointer<BSScript::Struct, BSTSmartPointerIntrusiveRefCount> &) const`
- [ ] `GetTypeIDForScriptObject` — `virtual bool (const BSFixedString &, std::uint32_t &) const`
- [ ] `GetVariableValue` — `virtual bool (const BSTSmartPointer<Object> &, std::uint32_t, Variable &) const`
- [ ] `GetVariableValue` — `virtual bool (std::uint64_t, const BSFixedString &, std::uint32_t, Variable &) const`
- [ ] `GetWritableStringTable` — `virtual const BSScript::Internal::WritableStringTable &()`
- [ ] `GetWritableStringTable` — `virtual const BSScript::Internal::WritableStringTable &() const`
- [ ] `GetWritableTypeTable` — `virtual BSScript::Internal::WritableTypeTable &()`
- [ ] `GetWritableTypeTable` — `virtual const BSScript::Internal::WritableTypeTable &() const`
- [ ] `HandleCObjectDeletion` — `virtual void (std::uint64_t)`
- [ ] `HandleImplementsEvent` — `virtual bool (std::uint64_t, const BSFixedString &) const`
- [ ] `HandleLoadedBinding` — `virtual void (BSTSmartPointer<Object> &, std::uint64_t, bool)`
- [ ] `InitObjectProperties` — `virtual bool (BSTSmartPointer<Object> &, void *, bool)`
- [ ] `IsCompletelyFrozen` — `virtual bool () const`
- [ ] `IsWaitingOnLatent` — `virtual bool (std::uint32_t) const`
- [ ] `LoadGame` — `virtual bool (const BSStorage &, const BSScript::IHandleReaderWriter &, bool &, bool &)`
- [ ] `MarkSaveInvalid` — `virtual void (BSStorage &)`
- [ ] `MoveBoundObjects` — `virtual void (std::uint64_t, std::uint64_t)`
- [ ] `PostCachedErrorToLogger` — `virtual void (const ICachedErrorMessage &, ErrorLogger::Severity) const`
- [ ] `PostCachedErrorToLogger` — `virtual void (const ICachedErrorMessage &, std::uint32_t, ErrorLogger::Severity) const`
- [ ] `RegisterForLogEvent` — `virtual void (BSTEventSink<LogEvent> *)`
- [ ] `RegisterForStatsEvent` — `virtual void (BSTEventSink<StatsEvent> *)`
- [ ] `RegisterObjectType` — `virtual bool (std::uint32_t, const char *)`
- [ ] `ReloadType` — `virtual bool (const char *)`
- [ ] `RemoveAllBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `RemoveAllDiskLoadedBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `RemoveAllEventRelays` — `virtual void (const BSTSmartPointer<Object> &)`
- [ ] `RemoveEventRelay` — `virtual void (std::uint64_t, const BSFixedString &, const BSTSmartPointer<Object> &)`
- [ ] `ResetAllBoundObjects` — `virtual void (std::uint64_t)`
- [ ] `ReturnFromLatent` — `virtual void (std::uint32_t, const Variable &)`
- [ ] `SaveGame` — `virtual bool (BSStorage &, const BSScript::IHandleReaderWriter &, bool)`
- [ ] `SendEvent` — `virtual void (std::uint64_t, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<Variable> &)> &, const BSTThreadScrapFunction<bool (const BSTSmartPointer<Object> &)> &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `SetCallableFromTasklets` — `virtual void (const char *, const char *, bool)`
- [ ] `SetCallableFromTasklets` — `virtual void (const char *, const char *, const char *, bool)`
- [ ] `SetLinkedCallback` — `virtual void (ITypeLinkedCallback *)`
- [ ] `SetLoader` — `virtual void (ILoader *)`
- [ ] `SetOverstressed` — `virtual void (bool)`
- [ ] `SetPropertyValue` — `virtual bool (const BSTSmartPointer<Object> &, const char *, const Variable &, const BSTSmartPointer<IStackCallbackFunctor> &)`
- [ ] `SetSaveHandleForArray` — `virtual void (const BSScript::Array *, std::uint64_t)`
- [ ] `SetSaveHandleForObject` — `virtual void (const BSScript::Object *, std::uint64_t)`
- [ ] `SetSaveHandleForStruct` — `virtual void (const BSScript::Struct *, std::uint64_t)`
- [ ] `TasksToJobs` — `virtual void (JobList &)`
- [ ] `TypeCanBeBound` — `virtual void (const BSFixedString &, std::uint64_t)`
- [ ] `TypeIsValid` — `virtual bool (const BSFixedString &)`
- [ ] `UnbindObject` — `virtual void (const BSTSmartPointer<Object> &)`
- [ ] `UnregisterForLogEvent` — `virtual void (BSTEventSink<LogEvent> *)`
- [ ] `UnregisterForStatsEvent` — `virtual void (BSTEventSink<StatsEvent> *)`
- [ ] `Update` — `virtual void (float)`
- [ ] `UpdateTasklets` — `virtual void (float)`

</details>

<details>
<summary><code>RE/B/BSScript_Object.h</code></summary>

## [`RE/B/BSScript_Object.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Object.h)

### `RE::BSScript::Object`

- [ ] `DecRef` — `std::uint32_t () const`
- [ ] `GetHandle` — `std::size_t () const`
- [ ] `GetProperty` — `Variable *(const BSFixedString &)`
- [ ] `GetProperty` — `const Variable *(const BSFixedString &) const`
- [ ] `GetTypeInfo` — `ObjectTypeInfo *()`
- [ ] `GetTypeInfo` — `const ObjectTypeInfo *() const`
- [ ] `IncRef` — `void () const`
- [ ] `IsConstructed` — `bool () const noexcept`
- [ ] `IsInitialized` — `bool () const noexcept`
- [ ] `IsValid` — `bool () const noexcept`
- [ ] `Resolve` — `void *(std::uint32_t) const`

</details>

<details>
<summary><code>RE/B/BSScript_ObjectBindPolicy.h</code></summary>

## [`RE/B/BSScript_ObjectBindPolicy.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ObjectBindPolicy.h)

### `RE::BSScript::ObjectBindPolicy`

- [ ] `AddBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `BindObject` — `void (const BSTSmartPointer<Object> &, std::size_t)`
- [ ] `ClearAllBoundInfoImpl` — `virtual void ()`
- [ ] `ClearBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `ClearDiskLoadedBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `ConvertProperties` — `virtual void (std::size_t, const BSTSmartPointer<BoundScript> &, bool, BSTScrapHashMap<BSFixedString, Variable> &, std::uint32_t &) const`
- [ ] `ConvertProperties` — `virtual void (std::size_t, const MergedBoundScript &, bool, BSTScrapHashMap<BSFixedString, Variable> &, std::uint32_t &) const`
- [ ] `EnsureBaseDataLoaded` — `virtual void (std::size_t)`
- [ ] `GetExtraInfoSize` — `virtual std::uint32_t (std::size_t) const`
- [ ] `IsIgnoringClear` — `virtual bool () const`
- [ ] `ObjectNoLongerNeeded` — `virtual void (std::size_t)`
- [ ] `PostBindObject` — `virtual void (std::size_t)`
- [ ] `ReadExtraInfo` — `virtual void (std::size_t, std::uint16_t, const IHandleReaderWriter &, const BSStorage &)`
- [ ] `ResolveProperties` — `virtual void (std::size_t, const BSTSmartPointer<Object> &, const BSTSmartPointer<BoundScript> &, bool)`
- [ ] `ResolveProperties` — `virtual void (std::size_t, const BSTSmartPointer<Object> &, const MergedBoundScript &, bool)`
- [ ] `UnbindObject` — `void (const BSTSmartPointer<Object> &)`
- [ ] `WriteExtraInfo` — `virtual void (std::size_t, const IHandleReaderWriter &, BSStorage &) const`

</details>

<details>
<summary><code>RE/B/BSScript_ObjectTypeInfo.h</code></summary>

## [`RE/B/BSScript_ObjectTypeInfo.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ObjectTypeInfo.h)

### `RE::BSScript::ObjectTypeInfo`

- [ ] `GetGlobalFuncIter` — `GlobalFuncInfo *()`
- [ ] `GetGlobalFuncIter` — `const GlobalFuncInfo *() const`
- [ ] `GetInitialState` — `const BSFixedString *() const`
- [ ] `GetInitialValueIter` — `InitialValueInfo *()`
- [ ] `GetInitialValueIter` — `const InitialValueInfo *() const`
- [ ] `GetMemberFuncIter` — `MemberFuncInfo *()`
- [ ] `GetMemberFuncIter` — `const MemberFuncInfo *() const`
- [ ] `GetName` — `const char *() const`
- [ ] `GetNamedStateIter` — `NamedStateInfo *()`
- [ ] `GetNamedStateIter` — `const NamedStateInfo *() const`
- [ ] `GetNumGlobalFuncs` — `std::uint32_t () const noexcept`
- [ ] `GetNumInitalValues` — `std::uint32_t () const noexcept`
- [ ] `GetNumMemberFuncs` — `std::uint32_t () const noexcept`
- [ ] `GetNumNamedStates` — `std::uint32_t () const noexcept`
- [ ] `GetNumProperties` — `std::uint32_t () const noexcept`
- [ ] `GetNumUserFlags` — `std::uint32_t () const noexcept`
- [ ] `GetNumVariables` — `std::uint32_t () const noexcept`
- [ ] `GetParent` — `ObjectTypeInfo *()`
- [ ] `GetParent` — `const ObjectTypeInfo *() const`
- [ ] `GetPropertyIndex` — `std::uint32_t (const BSFixedString &) const`
- [ ] `GetPropertyIter` — `PropertyInfo *()`
- [ ] `GetPropertyIter` — `const PropertyInfo *() const`
- [ ] `GetRawType` — `virtual TypeInfo::RawType () const`
- [ ] `GetTotalNumVariables` — `std::uint32_t () const`
- [ ] `GetUnlinkedFunctionIter` — `UnlinkedNativeFunction *()`
- [ ] `GetUnlinkedFunctionIter` — `const UnlinkedNativeFunction *() const`
- [ ] `GetUserFlagIter` — `UserFlagInfo *()`
- [ ] `GetUserFlagIter` — `const UserFlagInfo *() const`
- [ ] `GetVariableCount` — `std::uint32_t () const noexcept`
- [ ] `GetVariableIter` — `VariableInfo *()`
- [ ] `GetVariableIter` — `const VariableInfo *() const`
- [ ] `HasPropertyGroups` — `bool () const`
- [ ] `IsLinked` — `bool () const noexcept`
- [ ] `Valid` — `bool () const noexcept`

### `RE::BSScript::ObjectTypeInfo::NamedStateInfo`

- [ ] `GetFuncIter` — `Func *()`
- [ ] `GetFuncIter` — `const Func *() const`
- [ ] `GetNumFuncs` — `std::uint32_t () const noexcept`

### `RE::BSScript::ObjectTypeInfo::UserFlagInfo`

- [ ] `GetUserFlag` — `BSFixedString () const`

</details>

<details>
<summary><code>RE/B/BSScript_SimpleAllocMemoryPagePolicy.h</code></summary>

## [`RE/B/BSScript_SimpleAllocMemoryPagePolicy.h`](../native/lib/commonlibf4/include/RE/B/BSScript_SimpleAllocMemoryPagePolicy.h)

### `RE::BSScript::SimpleAllocMemoryPagePolicy`

- [ ] `AllocatePage` — `virtual AllocationStatus (std::uint32_t, NewPageStrategy, BSTAutoPointer<MemoryPage> &)`
- [ ] `DisposePage` — `virtual void (BSTAutoPointer<MemoryPage> &)`
- [ ] `GetLargestAvailablePage` — `virtual AllocationStatus (BSTAutoPointer<MemoryPage> &)`
- [ ] `MaximumPageSize` — `virtual std::uint32_t () const`
- [ ] `MaximumStackDepth` — `virtual std::uint32_t () const`

</details>

<details>
<summary><code>RE/B/BSScript_StackFrame.h</code></summary>

## [`RE/B/BSScript_StackFrame.h`](../native/lib/commonlibf4/include/RE/B/BSScript_StackFrame.h)

### `RE::BSScript::StackFrame`

- [ ] `GetPageForFrame` — `std::uint32_t () const`
- [ ] `GetStackFrameVariable` — `Variable &(std::uint32_t, std::uint32_t) const`

</details>

<details>
<summary><code>RE/B/BSScript_StructTypeInfo.h</code></summary>

## [`RE/B/BSScript_StructTypeInfo.h`](../native/lib/commonlibf4/include/RE/B/BSScript_StructTypeInfo.h)

### `RE::BSScript::StructTypeInfo`

- [ ] `GetName` — `const char *() const`
- [ ] `GetRawType` — `virtual TypeInfo::RawType () const`

</details>

<details>
<summary><code>RE/B/BSScript_TypeInfo.h</code></summary>

## [`RE/B/BSScript_TypeInfo.h`](../native/lib/commonlibf4/include/RE/B/BSScript_TypeInfo.h)

### `RE::BSScript::TypeInfo`

- [ ] `GetComplexType` — `IComplexType *() const`
- [ ] `GetObjectTypeInfo` — `ObjectTypeInfo *() const`
- [ ] `GetRawType` — `RawType () const`
- [ ] `GetStructTypeInfo` — `StructTypeInfo *() const`
- [ ] `IsArray` — `bool () const noexcept`
- [ ] `IsComplex` — `bool () const noexcept`
- [ ] `IsComplexTypeArray` — `bool () const noexcept`
- [ ] `IsObject` — `bool () const`
- [ ] `IsObjectArray` — `bool () const noexcept`
- [ ] `IsStruct` — `bool () const`
- [ ] `IsStructArray` — `bool () const noexcept`
- [ ] `SetArray` — `void (bool) noexcept`
- [ ] `operator=` — `TypeInfo &(IComplexType *) noexcept`
- [ ] `operator=` — `TypeInfo &(RawType) noexcept`
- [ ] `operator=` — `TypeInfo &(TypeInfo &&) noexcept`
- [ ] `operator=` — `TypeInfo &(const TypeInfo &) noexcept`

</details>

<details>
<summary><code>RE/B/BSScript_Variable.h</code></summary>

## [`RE/B/BSScript_Variable.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Variable.h)

### `RE::BSScript`

- [ ] `get` — `template: BSFixedString (const Variable &)`
- [ ] `get` — `template: BSTSmartPointer<Array> (const Variable &)`
- [ ] `get` — `template: BSTSmartPointer<Object> (const Variable &)`
- [ ] `get` — `template: BSTSmartPointer<Struct> (const Variable &)`
- [ ] `get` — `template: Variable *(const Variable &)`
- [ ] `get` — `template: bool (const Variable &)`
- [ ] `get` — `template: float (const Variable &)`
- [ ] `get` — `template: std::int32_t (const Variable &)`
- [ ] `get` — `template: std::uint32_t (const Variable &)`

### `RE::BSScript::Variable`

- [ ] `GetType` — `TypeInfo () const`
- [ ] `is` — `template: bool () const`
- [ ] `operator=` — `Variable &(BSFixedString)`
- [ ] `operator=` — `Variable &(BSTSmartPointer<Array>)`
- [ ] `operator=` — `Variable &(BSTSmartPointer<Object>)`
- [ ] `operator=` — `Variable &(BSTSmartPointer<Struct>)`
- [ ] `operator=` — `Variable &(Variable &&) noexcept`
- [ ] `operator=` — `Variable &(Variable *)`
- [ ] `operator=` — `Variable &(bool)`
- [ ] `operator=` — `Variable &(const Variable &)`
- [ ] `operator=` — `Variable &(float)`
- [ ] `operator=` — `Variable &(std::int32_t)`
- [ ] `operator=` — `Variable &(std::nullptr_t)`
- [ ] `operator=` — `Variable &(std::uint32_t)`
- [ ] `reset` — `void ()`

### `RE::BSScript::detail::variable_raw_accessor`

- [ ] `get_raw` — `template: auto &&(T &&)`

</details>

<details>
<summary><code>RE/B/BSShader.h</code></summary>

## [`RE/B/BSShader.h`](../native/lib/commonlibf4/include/RE/B/BSShader.h)

### `RE::BSShader`

- [ ] `GetBonesVertexConstant` — `virtual std::uint32_t () const`
- [ ] `GetTechniqueName` — `virtual void (std::uint32_t, char *, std::uint32_t)`
- [ ] `RecreateRendererData` — `virtual void ()`
- [ ] `ReloadShaders` — `virtual void (bool)`
- [ ] `RestoreGeometry` — `virtual void (BSRenderPass *)`
- [ ] `RestoreMaterial` — `virtual void (const BSShaderMaterial *)`
- [ ] `RestoreTechnique` — `virtual void (std::uint32_t)`
- [ ] `SetupGeometry` — `virtual void (BSRenderPass *)`
- [ ] `SetupMaterial` — `virtual void (const BSShaderMaterial *)`
- [ ] `SetupMaterialSecondary` — `virtual void (const BSShaderMaterial *)`
- [ ] `SetupTechnique` — `virtual bool (std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSShaderAccumulator.h</code></summary>

## [`RE/B/BSShaderAccumulator.h`](../native/lib/commonlibf4/include/RE/B/BSShaderAccumulator.h)

### `RE::BSShaderAccumulator`

- [ ] `FinishAccumulatingPostResolveDepth` — `virtual void ()`
- [ ] `FinishAccumulatingPreResolveDepth` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BSShaderMaterial.h</code></summary>

## [`RE/B/BSShaderMaterial.h`](../native/lib/commonlibf4/include/RE/B/BSShaderMaterial.h)

### `RE::BSShaderMaterial`

- [ ] `ComputeCRC32` — `virtual std::uint32_t (std::uint32_t, bool)`
- [ ] `CopyMembers` — `virtual void (const BSShaderMaterial *)`
- [ ] `Create` — `virtual BSShaderMaterial *()`
- [ ] `DoIsCopy` — `virtual bool (const BSShaderMaterial *)`
- [ ] `GetDefault` — `virtual BSShaderMaterial *()`
- [ ] `GetFeature` — `virtual Feature ()`
- [ ] `GetType` — `virtual Type ()`
- [ ] `ReceiveValuesFromRootMaterial` — `virtual void (BSShaderProperty *)`

</details>

<details>
<summary><code>RE/B/BSShaderProperty.h</code></summary>

## [`RE/B/BSShaderProperty.h`](../native/lib/commonlibf4/include/RE/B/BSShaderProperty.h)

### `RE::BSShaderProperty`

- [ ] `AcceptsEffectData` — `virtual bool () const`
- [ ] `CanMerge` — `virtual bool (const BSShaderProperty *)`
- [ ] `ClarifyShader` — `virtual BSShaderProperty *(BSGeometry *, bool, bool)`
- [ ] `ClearUnusedMaterialValues` — `virtual void ()`
- [ ] `CreateVatsMaskRenderPass` — `virtual BSRenderPass *(BSGeometry *)`
- [ ] `DetermineUtilityShaderDecl` — `virtual std::uint32_t () const`
- [ ] `DoClearRenderPasses` — `virtual void ()`
- [ ] `ForEachTexture` — `virtual std::int32_t (ForEachVisitor &)`
- [ ] `GetBaseTexture` — `virtual NiTexture *() const`
- [ ] `GetMaterialType` — `virtual std::uint32_t () const`
- [ ] `GetNumberofPasses` — `virtual std::uint16_t (BSGeometry *)`
- [ ] `GetRenderDepthPass` — `virtual BSRenderPass *(BSGeometry *)`
- [ ] `GetRenderPasses` — `virtual RenderPassArray *(BSGeometry *, std::uint32_t, BSShaderAccumulator *)`
- [ ] `GetRenderPasses_LocalMap` — `virtual RenderPassArray *(BSGeometry *, std::uint32_t, BSShaderAccumulator *)`
- [ ] `GetRenderPasses_ShadowMapOrMask` — `virtual RenderPassArray *(BSGeometry *, std::uint32_t, BSShaderAccumulator *)`
- [ ] `GetRootName` — `virtual const BSFixedString &() const`
- [ ] `GetWaterFogPassList` — `virtual RenderPassArray *(BSGeometry *)`
- [ ] `PrecacheTextures` — `virtual void ()`
- [ ] `QMaterialAlpha` — `virtual float () const`
- [ ] `QShader` — `virtual std::int32_t () const`
- [ ] `SetMaterial` — `void (BSShaderMaterial *, bool)`
- [ ] `SetMaterialAlpha` — `virtual void (float)`

</details>

<details>
<summary><code>RE/B/BSShaderResourceManager.h</code></summary>

## [`RE/B/BSShaderResourceManager.h`](../native/lib/commonlibf4/include/RE/B/BSShaderResourceManager.h)

### `RE::BSShaderResourceManager`

- [ ] `ApplyMaterials` — `virtual void (NiAVObject *)`
- [ ] `ConvertBSTriShapeToBSDynamicTriShape` — `virtual void (NiNode *, NiDefaultAVObjectPalette *)`
- [ ] `CreateDefaultEffectShaderProperty` — `virtual NiShadeProperty *(bool, bool)`
- [ ] `CreateDynamicLineShape` — `virtual BSDynamicLines *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateDynamicLineShape` — `virtual BSDynamicLines *(std::uint32_t, std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateDynamicLineShape` — `virtual void *(NiStream *, std::uint64_t, std::uint32_t, std::uint32_t)`
- [ ] `CreateDynamicTriShape` — `virtual BSDynamicTriShape *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateDynamicTriShape` — `virtual BSDynamicTriShape *(std::uint32_t, std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateLineShape` — `virtual BSLines *(std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateMeshLODTriShape` — `virtual BSMeshLODTriShape *(BSTriShape *, std::uint32_t *, std::uint32_t)`
- [ ] `CreateMeshLODTriShape` — `virtual BSMeshLODTriShape *(std::uint32_t *, std::uint32_t, std::uint64_t, std::uint32_t, std::uint32_t, void *)`
- [ ] `CreateParticleShape` — `virtual void *()`
- [ ] `CreateStreamingTexture` — `virtual void (NiTexture *, const void *, void *)`
- [ ] `CreateStreamingTextureArraySlice` — `virtual bool (NiTexture *, const void *, void *, std::uint32_t)`
- [ ] `CreateSubIndexTriShape` — `virtual BSSubIndexTriShape *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateTangentSpace` — `virtual void (std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiPoint3 *, NiPoint3 *, NiPoint3 *)`
- [ ] `CreateTriShape` — `virtual BSTriShape *(std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *, bool)`
- [ ] `CreateTriShape` — `virtual BSTriShape *(std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateTriShape` — `virtual void *(NiStream *, std::uint64_t, std::uint32_t, std::uint32_t, char **)`
- [ ] `CreateTriShapeRendererData` — `virtual void *(void *, std::uint64_t, std::uint16_t *, std::uint32_t)`
- [ ] `CreateVertexBuffer` — `virtual void *(std::uint32_t *, void *, std::uint32_t, std::uint64_t)`
- [ ] `DecRefDynamicLines` — `virtual void (void *)`
- [ ] `DecRefDynamicTriShape` — `virtual void (void *)`
- [ ] `DecRefLines` — `virtual void (void *)`
- [ ] `DecRefParticleShape` — `virtual void (void *)`
- [ ] `DecRefTexture` — `virtual void (BSGraphics::Texture *)`
- [ ] `DecRefTriShape` — `virtual void (void *)`
- [ ] `DecRefVertexBuffer` — `virtual void (void *)`
- [ ] `FindIntersectionsTriShapeFastPath` — `virtual bool (const NiPoint3 *, const NiPoint3 *, NiPick *, BSTriShape *)`
- [ ] `FinishStreamingTexture` — `virtual void (NiTexture *)`
- [ ] `FinishStreamingTextureUpgade` — `virtual void (NiTexture *)`
- [ ] `GetCameraVectors` — `virtual void (NiPoint3 *, NiPoint3 *, NiPoint3 *)`
- [ ] `GetFadeNodeSettings` — `virtual void (FadeNodeSettings *)`
- [ ] `GetShaderFrameCount` — `virtual float ()`
- [ ] `GetShaderTimerDelta` — `virtual float ()`
- [ ] `GetSingleton` — `static BSShaderResourceManager *()`
- [ ] `GetTextureFormat` — `virtual std::uint32_t (NiTexture *)`
- [ ] `GetTextureWidthHeight` — `virtual void (NiTexture *, std::uint32_t *, std::uint32_t *)`
- [ ] `IncRefDynamicLines` — `virtual void (void *)`
- [ ] `IncRefDynamicTriShape` — `virtual void (void *)`
- [ ] `IncRefLines` — `virtual void (void *)`
- [ ] `IncRefParticleShape` — `virtual void (void *)`
- [ ] `IncRefTexture` — `virtual void (BSGraphics::Texture *)`
- [ ] `IncRefTriShape` — `virtual void (void *)`
- [ ] `LoadTexture` — `virtual void (NiTexture *)`
- [ ] `LoadUpgradeTextureData` — `virtual void (NiTexture *)`
- [ ] `ReadStreamingTextureData` — `virtual bool (NiTexture *, void *)`
- [ ] `ReadStreamingTextureDataToArraySlice` — `virtual bool (NiTexture *, void *, std::uint32_t)`
- [ ] `SetTriShapeStreamDynamicFlags` — `virtual void (std::uint32_t)`
- [ ] `UpdateIndexBufferForInstancing` — `virtual std::uint32_t (BSMultiStreamInstanceTriShape *, std::uint32_t)`
- [ ] `UpdateStreamingTextureToDesiredMipLevel` — `virtual bool (NiTexture *, std::uint32_t *, void *, void *)`
- [ ] `UpdateTextureToDesiredMipLevel` — `virtual bool (NiTexture *, std::uint32_t *)`

</details>

<details>
<summary><code>RE/B/BSShaderTechniqueIDMap.h</code></summary>

## [`RE/B/BSShaderTechniqueIDMap.h`](../native/lib/commonlibf4/include/RE/B/BSShaderTechniqueIDMap.h)

### `RE::BSShaderTechniqueIDMap::ComparePolicy<T>`

- [ ] `operator()` — `bool (const T, const T) const noexcept`

### `RE::BSShaderTechniqueIDMap::HashPolicy<T>`

- [ ] `operator()` — `std::uint32_t (const T) const noexcept`

</details>

<details>
<summary><code>RE/B/BSShaderTextureSet.h</code></summary>

## [`RE/B/BSShaderTextureSet.h`](../native/lib/commonlibf4/include/RE/B/BSShaderTextureSet.h)

### `RE::BSShaderTextureSet`

- [ ] `CreateObject` — `static BSShaderTextureSet *()`

</details>

<details>
<summary><code>RE/B/BSShaderUtil.h</code></summary>

## [`RE/B/BSShaderUtil.h`](../native/lib/commonlibf4/include/RE/B/BSShaderUtil.h)

### `RE::BSShaderUtil`

- [ ] `SetMaterialAlpha` — `void (NiAvObject *, float, bool)`

</details>

<details>
<summary><code>RE/B/BSSimpleList.h</code></summary>

## [`RE/B/BSSimpleList.h`](../native/lib/commonlibf4/include/RE/B/BSSimpleList.h)

### `RE`

- [ ] `swap` — `template: void (BSSimpleList<T> &, BSSimpleList<T> &)`

### `RE::BSSimpleList<T>`

- [ ] `BSSimpleList<T>` — `template: void (InputIt, InputIt)`
- [ ] `assign` — `template: void (InputIt, InputIt)`
- [ ] `assign` — `void (size_type, const_reference)`
- [ ] `assign` — `void (std::initializer_list<T>)`
- [ ] `before_begin` — `const_iterator () const noexcept`
- [ ] `before_begin` — `iterator () noexcept`
- [ ] `begin` — `const_iterator () const noexcept`
- [ ] `begin` — `iterator () noexcept`
- [ ] `cbefore_begin` — `const_iterator () const noexcept`
- [ ] `cbegin` — `const_iterator () const noexcept`
- [ ] `cend` — `const_iterator () const noexcept`
- [ ] `clear` — `void () noexcept`
- [ ] `emplace_after` — `template: iterator (const_iterator, Args &&...)`
- [ ] `emplace_front` — `template: reference (Args &&...)`
- [ ] `empty` — `bool () const noexcept`
- [ ] `end` — `const_iterator () const noexcept`
- [ ] `end` — `iterator () noexcept`
- [ ] `erase_after` — `iterator (const_iterator)`
- [ ] `erase_after` — `iterator (const_iterator, const_iterator)`
- [ ] `front` — `const_reference () const noexcept`
- [ ] `front` — `reference () noexcept`
- [ ] `insert_after` — `iterator (const_iterator, const_reference)`
- [ ] `insert_after` — `iterator (const_iterator, size_type, const_reference)`
- [ ] `insert_after` — `iterator (const_iterator, std::initializer_list<T>)`
- [ ] `insert_after` — `iterator (const_iterator, value_type &&)`
- [ ] `insert_after` — `template: iterator (const_iterator, InputIt, InputIt)`
- [ ] `operator=` — `BSSimpleList<T> &(BSSimpleList<T> &&) noexcept`
- [ ] `operator=` — `BSSimpleList<T> &(const BSSimpleList<T> &)`
- [ ] `operator=` — `BSSimpleList<T> &(std::initializer_list<value_type>)`
- [ ] `pop_front` — `void ()`
- [ ] `push_front` — `void (const_reference)`
- [ ] `push_front` — `void (value_type &&)`
- [ ] `resize` — `void (size_type)`
- [ ] `resize` — `void (size_type, const value_type &)`
- [ ] `swap` — `void (BSSimpleList<T> &)`

</details>

<details>
<summary><code>RE/B/BSSoundHandle.h</code></summary>

## [`RE/B/BSSoundHandle.h`](../native/lib/commonlibf4/include/RE/B/BSSoundHandle.h)

### `RE::BSSoundHandle`

- [ ] `ClearFollowedObject` — `void ()`
- [ ] `FadeInPlay` — `bool (std::uint16_t)`
- [ ] `FadeOutAndRelease` — `bool (std::uint16_t)`
- [ ] `FadeTo` — `bool (const std::uint16_t, const std::uint16_t)`
- [ ] `GetDuration` — `std::uint64_t ()`
- [ ] `IsEnvelopeLoop` — `bool ()`
- [ ] `IsPaused` — `bool ()`
- [ ] `IsPlaying` — `bool () const`
- [ ] `IsValid` — `bool ()`
- [ ] `Pause` — `bool ()`
- [ ] `Play` — `bool ()`
- [ ] `PlayAfter` — `bool (const std::uint64_t)`
- [ ] `SetFrequency` — `bool (const float)`
- [ ] `SetFrequencyVariance` — `bool (const std::uint8_t)`
- [ ] `SetObjectToFollow` — `void (const NiAVObject *)`
- [ ] `SetOutputModel` — `bool (const BSISoundOutputModel *)`
- [ ] `SetPosition` — `bool (const NiPoint3 &)`
- [ ] `SetStaticAttenuation` — `bool (const std::uint16_t)`
- [ ] `Stop` — `bool ()`

</details>

<details>
<summary><code>RE/B/BSSpinLock.h</code></summary>

## [`RE/B/BSSpinLock.h`](../native/lib/commonlibf4/include/RE/B/BSSpinLock.h)

### `RE`

- [ ] `<deduction guide for BSAutoLock>` — `template: auto (Mutex &) -> BSAutoLock<Mutex>`
- [ ] `<deduction guide for BSAutoLock>` — `template: auto (Mutex *) -> BSAutoLock<Mutex>`

### `RE::BSAutoLockDefaultPolicy<Mutex>`

- [ ] `lock` — `static void (Mutex &)`
- [ ] `unlock` — `static void (Mutex &)`

### `RE::BSAutoLockReadLockPolicy<Mutex>`

- [ ] `lock` — `static void (Mutex &)`
- [ ] `unlock` — `static void (Mutex &)`

### `RE::BSAutoLockWriteLockPolicy<Mutex>`

- [ ] `lock` — `static void (Mutex &)`
- [ ] `unlock` — `static void (Mutex &)`

### `RE::BSReadWriteLock`

- [ ] `lock_read` — `void ()`
- [ ] `lock_write` — `void ()`
- [ ] `try_lock_read` — `bool ()`
- [ ] `try_lock_write` — `bool ()`
- [ ] `unlock_read` — `void ()`
- [ ] `unlock_write` — `void ()`

### `RE::BSSpinLock`

- [ ] `lock` — `void (const char *)`
- [ ] `try_lock` — `bool ()`
- [ ] `unlock` — `void ()`

</details>

<details>
<summary><code>RE/B/BSStorage.h</code></summary>

## [`RE/B/BSStorage.h`](../native/lib/commonlibf4/include/RE/B/BSStorage.h)

### `RE::BSStorage`

- [ ] `GetPosition` — `virtual std::size_t () const`
- [ ] `GetSize` — `virtual std::size_t () const`
- [ ] `Read` — `virtual BSStorageDefs::ErrorCode (std::size_t, std::byte *) const`
- [ ] `Seek` — `virtual BSStorageDefs::ErrorCode (std::size_t, BSStorageDefs::SeekMode) const`
- [ ] `Write` — `virtual BSStorageDefs::ErrorCode (std::size_t, const std::byte *)`

</details>

<details>
<summary><code>RE/B/BSStreamParserData.h</code></summary>

## [`RE/B/BSStreamParserData.h`](../native/lib/commonlibf4/include/RE/B/BSStreamParserData.h)

### `RE::BSStreamParserData`

- [ ] `Begin` — `virtual bool ()`
- [ ] `End` — `virtual void ()`
- [ ] `GetStream` — `virtual NiBinaryStream *()`

</details>

<details>
<summary><code>RE/B/BSStringPool.h</code></summary>

## [`RE/B/BSStringPool.h`](../native/lib/commonlibf4/include/RE/B/BSStringPool.h)

### `RE`

- [ ] `GetEntry` — `template: void (BSStringPool::Entry *&, const T *, bool)`
- [ ] `GetEntry` — `void (BSStringPool::Entry *&, const char *, bool)`
- [ ] `GetEntry` — `void (BSStringPool::Entry *&, const wchar_t *, bool)`

### `RE::BSStringPool::Entry`

- [ ] `acquire` — `void ()`
- [ ] `crc` — `std::uint16_t () const noexcept`
- [ ] `data` — `const char *() const noexcept`
- [ ] `data` — `const wchar_t *() const noexcept`
- [ ] `data` — `template: const T *() const noexcept`
- [ ] `leaf` — `const Entry *() const noexcept`
- [ ] `length` — `std::uint32_t () const noexcept`
- [ ] `release` — `static void (Entry *&)`
- [ ] `shallow` — `bool () const noexcept`
- [ ] `size` — `std::uint32_t () const noexcept`
- [ ] `u16` — `const wchar_t *() const noexcept`
- [ ] `u8` — `const char *() const noexcept`
- [ ] `wide` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/B/BSStringT.h</code></summary>

## [`RE/B/BSStringT.h`](../native/lib/commonlibf4/include/RE/B/BSStringT.h)

### `RE::BSStringT<CharT, N, Allocator>`

- [ ] `Set` — `bool (const char *, std::uint64_t)`
- [ ] `c_str` — `const_pointer () const noexcept`
- [ ] `capacity` — `size_type () const noexcept`
- [ ] `data` — `const_pointer () const noexcept`
- [ ] `data` — `pointer () noexcept`
- [ ] `empty` — `bool () const noexcept`
- [ ] `length` — `size_type () const noexcept`
- [ ] `operator basic_string_view<type-parameter-0-0, char_traits<type-parameter-0-0>>` — `std::basic_string_view<value_type, traits_type> () const noexcept`
- [ ] `operator=` — `BSStringT<CharT, N, Allocator> &(BSStringT<CharT, N, Allocator> &&) noexcept`
- [ ] `operator=` — `BSStringT<CharT, N, Allocator> &(const BSStringT<CharT, N, Allocator> &)`
- [ ] `size` — `size_type () const noexcept`

### `RE::DynamicMemoryManagementPol<CharT, std::uint16_t>`

- [ ] `allocate` — `value_type *(size_type)`
- [ ] `deallocate` — `void (value_type *, size_type)`

### `RE::FixedLengthMemoryManagementPol<CharT, N>`

- [ ] `allocate` — `value_type *(size_type)`
- [ ] `deallocate` — `void (value_type *, size_type)`

</details>

<details>
<summary><code>RE/B/BSSystemFileStreamer.h</code></summary>

## [`RE/B/BSSystemFileStreamer.h`](../native/lib/commonlibf4/include/RE/B/BSSystemFileStreamer.h)

### `RE::BSSystemFileStreamer`

- [ ] `UncacheAll` — `void (bool)`

</details>

<details>
<summary><code>RE/B/BSTArray.h</code></summary>

## [`RE/B/BSTArray.h`](../native/lib/commonlibf4/include/RE/B/BSTArray.h)

### `RE::BSScrapArrayAllocator`

- [ ] `allocate` — `void *(uint32_t)`
- [ ] `capacity` — `size_type () const noexcept`
- [ ] `data` — `const void *() const noexcept`
- [ ] `data` — `void *() noexcept`
- [ ] `deallocate` — `void (void *)`
- [ ] `operator=` — `BSScrapArrayAllocator &(BSScrapArrayAllocator &&)`
- [ ] `operator=` — `BSScrapArrayAllocator &(const BSScrapArrayAllocator &)`
- [ ] `set_capacity` — `void (size_type, size_type) noexcept`
- [ ] `set_data` — `void (void *) noexcept`

### `RE::BSStaticArray<T>`

- [ ] `back` — `const_reference () const noexcept`
- [ ] `back` — `reference () noexcept`
- [ ] `begin` — `const_iterator () const noexcept`
- [ ] `begin` — `iterator () noexcept`
- [ ] `cbegin` — `const_iterator () const noexcept`
- [ ] `cend` — `const_iterator () const noexcept`
- [ ] `data` — `const_pointer () const noexcept`
- [ ] `data` — `pointer () noexcept`
- [ ] `empty` — `bool () const noexcept`
- [ ] `end` — `const_iterator () const noexcept`
- [ ] `end` — `iterator () noexcept`
- [ ] `front` — `const_reference () const noexcept`
- [ ] `front` — `reference () noexcept`
- [ ] `operator[]` — `const_reference (size_type) const noexcept`
- [ ] `operator[]` — `reference (size_type) noexcept`
- [ ] `size` — `size_type () const noexcept`

### `RE::BSTAlignedHeapArrayAllocator<N>::Allocator`

- [ ] `allocate` — `void *(uint32_t)`
- [ ] `capacity` — `size_type () const noexcept`
- [ ] `data` — `const void *() const noexcept`
- [ ] `data` — `void *() noexcept`
- [ ] `deallocate` — `void (void *)`
- [ ] `operator=` — `Allocator &(Allocator &&) noexcept`
- [ ] `operator=` — `Allocator &(const Allocator &)`
- [ ] `set_capacity` — `void (size_type, size_type) noexcept`
- [ ] `set_data` — `void (void *) noexcept`

### `RE::BSTArray<T, Allocator>`

- [ ] `BSTArray<T, Allocator>` — `template: void (InputIt, InputIt)`
- [ ] `assign` — `template: void (ForwardIt, ForwardIt)`
- [ ] `assign` — `void (std::initializer_list<value_type>)`
- [ ] `at` — `reference (size_type)`
- [ ] `at` — `reference (size_type) const`
- [ ] `back` — `const_reference () const noexcept`
- [ ] `back` — `reference () noexcept`
- [ ] `begin` — `const_iterator () const noexcept`
- [ ] `begin` — `iterator () noexcept`
- [ ] `capacity` — `size_type () const noexcept`
- [ ] `cbegin` — `const_iterator () const noexcept`
- [ ] `cend` — `const_iterator () const noexcept`
- [ ] `clear` — `void ()`
- [ ] `crbegin` — `const_reverse_iterator () const noexcept`
- [ ] `crend` — `const_reverse_iterator () const noexcept`
- [ ] `data` — `const_pointer () const noexcept`
- [ ] `data` — `pointer () noexcept`
- [ ] `emplace` — `template: iterator (const_iterator, Args &&...)`
- [ ] `emplace_back` — `template: reference (Args &&...)`
- [ ] `empty` — `bool () const noexcept`
- [ ] `end` — `const_iterator () const noexcept`
- [ ] `end` — `iterator () noexcept`
- [ ] `erase` — `iterator (const_iterator)`
- [ ] `erase` — `iterator (const_iterator, const_iterator)`
- [ ] `front` — `const_reference () const noexcept`
- [ ] `front` — `reference () noexcept`
- [ ] `insert` — `iterator (const_iterator, const value_type &)`
- [ ] `insert` — `iterator (const_iterator, std::initializer_list<value_type>)`
- [ ] `insert` — `iterator (const_iterator, value_type &&)`
- [ ] `insert` — `template: iterator (const_iterator, ForwardIt, ForwardIt)`
- [ ] `max_size` — `size_type () const noexcept`
- [ ] `operator=` — `BSTArray<T, Allocator> &(BSTArray<T, Allocator> &&)`
- [ ] `operator=` — `BSTArray<T, Allocator> &(const BSTArray<T, Allocator> &)`
- [ ] `operator=` — `auto (std::initializer_list<value_type>)`
- [ ] `operator[]` — `const_reference (size_type) const noexcept`
- [ ] `operator[]` — `reference (size_type) noexcept`
- [ ] `pop_back` — `void ()`
- [ ] `push_back` — `void (const value_type &)`
- [ ] `push_back` — `void (value_type &&)`
- [ ] `rbegin` — `const_reverse_iterator () const noexcept`
- [ ] `rbegin` — `reverse_iterator () noexcept`
- [ ] `rend` — `const_reverse_iterator () const noexcept`
- [ ] `rend` — `reverse_iterator () noexcept`
- [ ] `reserve` — `void (size_type)`
- [ ] `resize` — `void (size_type)`
- [ ] `resize` — `void (size_type, const value_type &)`
- [ ] `shrink_to_fit` — `void ()`
- [ ] `size` — `size_type () const noexcept`
- [ ] `swap` — `void (BSTArray<T, Allocator> &)`

### `RE::BSTArrayHeapAllocator`

- [ ] `allocate` — `void *(uint32_t)`
- [ ] `capacity` — `size_type () const noexcept`
- [ ] `data` — `const void *() const noexcept`
- [ ] `data` — `void *() noexcept`
- [ ] `deallocate` — `void (void *)`
- [ ] `operator=` — `BSTArrayHeapAllocator &(BSTArrayHeapAllocator &&) noexcept`
- [ ] `operator=` — `BSTArrayHeapAllocator &(const BSTArrayHeapAllocator &)`
- [ ] `set_capacity` — `void (size_type, size_type) noexcept`
- [ ] `set_data` — `void (void *) noexcept`

### `RE::BSTSmallArrayHeapAllocator<N>`

- [ ] `allocate` — `void *(uint32_t)`
- [ ] `capacity` — `size_type () const noexcept`
- [ ] `data` — `const void *() const noexcept`
- [ ] `data` — `void *() noexcept`
- [ ] `deallocate` — `void (void *)`
- [ ] `operator=` — `BSTSmallArrayHeapAllocator<N> &(BSTSmallArrayHeapAllocator<N> &&)`
- [ ] `operator=` — `BSTSmallArrayHeapAllocator<N> &(const BSTSmallArrayHeapAllocator<N> &)`
- [ ] `set_capacity` — `void (size_type, size_type) noexcept`
- [ ] `set_data` — `void (void *) noexcept`

### `RE::BSTSmallSharedArray<T>`

- [ ] `begin` — `const_iterator () const noexcept`
- [ ] `begin` — `iterator () noexcept`
- [ ] `cbegin` — `const_iterator () const noexcept`
- [ ] `cend` — `const_iterator () const noexcept`
- [ ] `data` — `const_pointer () const noexcept`
- [ ] `data` — `pointer () noexcept`
- [ ] `empty` — `bool () const noexcept`
- [ ] `end` — `const_iterator () const noexcept`
- [ ] `end` — `iterator () noexcept`
- [ ] `operator[]` — `const_reference (size_type) const noexcept`
- [ ] `operator[]` — `reference (size_type) noexcept`
- [ ] `size` — `size_type () const noexcept`

</details>

<details>
<summary><code>RE/B/BSTAtomicValue.h</code></summary>

## [`RE/B/BSTAtomicValue.h`](../native/lib/commonlibf4/include/RE/B/BSTAtomicValue.h)

### `RE::BSTAtomicValue<T>`

- [ ] `load_unchecked` — `const value_type &() const noexcept`
- [ ] `load_unchecked` — `value_type &() noexcept`
- [ ] `operator++` — `T ()`
- [ ] `operator++` — `T (int)`
- [ ] `operator--` — `T ()`
- [ ] `operator--` — `T (int)`

</details>

<details>
<summary><code>RE/B/BSTBTree.h</code></summary>

## [`RE/B/BSTBTree.h`](../native/lib/commonlibf4/include/RE/B/BSTBTree.h)

### `RE::BSTBTree<Key, T, Compare>`

- [ ] `begin` — `const_iterator () const noexcept`
- [ ] `begin` — `iterator () noexcept`
- [ ] `cbegin` — `const_iterator () const noexcept`
- [ ] `cend` — `const_iterator () const noexcept`
- [ ] `end` — `const_iterator () const noexcept`
- [ ] `end` — `iterator () noexcept`
- [ ] `find` — `const_iterator (const key_type &) const`
- [ ] `find` — `iterator (const key_type &)`
- [ ] `find` — `template: const_iterator (const K &) const`
- [ ] `find` — `template: iterator (const K &)`
- [ ] `key_comp` — `key_compare () const`

### `RE::BSTBTree<Key, T, Compare>::node_type`

- [ ] `begin` — `const_iterator () const noexcept`
- [ ] `begin` — `iterator () noexcept`
- [ ] `cbegin` — `const_iterator () const noexcept`
- [ ] `cend` — `const_iterator () const noexcept`
- [ ] `end` — `const_iterator () const noexcept`
- [ ] `end` — `iterator () noexcept`

</details>

<details>
<summary><code>RE/B/BSTDataBuffer.h</code></summary>

## [`RE/B/BSTDataBuffer.h`](../native/lib/commonlibf4/include/RE/B/BSTDataBuffer.h)

### `RE::BSTDataBuffer<N, Allocator>`

- [ ] `GetBlock` — `std::pair<const Block *, std::uint32_t> (std::uint8_t) const noexcept`
- [ ] `GetBuffer` — `template: std::span<T> (std::uint8_t) const noexcept`

</details>

<details>
<summary><code>RE/B/BSTEvent.h</code></summary>

## [`RE/B/BSTEvent.h`](../native/lib/commonlibf4/include/RE/B/BSTEvent.h)

### `RE::BSTEventSink<Event>`

- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const Event &, BSTEventSource<Event> *)`

### `RE::BSTEventSource<Event>`

- [ ] `Notify` — `void (const event_type &)`
- [ ] `RegisterSink` — `void (BSTEventSink<event_type> *)`
- [ ] `UnregisterSink` — `void (BSTEventSink<event_type> *)`

### `RE::BSTGlobalEvent`

- [ ] `GetSingleton` — `static BSTGlobalEvent *()`

### `RE::BSTGlobalEvent::EventSource<Event>`

- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const KillSDMEvent &, BSTEventSource<KillSDMEvent> *)`

### `RE::BSTValueEventSink<T>`

- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const T &, BSTEventSource<T> *)`

### `RE::BSTValueEventSource<T>`

- [ ] `ProcessEvent` — `BSEventNotifyControl (const event_type &, BSTEventSource<event_type> *)`

</details>

<details>
<summary><code>RE/B/BSTHashMap.h</code></summary>

## [`RE/B/BSTHashMap.h`](../native/lib/commonlibf4/include/RE/B/BSTHashMap.h)

### `RE::BSTScatterTable<Hash, KeyEqual, Traits, Allocator>`

- [ ] `begin` — `const_iterator () const noexcept`
- [ ] `begin` — `iterator () noexcept`
- [ ] `cbegin` — `const_iterator () const noexcept`
- [ ] `cend` — `const_iterator () const noexcept`
- [ ] `clear` — `void ()`
- [ ] `contains` — `bool (const key_type &) const`
- [ ] `emplace` — `template: std::pair<iterator, bool> (Args &&...)`
- [ ] `empty` — `bool () const noexcept`
- [ ] `end` — `const_iterator () const noexcept`
- [ ] `end` — `iterator () noexcept`
- [ ] `erase` — `iterator (const_iterator)`
- [ ] `erase` — `iterator (iterator)`
- [ ] `erase` — `size_type (const key_type &)`
- [ ] `find` — `const_iterator (const key_type &) const`
- [ ] `find` — `iterator (const key_type &)`
- [ ] `insert` — `std::pair<iterator, bool> (const value_type &)`
- [ ] `insert` — `std::pair<iterator, bool> (value_type &&)`
- [ ] `insert` — `template: void (InputIt, InputIt)`
- [ ] `operator=` — `BSTScatterTable<Hash, KeyEqual, Traits, Allocator> &(BSTScatterTable<Hash, KeyEqual, Traits, Allocator> &&)`
- [ ] `operator=` — `BSTScatterTable<Hash, KeyEqual, Traits, Allocator> &(const BSTScatterTable<Hash, KeyEqual, Traits, Allocator> &)`
- [ ] `reserve` — `void (size_type)`
- [ ] `size` — `size_type () const noexcept`

### `RE::BSTScatterTableHeapAllocator<S, A>`

- [ ] `allocate_bytes` — `void *(std::size_t)`
- [ ] `deallocate_bytes` — `void (void *)`
- [ ] `get_entries` — `void *() const noexcept`
- [ ] `min_size` — `static size_type () noexcept`
- [ ] `operator=` — `BSTScatterTableHeapAllocator<S, A> &(BSTScatterTableHeapAllocator<S, A> &&) noexcept`
- [ ] `operator=` — `BSTScatterTableHeapAllocator<S, A> &(const BSTScatterTableHeapAllocator<S, A> &)`
- [ ] `set_entries` — `void (void *) noexcept`

### `RE::BSTScatterTableScrapAllocator<S, A>`

- [ ] `allocate_bytes` — `void *(std::size_t)`
- [ ] `deallocate_bytes` — `void (void *)`
- [ ] `get_entries` — `void *() const noexcept`
- [ ] `min_size` — `static size_type () noexcept`
- [ ] `operator=` — `BSTScatterTableScrapAllocator<S, A> &(BSTScatterTableScrapAllocator<S, A> &&)`
- [ ] `operator=` — `BSTScatterTableScrapAllocator<S, A> &(const BSTScatterTableScrapAllocator<S, A> &)`
- [ ] `set_entries` — `void (void *) noexcept`

### `RE::BSTScatterTableTraits<Key, T>`

- [ ] `unwrap_key` — `static const key_type &(const value_type &) noexcept`

### `RE::BSTSetTraits<Key>`

- [ ] `unwrap_key` — `static const key_type &(const value_type &) noexcept`

### `RE::BSTStaticHashMapBase<N>::Allocator<S, A>`

- [ ] `allocate_bytes` — `void *(std::size_t)`
- [ ] `deallocate_bytes` — `void (void *)`
- [ ] `get_entries` — `void *() const noexcept`
- [ ] `min_size` — `static size_type () noexcept`
- [ ] `operator=` — `Allocator<S, A> &(Allocator<S, A> &&)`
- [ ] `operator=` — `Allocator<S, A> &(const Allocator<S, A> &)`
- [ ] `set_entries` — `void (void *) noexcept`

</details>

<details>
<summary><code>RE/B/BSTMessageQueue.h</code></summary>

## [`RE/B/BSTMessageQueue.h`](../native/lib/commonlibf4/include/RE/B/BSTMessageQueue.h)

### `RE::BSTCommonMessageQueue<T>`

- [ ] `DoTryPop` — `virtual bool (T &)`
- [ ] `DoTryPush` — `virtual bool (const T &)`
- [ ] `Pop` — `bool (T &)`
- [ ] `Push` — `bool (const T &)`
- [ ] `TryPop` — `bool (T &)`
- [ ] `TryPush` — `bool (const T &)`

### `RE::BSTCommonScrapHeapMessageQueue<T>`

- [ ] `DoTryPop` — `virtual bool (T &)`
- [ ] `DoTryPush` — `virtual bool (const T &)`

### `RE::BSTMessageQueue<T>`

- [ ] `Pop` — `virtual bool (T &)`
- [ ] `Push` — `virtual bool (const T &)`
- [ ] `TryPop` — `virtual bool (T &)`
- [ ] `TryPush` — `virtual bool (const T &)`

</details>

<details>
<summary><code>RE/B/BSTObjectArena.h</code></summary>

## [`RE/B/BSTObjectArena.h`](../native/lib/commonlibf4/include/RE/B/BSTObjectArena.h)

### `RE::BSTObjectArena<T, Allocator, N>`

- [ ] `begin` — `const_iterator () const noexcept`
- [ ] `begin` — `iterator () noexcept`
- [ ] `capacity` — `size_type () const noexcept`
- [ ] `cbegin` — `const_iterator () const noexcept`
- [ ] `cend` — `const_iterator () const noexcept`
- [ ] `clear` — `void ()`
- [ ] `emplace_back` — `template: iterator (Args &&...)`
- [ ] `empty` — `bool () const noexcept`
- [ ] `end` — `const_iterator () const noexcept`
- [ ] `end` — `iterator () noexcept`
- [ ] `push_back` — `iterator (const value_type &)`
- [ ] `push_back` — `iterator (value_type &&)`
- [ ] `size` — `size_type () const noexcept`

### `RE::BSTObjectArena<T, Allocator, N>::Page`

- [ ] `begin` — `const std::byte *() const noexcept`
- [ ] `begin` — `std::byte *() noexcept`
- [ ] `cbegin` — `const std::byte *() const noexcept`
- [ ] `cend` — `const std::byte *() const noexcept`
- [ ] `end` — `const std::byte *() const noexcept`
- [ ] `end` — `std::byte *() noexcept`

### `RE::BSTObjectArenaScrapAlloc`

- [ ] `allocate_bytes` — `void *(std::size_t)`
- [ ] `deallocate_bytes` — `void (void *)`

</details>

<details>
<summary><code>RE/B/BSTOptional.h</code></summary>

## [`RE/B/BSTOptional.h`](../native/lib/commonlibf4/include/RE/B/BSTOptional.h)

### `RE`

- [ ] `<deduction guide for BSTOptional>` — `template: auto (T) -> BSTOptional<T>`

### `RE::BSTOptional<T>`

- [ ] `BSTOptional<T>` — `template: void (BSTOptional<U> &&) noexcept(std::is_nothrow_constructible_v<value_type, U &&>)`
- [ ] `BSTOptional<T>` — `template: void (U &&) noexcept(std::is_nothrow_constructible_v<value_type, U &&>)`
- [ ] `BSTOptional<T>` — `template: void (const BSTOptional<U> &) noexcept(std::is_nothrow_constructible_v<value_type, const U &>)`
- [ ] `BSTOptional<T>` — `template: void (std::in_place_t, Args &&...) noexcept(std::is_nothrow_constructible_v<value_type, Args &&...>)`
- [ ] `BSTOptional<T>` — `template: void (std::in_place_t, std::initializer_list<U>, Args &&...) noexcept(std::is_nothrow_constructible_v<value_type, std::initializer_list<U> &, Args &&...>)`
- [ ] `emplace` — `template: value_type &(Args &&...) noexcept(std::is_nothrow_constructible_v<value_type, Args &&...>)`
- [ ] `emplace` — `template: value_type &(std::initializer_list<U>, Args &&...) noexcept(std::is_nothrow_constructible_v<value_type, std::initializer_list<U> &, Args &&...>)`
- [ ] `has_value` — `bool () const noexcept`
- [ ] `operator bool` — `bool () const noexcept`
- [ ] `operator*` — `const value_type &&() const && noexcept`
- [ ] `operator*` — `const value_type &() const & noexcept`
- [ ] `operator*` — `value_type &&() && noexcept`
- [ ] `operator*` — `value_type &() & noexcept`
- [ ] `operator->` — `const value_type *() const noexcept`
- [ ] `operator->` — `value_type *() noexcept`
- [ ] `operator=` — `BSTOptional<T> &(BSTOptional<T> &&)`
- [ ] `operator=` — `BSTOptional<T> &(BSTOptional<T> &&) noexcept((std::is_nothrow_destructible_v<value_type> && std::is_nothrow_move_constructible_v<value_type> && std::is_nothrow_move_assignable_v<value_type>))`
- [ ] `operator=` — `BSTOptional<T> &(const BSTOptional<T> &)`
- [ ] `operator=` — `BSTOptional<T> &(const BSTOptional<T> &) noexcept((std::is_nothrow_destructible_v<value_type> && std::is_nothrow_copy_constructible_v<value_type> && std::is_nothrow_copy_assignable_v<value_type>))`
- [ ] `operator=` — `BSTOptional<T> &(std::nullopt_t) noexcept(noexcept(this->reset()))`
- [ ] `operator=` — `template: BSTOptional<T> &(BSTOptional<U> &&) noexcept((std::is_nothrow_destructible_v<value_type> && std::is_nothrow_constructible_v<value_type, U> && std::is_nothrow_assignable_v<value_type &, U>))`
- [ ] `operator=` — `template: BSTOptional<T> &(U &&) noexcept((std::is_nothrow_destructible_v<value_type> && std::is_nothrow_constructible_v<value_type, U &&> && std::is_nothrow_assignable_v<value_type &, U &&>))`
- [ ] `operator=` — `template: BSTOptional<T> &(const BSTOptional<U> &) noexcept((std::is_nothrow_destructible_v<value_type> && std::is_nothrow_constructible_v<value_type, const U &> && std::is_nothrow_assignable_v<value_type &, const U &>))`
- [ ] `reset` — `void () noexcept(noexcept(this->do_reset()))`
- [ ] `value` — `const value_type &&() const && noexcept`
- [ ] `value` — `const value_type &() const & noexcept`
- [ ] `value` — `value_type &&() && noexcept`
- [ ] `value` — `value_type &() & noexcept`
- [ ] `value_or` — `template: value_type (U &&) &&`
- [ ] `value_or` — `template: value_type (U &&) const &`

</details>

<details>
<summary><code>RE/B/BSTPointerAndFlags.h</code></summary>

## [`RE/B/BSTPointerAndFlags.h`](../native/lib/commonlibf4/include/RE/B/BSTPointerAndFlags.h)

### `RE::BSTPointerAndFlags<T, MASK>`

- [ ] `get` — `element_type *() const noexcept`
- [ ] `operator bool` — `bool () const noexcept`
- [ ] `operator*` — `element_type &() const noexcept`
- [ ] `operator->` — `element_type *() const noexcept`
- [ ] `operator=` — `BSTPointerAndFlags<T, MASK> &(BSTPointerAndFlags<T, MASK> &&) noexcept`
- [ ] `operator=` — `BSTPointerAndFlags<T, MASK> &(const BSTPointerAndFlags<T, MASK> &)`
- [ ] `reset` — `void () noexcept`

</details>

<details>
<summary><code>RE/B/BSTSmartPointer.h</code></summary>

## [`RE/B/BSTSmartPointer.h`](../native/lib/commonlibf4/include/RE/B/BSTSmartPointer.h)

### `RE`

- [ ] `<deduction guide for BSTSmartPointer>` — `template: auto (T *) -> BSTSmartPointer<T, BSTSmartPointerIntrusiveRefCount>`
- [ ] `make_smart` — `template: BSTSmartPointer<T> (Args &&...)`
- [ ] `operator==` — `template: bool (const BSTSmartPointer<T, R> &, std::nullptr_t) noexcept`
- [ ] `operator==` — `template: bool (const BSTSmartPointer<T1, R> &, const BSTSmartPointer<T2, R> &)`

### `RE::BSCRC32<BSTSmartPointer<T, R>>`

- [ ] `operator()` — `std::uint32_t (const BSTSmartPointer<T, R> &) const noexcept`

### `RE::BSTSmartPointer<T, RefManager>`

- [ ] `BSTSmartPointer<T, RefManager>` — `template: void (BSTSmartPointer<Y> &&) noexcept`
- [ ] `BSTSmartPointer<T, RefManager>` — `template: void (Y *)`
- [ ] `BSTSmartPointer<T, RefManager>` — `template: void (const BSTSmartPointer<Y> &)`
- [ ] `get` — `element_type *() const noexcept`
- [ ] `operator bool` — `bool () const noexcept`
- [ ] `operator*` — `element_type &() const noexcept`
- [ ] `operator->` — `element_type *() const noexcept`
- [ ] `operator=` — `BSTSmartPointer<T, RefManager> &(BSTSmartPointer<T, RefManager> &&)`
- [ ] `operator=` — `BSTSmartPointer<T, RefManager> &(const BSTSmartPointer<T, RefManager> &)`
- [ ] `operator=` — `template: BSTSmartPointer<T, RefManager> &(BSTSmartPointer<Y> &&)`
- [ ] `operator=` — `template: BSTSmartPointer<T, RefManager> &(const BSTSmartPointer<Y> &)`
- [ ] `reset` — `template: void (Y *)`
- [ ] `reset` — `void ()`

### `RE::BSTSmartPointerAutoPtr<T>`

- [ ] `Acquire` — `static void (T *)`
- [ ] `Release` — `static void (T *)`

### `RE::BSTSmartPointerGamebryoRefCount<T>`

- [ ] `Acquire` — `static void (T *)`
- [ ] `Release` — `static void (T *)`

### `RE::BSTSmartPointerIntrusiveRefCount<T>`

- [ ] `Acquire` — `static void (T *)`
- [ ] `Release` — `static void (T *)`

</details>

<details>
<summary><code>RE/B/BSTTuple.h</code></summary>

## [`RE/B/BSTTuple.h`](../native/lib/commonlibf4/include/RE/B/BSTTuple.h)

### `RE`

- [ ] `<deduction guide for BSTTuple>` — `template: auto (T1, T2) -> BSTTuple<T1, T2>`
- [ ] `make_pair` — `template: auto (T1 &&, T2 &&)`
- [ ] `make_tuple` — `template: auto (T1 &&, T2 &&)`
- [ ] `operator<` — `template: bool (const BSTTuple<T1, T2> &, const BSTTuple<T1, T2> &)`
- [ ] `operator==` — `template: bool (const BSTTuple<T1, T2> &, const BSTTuple<T1, T2> &)`
- [ ] `swap` — `template: void (BSTTuple<T1, T2> &, BSTTuple<T1, T2> &) noexcept(noexcept(a_lhs.swap(a_rhs)))`

### `RE::BSTTuple<T1, T2>`

- [ ] `BSTTuple<T1, T2>` — `template: void (BSTTuple<U1, U2> &&) noexcept(std::is_nothrow_constructible_v<first_type, U1 &&> && std::is_nothrow_constructible_v<second_type, U2 &&>)`
- [ ] `BSTTuple<T1, T2>` — `template: void (U1 &&, U2 &&) noexcept(std::is_nothrow_constructible_v<first_type, U1 &&> && std::is_nothrow_constructible_v<second_type, U2 &&>)`
- [ ] `BSTTuple<T1, T2>` — `template: void (const BSTTuple<U1, U2> &) noexcept(std::is_nothrow_constructible_v<first_type, const U1 &> && std::is_nothrow_constructible_v<second_type, const U2 &>)`
- [ ] `BSTTuple<T1, T2>` — `template: void (std::piecewise_construct_t, std::tuple<Args1...>, std::tuple<Args2...>)`
- [ ] `operator=` — `BSTTuple<T1, T2> &(BSTTuple<T1, T2> &&) noexcept(std::is_nothrow_move_assignable_v<first_type> && std::is_nothrow_move_assignable_v<second_type>)`
- [ ] `operator=` — `BSTTuple<T1, T2> &(const BSTTuple<T1, T2> &) noexcept(std::is_nothrow_copy_assignable_v<first_type> && std::is_nothrow_copy_assignable_v<second_type>)`
- [ ] `operator=` — `template: BSTTuple<T1, T2> &(BSTTuple<U1, U2> &&) noexcept(std::is_nothrow_assignable_v<first_type &, U1> && std::is_nothrow_assignable_v<second_type &, U2>)`
- [ ] `operator=` — `template: BSTTuple<T1, T2> &(const BSTTuple<U1, U2> &) noexcept(std::is_nothrow_assignable_v<first_type &, const U1 &> && std::is_nothrow_assignable_v<second_type &, const U2 &>)`
- [ ] `swap` — `void (BSTTuple<T1, T2> &) noexcept(std::is_nothrow_swappable_v<first_type> && std::is_nothrow_swappable_v<second_type>)`

</details>

<details>
<summary><code>RE/B/BSTempEffect.h</code></summary>

## [`RE/B/BSTempEffect.h`](../native/lib/commonlibf4/include/RE/B/BSTempEffect.h)

### `RE::BSTempEffect`

- [ ] `As` — `template: T *() noexcept`
- [ ] `As` — `template: const T *() const noexcept`
- [ ] `Attach` — `virtual void ()`
- [ ] `Detach` — `virtual void ()`
- [ ] `FinishLoadGame` — `virtual void (BGSLoadGameBuffer *)`
- [ ] `Get3D` — `virtual NiAVObject *() const`
- [ ] `GetClearWhenCellIsUnloaded` — `virtual bool () const`
- [ ] `GetManagerHandlesSaveLoad` — `virtual bool () const`
- [ ] `GetStackable` — `virtual bool () const`
- [ ] `GetStackableMatch` — `virtual bool (BSTempEffect *) const`
- [ ] `GetType` — `virtual TEMP_EFFECT_TYPE () const`
- [ ] `HandleDeferredDeleteImpl` — `virtual void ()`
- [ ] `Initialize` — `virtual void ()`
- [ ] `IsInterfaceEffect` — `virtual bool () const`
- [ ] `LoadGame` — `virtual void (BGSLoadGameBuffer *)`
- [ ] `Pop` — `virtual void ()`
- [ ] `Push` — `virtual void ()`
- [ ] `SaveGame` — `virtual void (BGSSaveGameBuffer *)`
- [ ] `SetInterfaceEffect` — `virtual void (bool)`
- [ ] `Update` — `virtual bool (float)`

</details>

<details>
<summary><code>RE/B/BSTempEffectWeaponBlood.h</code></summary>

## [`RE/B/BSTempEffectWeaponBlood.h`](../native/lib/commonlibf4/include/RE/B/BSTempEffectWeaponBlood.h)

### `RE::BSTempEffectWeaponBlood`

- [ ] `ClearEffectForWeapon` — `static void (NiAVObject *)`

</details>

<details>
<summary><code>RE/B/BSTextureSet.h</code></summary>

## [`RE/B/BSTextureSet.h`](../native/lib/commonlibf4/include/RE/B/BSTextureSet.h)

### `RE::BSTextureSet`

- [ ] `GetTexture` — `virtual void (BSShaderProperty::TextureTypeEnum, NiPointer<NiTexture> *, bool)`
- [ ] `GetTexture` — `virtual void (const void *, BSShaderProperty::TextureTypeEnum, NiPointer<NiTexture> *, bool)`
- [ ] `GetTextureFilename` — `virtual const char *(BSShaderProperty::TextureTypeEnum)`
- [ ] `GetTextureFilenameFS` — `virtual const BSFixedString *(BSShaderProperty::TextureTypeEnum)`
- [ ] `SetTextureFilename` — `virtual void (BSShaderProperty::TextureTypeEnum, const char *)`

</details>

<details>
<summary><code>RE/B/BSThread.h</code></summary>

## [`RE/B/BSThread.h`](../native/lib/commonlibf4/include/RE/B/BSThread.h)

### `RE::BSThread`

- [ ] `ThreadProc` — `virtual std::uint32_t ()`

</details>

<details>
<summary><code>RE/B/BSThreadEvent.h</code></summary>

## [`RE/B/BSThreadEvent.h`](../native/lib/commonlibf4/include/RE/B/BSThreadEvent.h)

### `RE::BSThreadEvent`

- [ ] `InitSDM` — `static void ()`

</details>

<details>
<summary><code>RE/B/BSTimer.h</code></summary>

## [`RE/B/BSTimer.h`](../native/lib/commonlibf4/include/RE/B/BSTimer.h)

### `RE::BSTimer`

- [ ] `GetSingleton` — `static BSTimer *()`
- [ ] `QGlobalTimeMultiplier` — `static float ()`
- [ ] `QGlobalTimeMultiplierTarget` — `static float ()`
- [ ] `SetGlobalTimeMultiplier` — `void (float, bool)`

</details>

<details>
<summary><code>RE/B/BSTriShape.h</code></summary>

## [`RE/B/BSTriShape.h`](../native/lib/commonlibf4/include/RE/B/BSTriShape.h)

### `RE::BSTriShape`

- [ ] `CreateClone` — `virtual NiObject *(NiCloningProcess &)`
- [ ] `GetRTTI` — `virtual const NiRTTI *() const`
- [ ] `IsEqual` — `virtual bool (NiObject *)`
- [ ] `IsTriShape` — `virtual BSTriShape *()`
- [ ] `LinkObject` — `virtual void (NiStream &)`
- [ ] `LoadBinary` — `virtual void (NiStream &)`
- [ ] `RegisterStreamables` — `virtual bool (NiStream &)`
- [ ] `SaveBinary` — `virtual void (NiStream &)`

</details>

<details>
<summary><code>RE/B/BSUIMessageData.h</code></summary>

## [`RE/B/BSUIMessageData.h`](../native/lib/commonlibf4/include/RE/B/BSUIMessageData.h)

### `RE::BSUIMessageData`

- [ ] `SendUIBoolMessage` — `static void (const BSFixedString &, UI_MESSAGE_TYPE, bool)`
- [ ] `SendUIPtrMessage` — `static void (const BSFixedString &, UI_MESSAGE_TYPE, void *)`
- [ ] `SendUIStringMessage` — `static void (const BSFixedString &, UI_MESSAGE_TYPE, const BSFixedString &)`
- [ ] `SendUIStringUIntMessage` — `static void (const BSFixedString &, UI_MESSAGE_TYPE, const BSFixedString &, std::uint32_t)`

</details>

<details>
<summary><code>RE/B/BSUtilities.h</code></summary>

## [`RE/B/BSUtilities.h`](../native/lib/commonlibf4/include/RE/B/BSUtilities.h)

### `RE::BSUtilities`

- [ ] `ConvertFloatToHalf` — `std::uint16_t (float)`
- [ ] `ConvertHalfToFloat` — `float (std::uint16_t)`
- [ ] `GetFlattenedBoneTree` — `BSFlattenedBoneTree *(NiAVObject *)`
- [ ] `GetObjectByName` — `NiAVObject *(NiAVObject *, const BSFixedString &, bool, bool)`

</details>

<details>
<summary><code>RE/B/BSVisit.h</code></summary>

## [`RE/B/BSVisit.h`](../native/lib/commonlibf4/include/RE/B/BSVisit.h)

### `RE::BSVisit`

- [ ] `TraverseScenegraphCollision` — `BSVisitControl (const NiAVObject *, std::function<BSVisitControl (bhkNPCollisionObject *)>)`
- [ ] `TraverseScenegraphGeometries` — `BSVisitControl (NiAVObject *, std::function<BSVisitControl (BSGeometry *)>)`
- [ ] `TraverseScenegraphObjects` — `BSVisitControl (NiAVObject *, std::function<BSVisitControl (NiAVObject *)>)`

</details>

<details>
<summary><code>RE/B/BSXAudio2Audio.h</code></summary>

## [`RE/B/BSXAudio2Audio.h`](../native/lib/commonlibf4/include/RE/B/BSXAudio2Audio.h)

### `RE::BSXAudio2Audio`

- [ ] `GetSingleton` — `static BSXAudio2Audio *() noexcept`

</details>

<details>
<summary><code>RE/B/BSXAudio2Graph.h</code></summary>

## [`RE/B/BSXAudio2Graph.h`](../native/lib/commonlibf4/include/RE/B/BSXAudio2Graph.h)

### `RE::BSXAudio2Graph`

- [ ] `Ctor` — `BSXAudio2Graph *(bool)`
- [ ] `GetSingleton` — `static BSXAudio2Graph *()`
- [ ] `OnCriticalError` — `virtual void (REX::W32::HRESULT) noexcept`
- [ ] `OnProcessingPassEnd` — `virtual void () noexcept`
- [ ] `OnProcessingPassStart` — `virtual void () noexcept`

</details>

<details>
<summary><code>RE/B/BSXFlags.h</code></summary>

## [`RE/B/BSXFlags.h`](../native/lib/commonlibf4/include/RE/B/BSXFlags.h)

### `RE::BSXFlags`

- [ ] `Find` — `static BSXFlags *(NiObjectNET *)`
- [ ] `GetFlags` — `REX::TEnumSet<Flag> () const`
- [ ] `SetFlags` — `void (const REX::TEnumSet<Flag>)`

</details>

<details>
<summary><code>RE/B/BarterMenu.h</code></summary>

## [`RE/B/BarterMenu.h`](../native/lib/commonlibf4/include/RE/B/BarterMenu.h)

### `RE::BarterMenu`

- [x] `ClearTradingData` — `void ()`
- [x] `CompleteTrade` — `void ()`
- [x] `ConfirmInvestment` — `virtual void ()`
- [x] `DoItemTransfer` — `virtual void (std::uint32_t, std::uint32_t, bool)`
- [x] `GetCapsOwedByPlayer` — `std::int64_t ()`
- [x] `GetDisplayBarterValues` — `virtual bool ()`
- [x] `GetInventoryItemByListIndex` — `virtual const InventoryUserUIInterfaceEntry *(bool, std::uint32_t)`
- [x] `GetItemValue` — `virtual std::uint32_t (std::uint32_t, bool)`
- [x] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [x] `PopulateMenuObj` — `virtual void (ObjectRefHandle, const InventoryUserUIInterfaceEntry &, Scaleform::GFx::Value &)`
- [x] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [x] `SetMenuSuppressed` — `virtual void (bool)`
- [x] `UpdateEncumbranceAndCaps` — `virtual void (bool, std::int32_t)`
- [x] `UpdateList` — `virtual void (bool)`

</details>

<details>
<summary><code>RE/B/BaseBotConfirmCallback.h</code></summary>

## [`RE/B/BaseBotConfirmCallback.h`](../native/lib/commonlibf4/include/RE/B/BaseBotConfirmCallback.h)

### `RE::BaseBotConfirmCallback`

- [ ] `OnAccept` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BaseExtraList.h</code></summary>

## [`RE/B/BaseExtraList.h`](../native/lib/commonlibf4/include/RE/B/BaseExtraList.h)

### `RE::BaseExtraList`

- [ ] `AddExtra` — `void (BSExtraData *)`
- [ ] `GetByType` — `BSExtraData *(EXTRA_DATA_TYPE) const noexcept`
- [ ] `HasType` — `bool (EXTRA_DATA_TYPE) const noexcept`
- [ ] `RemoveExtra` — `std::unique_ptr<BSExtraData> (EXTRA_DATA_TYPE)`

</details>

<details>
<summary><code>RE/B/BaseFormComponent.h</code></summary>

## [`RE/B/BaseFormComponent.h`](../native/lib/commonlibf4/include/RE/B/BaseFormComponent.h)

### `RE::BaseFormComponent`

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *, TESForm *)`
- [ ] `GetFormComponentType` — `virtual std::uint32_t () const`
- [ ] `InitComponent` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/BipedAnim.h</code></summary>

## [`RE/B/BipedAnim.h`](../native/lib/commonlibf4/include/RE/B/BipedAnim.h)

### `RE::BipedAnim`

- [ ] `GetBipObject` — `BIPOBJECT *(const BIPED_OBJECT)`
- [ ] `GetBipObject` — `const BIPOBJECT *(const BIPED_OBJECT) const`
- [ ] `GetRequester` — `ObjectRefHandle () const`
- [ ] `GetRoot` — `NiNode *() const`

</details>

<details>
<summary><code>RE/B/ButtonEvent.h</code></summary>

## [`RE/B/ButtonEvent.h`](../native/lib/commonlibf4/include/RE/B/ButtonEvent.h)

### `RE::ButtonEvent`

- [ ] `GetBSButtonCode` — `BS_BUTTON_CODE () const noexcept`
- [ ] `QAnalogValue` — `float () const noexcept`
- [ ] `QHeldDown` — `bool () const noexcept`
- [ ] `QHeldDown` — `bool (float) const noexcept`
- [ ] `QHeldDownSecs` — `float () const noexcept`
- [ ] `QJustPressed` — `bool () const noexcept`
- [ ] `QPressed` — `bool () const noexcept`
- [ ] `QReleased` — `bool () const noexcept`
- [ ] `QReleased` — `bool (float) const noexcept`

</details>

<details>
<summary><code>RE/B/bhkCharacterController.h</code></summary>

## [`RE/B/bhkCharacterController.h`](../native/lib/commonlibf4/include/RE/B/bhkCharacterController.h)

### `RE::bhkCharacterController`

- [ ] `AddPhysicsStepSubscriptionsImpl` — `virtual bool ()`
- [ ] `ApplyMoveImmediately` — `virtual void ()`
- [ ] `CheckPenetrationImpl` — `virtual bool ()`
- [ ] `CheckSupportImpl` — `virtual void ()`
- [ ] `ClearCollectorDataImpl` — `virtual void ()`
- [ ] `ClearPreviousStepCachedDataImpl` — `virtual void ()`
- [ ] `FinishMoveImpl` — `virtual void (const MoveData &)`
- [ ] `GetBodyIdImpl` — `virtual hknpBodyId () const`
- [ ] `GetBodyImpl` — `virtual const hknpBody *() const`
- [ ] `GetCurrentCollisionsImpl` — `virtual bool (BSScrapArray<const hknpBody *> &)`
- [ ] `GetKeepDistanceImpl` — `virtual float () const`
- [ ] `GetLinearVelocityImpl` — `virtual void (hkVector4f &) const`
- [ ] `GetPositionImpl` — `virtual void (hkVector4f &, bool) const`
- [ ] `GetPredictedPositionImpl` — `virtual void (hkVector4f &, bool) const`
- [ ] `GetTransformImpl` — `virtual void (hkTransformf &) const`
- [ ] `GetVDBAlpha` — `virtual float () const`
- [ ] `GetWorldImpl` — `virtual bhkWorld *() const`
- [ ] `HasPhysicsStepSubscriptionsImpl` — `virtual bool () const`
- [ ] `InitPhysicsSystemImpl` — `virtual void (const bhkCharacterControllerCinfo &)`
- [ ] `IntegrateStepImpl` — `virtual bool (BSTArray<NiPointer<bhkNPCollisionObject>> *)`
- [ ] `Jump` — `void (float)`
- [ ] `RemovePhysicsStepSubscriptionsImpl` — `virtual bool ()`
- [ ] `RotateImpl` — `virtual void (const hkTransformf &, bool)`
- [ ] `SendEventOnNonSupportContactsImpl` — `virtual void (BSTEventSink<bhkNonSupportContactEvent> &, bool)`
- [ ] `SetLinearVelocityImpl` — `virtual void (const hkVector4f &)`
- [ ] `SetPositionImpl` — `virtual void (const hkVector4f &, bool, bool)`
- [ ] `SetShapeImpl` — `virtual bool (hknpShape *, const hkVector4f &)`
- [ ] `SetTransformImpl` — `virtual void (const hkTransformf &)`
- [ ] `SetWorldImpl` — `virtual void (bhkWorld *)`

</details>

<details>
<summary><code>RE/B/bhkNPCollisionObject.h</code></summary>

## [`RE/B/bhkNPCollisionObject.h`](../native/lib/commonlibf4/include/RE/B/bhkNPCollisionObject.h)

### `RE::bhkNPCollisionObject`

- [ ] `AddToWorld` — `virtual void (bhkWorld *)`
- [ ] `CopyMembers` — `void (bhkNPCollisionObject *, NiCloningProcess &)`
- [ ] `CreateInstance` — `virtual void (bhkWorld *)`
- [ ] `CreateObject` — `static bhkNPCollisionObject *()`
- [ ] `GetBody` — `const hknpBody *()`
- [ ] `GetBodyId` — `hknpBodyId &(hknpBodyId &)`
- [ ] `GetPhysicsSystem` — `NiPointer<bhkPhysicsSystem> () const`
- [ ] `GetShape` — `hknpShape *()`
- [ ] `GetTransform` — `bool (hkTransformf &)`
- [ ] `Getbhk` — `static bhkNPCollisionObject *(bhkWorld *, hknpBodyId &)`
- [ ] `RemoveFromWorld` — `virtual void ()`
- [ ] `SetCollisionFilterInfo` — `virtual bool (CFilter)`
- [ ] `SetMotionType` — `void (hknpMotionPropertiesId::Preset)`
- [ ] `SetPhysicsSystem` — `void (NiPointer<bhkPhysicsSystem>)`
- [ ] `SetTransform` — `bool (hkTransformf &)`

</details>

<details>
<summary><code>RE/B/bhkNPCollisionObjectBase.h</code></summary>

## [`RE/B/bhkNPCollisionObjectBase.h`](../native/lib/commonlibf4/include/RE/B/bhkNPCollisionObjectBase.h)

### `RE::bhkNPCollisionObjectBase`

- [ ] `LockMotionImpl` — `virtual void ()`

</details>

<details>
<summary><code>RE/B/bhkPhysicsSystem.h</code></summary>

## [`RE/B/bhkPhysicsSystem.h`](../native/lib/commonlibf4/include/RE/B/bhkPhysicsSystem.h)

### `RE::bhkPhysicsSystem`

- [ ] `AddToWorld` — `void ()`
- [ ] `CopyMembers` — `void (bhkPhysicsSystem *, NiCloningProcess &)`
- [ ] `CreateInstanceImpl` — `virtual bhkPhysicsSystem *(bhkWorld *, const hkTransformf *)`
- [ ] `CreateUniqueSystem` — `virtual bhkPhysicsSystem *(const BSScrapArray<std::uint32_t> *)`
- [ ] `RemoveSubSystemFromWorld` — `virtual bool (const hkLocalArray<hknpBodyId> *)`

</details>

<details>
<summary><code>RE/B/bhkPickData.h</code></summary>

## [`RE/B/bhkPickData.h`](../native/lib/commonlibf4/include/RE/B/bhkPickData.h)

### `RE::bhkPickData`

- [ ] `GetAllCollectorRayHitAt` — `bool (std::uint32_t, hknpCollisionResult &)`
- [ ] `GetAllCollectorRayHitSize` — `std::int32_t ()`
- [ ] `GetBody` — `hknpBody *()`
- [ ] `GetHitFraction` — `float () const`
- [ ] `GetNiAVObject` — `NiAVObject *()`
- [ ] `HasHit` — `bool () const`
- [ ] `Reset` — `void ()`
- [ ] `SetStartEnd` — `void (const NiPoint3 &, const NiPoint3 &)`
- [ ] `SortAllCollectorHits` — `void ()`

</details>

<details>
<summary><code>RE/B/bhkUtilFunctions.h</code></summary>

## [`RE/B/bhkUtilFunctions.h`](../native/lib/commonlibf4/include/RE/B/bhkUtilFunctions.h)

### `RE::bhkUtilFunctions`

- [ ] `FindFirstCollisionObject` — `bhkNPCollisionObject *(const NiAVObject *)`
- [ ] `GetAVObjectFromBodyID` — `NiAVObject *(const hknpBSWorld *, const hknpBodyId)`

</details>

<details>
<summary><code>RE/B/bhkWorld.h</code></summary>

## [`RE/B/bhkWorld.h`](../native/lib/commonlibf4/include/RE/B/bhkWorld.h)

### `RE::bhkWorld`

- [ ] `Activate` — `static bool (NiAVObject *, bool, bool, bool)`
- [ ] `AddObjects` — `bool (NiAVObject *, bool, bool, std::uint32_t, bool, const bhkIAddToWorld *)`
- [ ] `AddPhysicsSystem` — `void (hknpPhysicsSystem *, bool)`
- [ ] `Enable` — `static bool (NiAVObject *, bool, bool, bool)`
- [ ] `EnableCollision` — `static bool (NiAVObject *, bool, bool, bool)`
- [ ] `Init` — `virtual void (const hknpWorldCinfo &)`
- [ ] `IsActive` — `static bool (NiAVObject *, bool, bool)`
- [ ] `IsBodyAdded` — `bool (hknpBodyId)`
- [ ] `RemoveObjects` — `static bool (NiAVObject *, bool, bool)`
- [ ] `RemovePhysicsSystem` — `void (hknpPhysicsSystem *)`
- [ ] `SetCollisionGroup` — `static bool (NiAVObject *, std::uint32_t, bool, bool)`
- [ ] `SetDismemberedLimb` — `static bool (NiAVObject *, bool, bool)`
- [ ] `SetMotion` — `static bool (NiAVObject *, std::uint32_t, bool, bool, bool)`
- [ ] `Update` — `virtual bool (std::uint32_t)`

</details>

<details>
<summary><code>RE/C/CFilter.h</code></summary>

## [`RE/C/CFilter.h`](../native/lib/commonlibf4/include/RE/C/CFilter.h)

### `RE::CFilter`

- [ ] `GetBipedPart` — `BIPED_PART () const`
- [ ] `GetCollisionLayer` — `COL_LAYER () const`
- [ ] `GetSystemGroup` — `std::uint32_t () const`
- [ ] `QLinkedGroup` — `bool () const`
- [ ] `QNoCollision` — `bool () const`
- [ ] `SetBipedPart` — `void (BIPED_PART)`
- [ ] `SetCollisionLayer` — `void (COL_LAYER)`
- [ ] `SetLinkedGroup` — `void (bool)`
- [ ] `SetNoCollision` — `void (bool)`
- [ ] `SetSystemGroup` — `void (std::uint32_t)`

</details>

<details>
<summary><code>RE/C/CXAPOBase.h</code></summary>

## [`RE/C/CXAPOBase.h`](../native/lib/commonlibf4/include/RE/C/CXAPOBase.h)

### `RE::CXAPOBase`

- [ ] `ValidateFormatDefault` — `virtual REX::W32::HRESULT (REX::W32::WAVEFORMATEX *, REX::W32::BOOL) noexcept`

</details>

<details>
<summary><code>RE/C/Calendar.h</code></summary>

## [`RE/C/Calendar.h`](../native/lib/commonlibf4/include/RE/C/Calendar.h)

### `RE::Calendar`

- [ ] `GetHoursPassed` — `float () const noexcept`
- [ ] `GetMonth` — `std::uint32_t () const noexcept`
- [ ] `GetSingleton` — `static Calendar *()`

</details>

<details>
<summary><code>RE/C/CanDisplayNextHUDMessage.h</code></summary>

## [`RE/C/CanDisplayNextHUDMessage.h`](../native/lib/commonlibf4/include/RE/C/CanDisplayNextHUDMessage.h)

### `RE::CanDisplayNextHUDMessage`

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/C/CellAttachDetachEventSource.h</code></summary>

## [`RE/C/CellAttachDetachEventSource.h`](../native/lib/commonlibf4/include/RE/C/CellAttachDetachEventSource.h)

### `RE::CellAttachDetachEventSource::CellAttachDetachEventSourceSingleton`

- [ ] `GetSingleton` — `static CellAttachDetachEventSourceSingleton &()`

</details>

<details>
<summary><code>RE/C/ColorUpdateEvent.h</code></summary>

## [`RE/C/ColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/C/ColorUpdateEvent.h)

### `RE::ColorUpdateEvent`

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/C/CombatFormulas.h</code></summary>

## [`RE/C/CombatFormulas.h`](../native/lib/commonlibf4/include/RE/C/CombatFormulas.h)

### `RE::CombatFormulas`

- [ ] `CalcResistedPercentage` — `float (const ActorValueInfo *, float, float)`
- [ ] `CalcScopeSteadyActionPointDrain` — `float (Actor *, float)`
- [ ] `CalcTargetedLimbDamage` — `float (Actor *, const BGSBodyPart *, float, BSTArray<BSTTuple<TESForm *, BGSTypedFormValuePair::SharedVal>, BSTArrayHeapAllocator> *)`
- [ ] `GetNumCrippledAttackConditions` — `std::int64_t (Actor *)`
- [ ] `GetWeaponDisplayAccuracy` — `float (const BGSObjectInstanceT<TESObjectWEAP> &, Actor *)`
- [ ] `GetWeaponDisplayDamage` — `float (const BGSObjectInstanceT<TESObjectWEAP> &, const TESAmmo *, float)`
- [ ] `GetWeaponDisplayRange` — `float (const BGSObjectInstanceT<TESObjectWEAP> &)`
- [ ] `GetWeaponDisplayRateOfFire` — `float (const TESObjectWEAP &, const TESObjectWEAP::InstanceData *)`

</details>

<details>
<summary><code>RE/C/CombatUtilities.h</code></summary>

## [`RE/C/CombatUtilities.h`](../native/lib/commonlibf4/include/RE/C/CombatUtilities.h)

### `RE::CombatUtilities`

- [ ] `CalculateProjectileLOS` — `bool (Actor *, BGSProjectile *, bhkPickData &)`
- [ ] `CalculateProjectileLOS` — `bool (Actor *, BGSProjectile *, float, const NiPoint3 &, const NiPoint3 &, NiPoint3 *, TESObjectREFR **, float *)`
- [ ] `CalculateProjectileTrajectory` — `bool (const NiPoint3 &, const NiPoint3 &, float, const NiPoint3 &, float, NiPoint3 &)`
- [ ] `GetWorldGravity` — `float ()`
- [ ] `IsActorUsingMelee` — `bool (Actor *)`
- [ ] `IsActorUsingUnarmed` — `bool (Actor *)`

</details>

<details>
<summary><code>RE/C/ComparisonQualifiers.h</code></summary>

## [`RE/C/ComparisonQualifiers.h`](../native/lib/commonlibf4/include/RE/C/ComparisonQualifiers.h)

### `RE::ComparisonQualifiers`

- [ ] `ContainerQualifier` — `bool (const BSExtraData *)`
- [ ] `UIQualifier` — `bool (const BSExtraData *)`

</details>

<details>
<summary><code>RE/C/ConcreteFormFactory.h</code></summary>

## [`RE/C/ConcreteFormFactory.h`](../native/lib/commonlibf4/include/RE/C/ConcreteFormFactory.h)

### `RE::ConcreteFormFactory<T, ID>`

- [ ] `Create` — `T *()`
- [ ] `GetFormFactory` — `static ConcreteFormFactory<T, ID> *()`

</details>

<details>
<summary><code>RE/C/Console.h</code></summary>

## [`RE/C/Console.h`](../native/lib/commonlibf4/include/RE/C/Console.h)

### `RE::Console`

- [ ] `ExecuteCommand` — `static void (const char *)`
- [ ] `GetCurrentPickIndex` — `static int &()`
- [ ] `GetCurrentPickREFR` — `static ObjectRefHandle ()`
- [ ] `GetPickRef` — `static RE::BSPointerHandle<TESObjectREFR> &()`
- [ ] `GetPickRefs` — `static RE::BSTArray<RE::BSPointerHandle<TESObjectREFR>> &()`
- [ ] `SetCurrentPickREFR` — `void (ObjectRefHandle *)`

</details>

<details>
<summary><code>RE/C/ConsoleLog.h</code></summary>

## [`RE/C/ConsoleLog.h`](../native/lib/commonlibf4/include/RE/C/ConsoleLog.h)

### `RE::ConsoleLog`

- [ ] `AddString` — `void (const char *)`
- [ ] `GetSingleton` — `static ConsoleLog *()`
- [ ] `Log` — `template: void (const std::format_string<Args...>, Args &&...)`
- [ ] `Print` — `void (const char *, std::va_list)`
- [ ] `PrintLine` — `void (const char *, ...)`
- [ ] `SetUseConsoleOverlay` — `void (bool)`

</details>

<details>
<summary><code>RE/C/ContainerMenu.h</code></summary>

## [`RE/C/ContainerMenu.h`](../native/lib/commonlibf4/include/RE/C/ContainerMenu.h)

### `RE::ContainerMenu`

- [ ] `DoItemTransfer` — `virtual void (std::uint32_t, std::uint32_t, bool)`
- [ ] `GetCanEquipItem` — `virtual bool (std::uint32_t, bool)`
- [ ] `GetIsItemEquipped` — `virtual bool (std::uint32_t, bool)`
- [ ] `PopulateMenuObj` — `virtual void (ObjectRefHandle, const InventoryUserUIInterfaceEntry &, Scaleform::GFx::Value &)`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `TakeAllItems` — `void ()`
- [ ] `ToggleItemEquipped` — `virtual void (std::uint32_t, bool)`
- [ ] `UpdateItemPickpocketInfo` — `virtual void (std::int32_t, bool, std::int32_t)`
- [ ] `UpdateList` — `virtual void (bool)`

</details>

<details>
<summary><code>RE/C/ContainerMenuBase.h</code></summary>

## [`RE/C/ContainerMenuBase.h`](../native/lib/commonlibf4/include/RE/C/ContainerMenuBase.h)

### `RE::ContainerMenuBase`

- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `Call` — `virtual void (const Params &)`
- [ ] `ConfirmInvestment` — `virtual void ()`
- [ ] `DoItemTransfer` — `virtual void (std::uint32_t, std::uint32_t, bool)`
- [ ] `GetCanEquipItem` — `virtual bool (std::uint32_t, bool)`
- [ ] `GetDisplayBarterValues` — `virtual bool ()`
- [ ] `GetInventoryItemByListIndex` — `virtual const InventoryUserUIInterfaceEntry *(bool, std::uint32_t)`
- [ ] `GetIsItemEquipped` — `virtual bool (std::uint32_t, bool)`
- [ ] `GetItemValue` — `virtual std::uint32_t (std::uint32_t, bool)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `PopulateMenuObj` — `virtual void (ObjectRefHandle, const InventoryUserUIInterfaceEntry &, Scaleform::GFx::Value &)`
- [ ] `PreDisplay` — `virtual void ()`
- [ ] `SetMenuSuppressed` — `virtual void (bool)`
- [ ] `SetMessageBoxMode` — `void (bool)`
- [ ] `ToggleItemEquipped` — `virtual void (std::uint32_t, bool)`
- [ ] `UpdateEncumbranceAndCaps` — `virtual void (bool, std::int32_t)`
- [ ] `UpdateItemPickpocketInfo` — `virtual void (std::int32_t, bool, std::int32_t)`
- [ ] `UpdateList` — `virtual void (bool)`

### `RE::ContainerMenuBase::ItemSorter`

- [ ] `IncrementSort` — `void ()`
- [ ] `SetTab` — `void (std::uint32_t)`

</details>

<details>
<summary><code>RE/C/ControlMap.h</code></summary>

## [`RE/C/ControlMap.h`](../native/lib/commonlibf4/include/RE/C/ControlMap.h)

### `RE::ControlMap`

- [ ] `GetMappedKey` — `std::uint32_t (std::string_view, INPUT_DEVICE, InputContextID) const`
- [ ] `GetSingleton` — `static ControlMap *()`
- [ ] `PopInputContext` — `bool (UserEvents::INPUT_CONTEXT_ID)`
- [ ] `PushInputContext` — `void (UserEvents::INPUT_CONTEXT_ID)`
- [ ] `RemapButton` — `bool (const BSFixedString &, INPUT_DEVICE, std::int32_t)`
- [ ] `SaveRemappings` — `void ()`
- [ ] `SetIgnoreKeyboardMouse` — `void (bool) noexcept`
- [ ] `SetTextEntryMode` — `void (bool)`

</details>

<details>
<summary><code>RE/C/CurrentRadiationSourceCount.h</code></summary>

## [`RE/C/CurrentRadiationSourceCount.h`](../native/lib/commonlibf4/include/RE/C/CurrentRadiationSourceCount.h)

### `RE::CurrentRadiationSourceCount`

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/D/DEFAULT_OBJECT_DATA.h</code></summary>

## [`RE/D/DEFAULT_OBJECT_DATA.h`](../native/lib/commonlibf4/include/RE/D/DEFAULT_OBJECT_DATA.h)

### `RE::DEFAULT_OBJECT_DATA`

- [ ] `GetDefaultObjectData` — `static std::span<DEFAULT_OBJECT_DATA, 394> ()`

</details>

<details>
<summary><code>RE/D/DefaultObjectFormFactory.h</code></summary>

## [`RE/D/DefaultObjectFormFactory.h`](../native/lib/commonlibf4/include/RE/D/DefaultObjectFormFactory.h)

### `RE::DefaultObjectFormFactory`

- [ ] `Create` — `static BGSDefaultObject *(const char *, ENUM_FORM_ID)`
- [ ] `Create` — `static BGSDefaultObject *(const char *, const char *, ENUM_FORM_ID)`
- [ ] `DoCreate` — `virtual TESForm *()`
- [ ] `GetFormID` — `virtual ENUM_FORM_ID () const`
- [ ] `GetFormName` — `virtual const char *() const`
- [ ] `GetObjectCategory` — `virtual OBJECT_CATEGORY_TYPE () const`
- [ ] `GetObjectName` — `virtual const char *() const`
- [ ] `GetObjectType` — `virtual OBJECT_TYPE () const`

</details>

<details>
<summary><code>RE/D/DialogueItem.h</code></summary>

## [`RE/D/DialogueItem.h`](../native/lib/commonlibf4/include/RE/D/DialogueItem.h)

### `RE::DialogueItem`

- [ ] `GetCurrentResponse` — `DialogueResponse *()`

</details>

<details>
<summary><code>RE/D/DialogueMenuUtils.h</code></summary>

## [`RE/D/DialogueMenuUtils.h`](../native/lib/commonlibf4/include/RE/D/DialogueMenuUtils.h)

### `RE::DialogueMenuUtils`

- [ ] `CloseMenu` — `void ()`
- [ ] `OpenMenu` — `void ()`
- [ ] `ShowSpeechChallengeAnim` — `void ()`

</details>

<details>
<summary><code>RE/D/DoBeforeNewOrLoadCompletedEvent.h</code></summary>

## [`RE/D/DoBeforeNewOrLoadCompletedEvent.h`](../native/lib/commonlibf4/include/RE/D/DoBeforeNewOrLoadCompletedEvent.h)

### `RE::DoBeforeNewOrLoadCompletedEvent`

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/E/EffectItem.h</code></summary>

## [`RE/E/EffectItem.h`](../native/lib/commonlibf4/include/RE/E/EffectItem.h)

### `RE::EffectItem`

- [ ] `GetDescription` — `void (BSString *, const char *, const char *, float, float)`

</details>

<details>
<summary><code>RE/E/EquippedItemData.h</code></summary>

## [`RE/E/EquippedItemData.h`](../native/lib/commonlibf4/include/RE/E/EquippedItemData.h)

### `RE::EquippedItemData`

- [ ] `GetObjectType` — `virtual std::uint32_t () const`
- [ ] `LoadGame` — `virtual void (BGSLoadFormBuffer *, const EquippedItem &)`
- [ ] `SaveGame` — `virtual void (BGSSaveFormBuffer *, const EquippedItem &) const`

</details>

<details>
<summary><code>RE/E/EquippedWeaponData.h</code></summary>

## [`RE/E/EquippedWeaponData.h`](../native/lib/commonlibf4/include/RE/E/EquippedWeaponData.h)

### `RE::EquippedWeaponData`

- [ ] `SetupFireSounds` — `void (Actor &, BGSObjectInstanceT<TESObjectWEAP> &)`

</details>

<details>
<summary><code>RE/E/ExamineConfirmMenu.h</code></summary>

## [`RE/E/ExamineConfirmMenu.h`](../native/lib/commonlibf4/include/RE/E/ExamineConfirmMenu.h)

### `RE::ExamineConfirmMenu::ICallback`

- [ ] `OnAccept` — `virtual void ()`

</details>

<details>
<summary><code>RE/E/ExamineMenu.h</code></summary>

## [`RE/E/ExamineMenu.h`](../native/lib/commonlibf4/include/RE/E/ExamineMenu.h)

### `RE::ExamineMenu`

- [ ] `AddLooseModToModChoiceArray` — `virtual bool (BGSMod::Attachment::Mod *, std::uint8_t)`
- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `AttachModToPreview` — `virtual void (bool)`
- [ ] `BuildConfirmed` — `virtual void (bool)`
- [ ] `BuildPossibleModList` — `virtual void (TESBoundObject *)`
- [ ] `BuildWeaponScrappingArray` — `void ()`
- [ ] `Call` — `virtual void (const Params &)`
- [ ] `ConsumeSelectedItems` — `void (bool, const BGSSoundDescriptorForm *)`
- [ ] `CreateModdedInventoryItem` — `virtual void ()`
- [ ] `FindWeaponMods` — `virtual void (TESBoundObject *, Scaleform::GFx::Value &)`
- [ ] `GetBuildConfirmButtonLabel` — `virtual const char *()`
- [ ] `GetBuildConfirmQuestion` — `virtual void (char *, std::uint32_t)`
- [ ] `GetCanRepairSelectedItem` — `virtual bool ()`
- [ ] `GetCurrent3D` — `virtual NiAVObject *()`
- [ ] `GetCurrent3DLoaded` — `virtual bool ()`
- [ ] `GetCurrentName` — `virtual const char *()`
- [ ] `GetCurrentObj` — `virtual TESBoundObject *()`
- [ ] `GetInitialObjectInstanceExtra` — `virtual BGSObjectInstanceExtra *()`
- [ ] `GetInventoryEntryEquipState` — `virtual EQUIP_TYPE (const InventoryUserUIInterfaceEntry &)`
- [ ] `GetIsValidInventoryItem` — `virtual bool (const BGSInventoryItem &, std::uint32_t)`
- [ ] `GetItemExtraDataList` — `virtual const ExtraDataList *()`
- [ ] `GetMenuName` — `virtual const char *()`
- [ ] `GetObjectInstanceExtra` — `virtual BGSObjectInstanceExtra *()`
- [ ] `GetRankSuffix` — `virtual const char *(std::uint32_t)`
- [ ] `GetSelectedIndex` — `std::uint32_t ()`
- [ ] `HighlightWeaponPart` — `virtual void ()`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `NextItemPart` — `virtual void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnCursorMoveEvent` — `virtual void (const CursorMoveEvent *)`
- [ ] `OnHideMenu` — `virtual void ()`
- [ ] `OnSwitchBaseItem` — `virtual void ()`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `PopulateInventoryItemObj` — `virtual void (ObjectRefHandle, const InventoryUserUIInterfaceEntry &, Scaleform::GFx::Value &)`
- [ ] `PreviousItemPart` — `virtual void ()`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `QIgnoreRank` — `virtual bool ()`
- [ ] `RegisterMenuComponents` — `virtual void (const Scaleform::GFx::FunctionHandler::Params &)`
- [ ] `RenameCurrent` — `virtual void (const char *)`
- [ ] `RepairSelectedItem` — `virtual void ()`
- [ ] `ResetHighlight` — `virtual void ()`
- [ ] `RevertToInventoryItem` — `virtual void ()`
- [ ] `SetDataForConditionCheck` — `virtual void ()`
- [ ] `SetFilter` — `virtual void ()`
- [ ] `SetMouseRotation` — `virtual void (bool)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `ShouldInitToFirstMod` — `virtual bool ()`
- [ ] `ShouldShowModSlot` — `virtual bool (const BGSKeyword *)`
- [ ] `ShowConfirmMenu` — `void (ExamineConfirmMenu::InitData *, ExamineConfirmMenu::ICallback *)`
- [ ] `ShowCurrent3D` — `virtual void ()`
- [ ] `SwitchMod` — `virtual void (std::int32_t, Scaleform::GFx::Value &)`
- [ ] `ToggleItemEquipped` — `virtual void ()`
- [ ] `TryCreate` — `virtual bool ()`
- [ ] `UpdateItemCard` — `virtual void (bool)`
- [ ] `UpdateItemList` — `virtual void (std::int32_t)`
- [ ] `UpdateModChoiceList` — `virtual void ()`
- [ ] `UpdateModSlotList` — `virtual void ()`

</details>

<details>
<summary><code>RE/E/Explosion.h</code></summary>

## [`RE/E/Explosion.h`](../native/lib/commonlibf4/include/RE/E/Explosion.h)

### `RE::Explosion`

- [ ] `FindTargets` — `virtual void ()`
- [ ] `Initialize` — `virtual void ()`
- [ ] `Update` — `virtual void (float)`

</details>

<details>
<summary><code>RE/E/ExteriorCellSingleton.h</code></summary>

## [`RE/E/ExteriorCellSingleton.h`](../native/lib/commonlibf4/include/RE/E/ExteriorCellSingleton.h)

### `RE::ExteriorCellSingleton`

- [ ] `GetSingleton` — `static ExteriorCellSingleton *()`

</details>

<details>
<summary><code>RE/E/ExtraDataList.h</code></summary>

## [`RE/E/ExtraDataList.h`](../native/lib/commonlibf4/include/RE/E/ExtraDataList.h)

### `RE::ExtraDataList`

- [ ] `AddExtra` — `void (BSExtraData *)`
- [ ] `ClearFavorite` — `bool ()`
- [ ] `CompareList` — `bool (const ExtraDataList *, ComparisonQualifier)`
- [ ] `CopyList` — `void (const ExtraDataList *) noexcept`
- [ ] `CreateInstanceData` — `TBO_InstanceData *(TESBoundObject *, bool)`
- [ ] `GetByType` — `BSExtraData *(EXTRA_DATA_TYPE) const noexcept`
- [ ] `GetByType` — `template: T *() const noexcept`
- [ ] `GetHealthPerc` — `float ()`
- [ ] `GetLegendaryMod` — `BGSMod::Attachment::Mod *()`
- [ ] `GetPrimitive` — `BGSPrimitive *()`
- [ ] `HasType` — `bool (EXTRA_DATA_TYPE) const noexcept`
- [ ] `HasType` — `template: bool () const noexcept`
- [ ] `IsDamaged` — `bool ()`
- [ ] `IsFavorite` — `bool ()`
- [ ] `RemoveExtra` — `std::unique_ptr<BSExtraData> (EXTRA_DATA_TYPE)`
- [ ] `RemoveExtra` — `template: std::unique_ptr<T> ()`
- [ ] `SetBendableSplineInfo` — `bool (float *, float *, NiPoint3 *, bool *)`
- [ ] `SetCount` — `void (std::int16_t) noexcept`
- [ ] `SetDisplayNameFromInstanceData` — `void (BGSObjectInstanceExtra *, TESBoundObject *, const BSTSmartPointer<TBO_InstanceData> &)`
- [ ] `SetFavorite` — `void (char)`
- [ ] `SetHealthPerc` — `void (float)`
- [ ] `SetOverrideName` — `void (const char *)`
- [ ] `SetStartingWorldOrCell` — `void (TESForm *)`

</details>

<details>
<summary><code>RE/E/ExtraTextDisplayData.h</code></summary>

## [`RE/E/ExtraTextDisplayData.h`](../native/lib/commonlibf4/include/RE/E/ExtraTextDisplayData.h)

### `RE::ExtraTextDisplayData`

- [ ] `GetDisplayName` — `const BSFixedStringCS &(TESBoundObject *)`

</details>

<details>
<summary><code>RE/F/FavoritesManager.h</code></summary>

## [`RE/F/FavoritesManager.h`](../native/lib/commonlibf4/include/RE/F/FavoritesManager.h)

### `RE::FavoritesManager`

- [ ] `ClearCurrentAmmoCount` — `void ()`
- [ ] `GetSingleton` — `static FavoritesManager *()`
- [ ] `IsComponentFavorite` — `bool (const TESBoundObject *)`
- [ ] `UseQuickkeyItem` — `bool (std::uint32_t)`

</details>

<details>
<summary><code>RE/F/FlatScreenModel.h</code></summary>

## [`RE/F/FlatScreenModel.h`](../native/lib/commonlibf4/include/RE/F/FlatScreenModel.h)

### `RE::FlatScreenModel`

- [ ] `GetSingleton` — `static FlatScreenModel *()`

</details>

<details>
<summary><code>RE/G/GameMenuBase.h</code></summary>

## [`RE/G/GameMenuBase.h`](../native/lib/commonlibf4/include/RE/G/GameMenuBase.h)

### `RE::GameMenuBase`

- [ ] `AppendShaderFXInfos` — `virtual void (BSTAlignedArray<UIShaderFXInfo> &, BSTAlignedArray<UIShaderFXInfo> &) const`
- [ ] `CacheShaderFXQuadsForRenderer_Impl` — `virtual bool ()`
- [ ] `OnAddedToMenuStack` — `virtual void ()`
- [ ] `OnMenuDisplayStateChanged` — `virtual void ()`
- [ ] `OnRemovedFromMenuStack` — `virtual void ()`
- [ ] `SetIsTopButtonBar` — `virtual void (bool)`
- [ ] `SetUpButtonBar` — `void (BSGFxShaderFXTarget &, const char *, HUDColorTypes)`
- [ ] `SetViewportRect` — `virtual void (const NiRect<float> &)`
- [ ] `TransferCachedShaderFXQuadsForRenderer` — `virtual void (const BSFixedString &)`

</details>

<details>
<summary><code>RE/G/GamePlayFormulas.h</code></summary>

## [`RE/G/GamePlayFormulas.h`](../native/lib/commonlibf4/include/RE/G/GamePlayFormulas.h)

### `RE::GamePlayFormulas`

- [ ] `CalcSprintingActionPoints` — `float (float, float, float)`
- [ ] `CalculateItemHealthDamageBonus` — `float (float)`
- [ ] `CanHackGateCheck` — `bool (LOCK_LEVEL)`
- [ ] `CanPickLockGateCheck` — `bool (LOCK_LEVEL)`
- [ ] `GetExperienceReward` — `float (ExperienceActivity, DifficultyLevel, float)`
- [ ] `GetForceLockChance` — `float (float, std::int32_t)`
- [ ] `GetHackingWordCount` — `float (float)`
- [ ] `GetLockXPReward` — `float (LOCK_LEVEL)`

</details>

<details>
<summary><code>RE/G/GameScript.h</code></summary>

## [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)

### `RE::GameScript`

- [ ] `BindCObject` — `void (const BSTSmartPointer<BSScript::Object> &, const RefrOrInventoryObj &, BSScript::IVirtualMachine &)`
- [ ] `LogFormError` — `void (const TESForm *, const char *, BSScript::IVirtualMachine *, std::uint32_t, BSScript::ErrorLogger::Severity)`

### `RE::GameScript::BaseHandleReaderWriter`

- [ ] `GetHandleVersion` — `virtual std::uint16_t () const`
- [ ] `ReadFormID` — `virtual bool (const BSStorage &, std::uint32_t &) const`
- [ ] `ReadHandle` — `virtual bool (const BSStorage &, std::uint64_t &) const`
- [ ] `ReadHandleNoRemap` — `virtual bool (const BSStorage &, std::uint64_t &) const`
- [ ] `WriteFormID` — `virtual bool (BSStorage &, std::uint32_t) const`
- [ ] `WriteHandle` — `virtual bool (BSStorage &, std::uint64_t) const`

### `RE::GameScript::DataFileHandleReaderWriter`

- [ ] `ReadFormID` — `virtual bool (const BSStorage &, std::uint32_t &) const`
- [ ] `WriteFormID` — `virtual bool (BSStorage &, std::uint32_t) const`

### `RE::GameScript::DelayFunctor`

- [ ] `GetType` — `virtual FunctorType () const`
- [ ] `IsLatent` — `virtual bool () const`
- [ ] `LoadImpl` — `virtual bool (const BSStorage &, std::uint32_t, bool &)`
- [ ] `SaveImpl` — `virtual bool (BSStorage &) const`
- [ ] `WantsRequeue` — `virtual bool () const`
- [ ] `operator()` — `virtual BSScript::Variable ()`

### `RE::GameScript::HandlePolicy`

- [ ] `ConvertHandleToString` — `virtual void (std::size_t, BSFixedString &) const`
- [ ] `DropSaveLoadRemapData` — `void ()`
- [ ] `EmptyHandle` — `virtual std::size_t () const`
- [ ] `GetHandleForInventoryID` — `static std::uint64_t (std::uint16_t, std::uint32_t) noexcept`
- [ ] `GetHandleForObject` — `virtual std::size_t (std::uint32_t, const void *) const`
- [ ] `GetHandleScriptsMovedFrom` — `virtual std::size_t (std::size_t) const`
- [ ] `GetHandleType` — `virtual bool (std::size_t, std::uint32_t &) const`
- [ ] `GetInventoryObjFromHandle` — `void (std::uint64_t, TESObjectREFR *&, std::uint16_t &, TESObjectREFR *&)`
- [ ] `GetObjectForHandle` — `virtual void *(std::uint32_t, std::size_t) const`
- [ ] `GetParentHandle` — `virtual std::size_t (std::size_t) const`
- [ ] `GetSaveRemappedHandle` — `virtual std::size_t (std::size_t) const`
- [ ] `HandleIsType` — `virtual bool (std::uint32_t, std::size_t) const`
- [ ] `HasParent` — `virtual bool (std::size_t) const`
- [ ] `IsHandleLoaded` — `virtual bool (std::size_t) const`
- [ ] `IsHandleObjectAvailable` — `virtual bool (std::size_t) const`
- [ ] `PersistHandle` — `virtual void (std::size_t)`
- [ ] `ReleaseHandle` — `virtual void (std::size_t)`
- [ ] `ShouldAttemptToCleanHandle` — `virtual bool (std::size_t) const`
- [ ] `UpdatePersistence` — `void ()`

### `RE::GameScript::Logger`

- [ ] `PostErrorImpl` — `virtual void (const BSScript::ICachedErrorMessage *, Severity)`

### `RE::GameScript::ObjectBindPolicy`

- [ ] `AddBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `ClearAllBoundInfoImpl` — `virtual void ()`
- [ ] `ClearBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `ClearDiskLoadedBoundInfoImpl` — `virtual void (std::size_t)`
- [ ] `ConvertProperties` — `virtual void (std::size_t, const BSScript::MergedBoundScript &, bool, BSTScrapHashMap<BSFixedString, BSScript::Variable> &, std::uint32_t &) const`
- [ ] `ConvertProperties` — `virtual void (std::size_t, const BSTSmartPointer<BSScript::BoundScript> &, bool, BSTScrapHashMap<BSFixedString, BSScript::Variable> &, std::uint32_t &) const`
- [ ] `EndSaveLoad` — `void ()`
- [ ] `EnsureBaseDataLoaded` — `virtual void (std::size_t)`
- [ ] `GetExtraInfoSize` — `virtual std::uint32_t (std::size_t) const`
- [ ] `IsIgnoringClear` — `virtual bool () const`
- [ ] `ObjectNoLongerNeeded` — `virtual void (std::size_t)`
- [ ] `PostBindObject` — `virtual void (std::size_t)`
- [ ] `ReadExtraInfo` — `virtual void (std::size_t, std::uint16_t, const BSScript::IHandleReaderWriter &, const BSStorage &)`
- [ ] `ResolveProperties` — `virtual void (std::size_t, const BSTSmartPointer<BSScript::Object> &, const BSScript::MergedBoundScript &, bool)`
- [ ] `ResolveProperties` — `virtual void (std::size_t, const BSTSmartPointer<BSScript::Object> &, const BSTSmartPointer<BSScript::BoundScript> &, bool)`
- [ ] `WriteExtraInfo` — `virtual void (std::size_t, const BSScript::IHandleReaderWriter &, BSStorage &) const`

### `RE::GameScript::Profiler`

- [ ] `StackFramePopQueued` — `virtual void (std::uint32_t, std::uint32_t, const BSScript::Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`
- [ ] `StackFramePopped` — `virtual void (std::uint32_t, std::uint32_t, const BSScript::Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`
- [ ] `StackFramePushQueued` — `virtual void (std::uint32_t, std::uint32_t, const BSTSmartPointer<BSScript::Internal::IFuncCallQuery> &)`
- [ ] `StackFramePushed` — `virtual void (std::uint32_t, std::uint32_t, const BSScript::Variable &, const BSFixedString &, const BSFixedString &, const BSFixedString &)`

### `RE::GameScript::RefrOrInventoryObj`

- [ ] `Container` — `TESObjectREFR *() const noexcept`
- [ ] `Reference` — `TESObjectREFR *() const noexcept`
- [ ] `UniqueID` — `std::uint16_t () const noexcept`

### `RE::GameScript::SavePatcher`

- [ ] `PatchStackFrame` — `virtual void (BSScript::StackFrame &, BSScript::IVirtualMachine &)`

### `RE::GameVM`

- [ ] `GetSingleton` — `static GameVM *()`
- [ ] `GetVM` — `BSTSmartPointer<BSScript::IVirtualMachine> () const noexcept`
- [ ] `QueuePostRenderCall` — `bool (const BSTSmartPointer<GameScript::DelayFunctor> &)`
- [ ] `RegisterForAllGameEvents` — `void ()`
- [ ] `SendEventToObjectAndRelated` — `void (std::size_t, const BSFixedString &, const BSTThreadScrapFunction<bool (BSScrapArray<BSScript::Variable> &)> &, const BSTThreadScrapFunction<bool (const BSTSmartPointer<BSScript::Object> &)> &, const BSTSmartPointer<BSScript::IStackCallbackFunctor> &)`

</details>

<details>
<summary><code>RE/G/GameUIModel.h</code></summary>

## [`RE/G/GameUIModel.h`](../native/lib/commonlibf4/include/RE/G/GameUIModel.h)

### `RE::GameUIModel`

- [ ] `GetSingleton` — `static GameUIModel *()`
- [ ] `SetGameColors` — `void ()`
- [ ] `UpdateDataModels` — `void ()`

</details>

<details>
<summary><code>RE/G/GridArray.h</code></summary>

## [`RE/G/GridArray.h`](../native/lib/commonlibf4/include/RE/G/GridArray.h)

### `RE::GridArray`

- [ ] `ClearItem` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `Detach` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `DetachAll` — `virtual void ()`
- [ ] `KillAll` — `virtual void ()`
- [ ] `MoveItem` — `virtual void (std::uint32_t, std::uint32_t, std::uint32_t, std::uint32_t)`
- [ ] `SetCenter` — `virtual bool (std::int32_t, std::int32_t)`
- [ ] `Shift` — `virtual void (std::int32_t, std::int32_t)`
- [ ] `SwapItem` — `virtual void (std::uint32_t, std::uint32_t, std::uint32_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/G/GridCellArray.h</code></summary>

## [`RE/G/GridCellArray.h`](../native/lib/commonlibf4/include/RE/G/GridCellArray.h)

### `RE::GridCellArray`

- [ ] `ClearItem` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `Detach` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `Get` — `GridCell *(std::uint32_t, std::uint32_t) const`
- [ ] `GetCell` — `TESObjectCELL *(const std::uint32_t, const std::uint32_t) const noexcept`
- [ ] `KillAll` — `virtual void ()`
- [ ] `MoveItem` — `virtual void (std::uint32_t, std::uint32_t, std::uint32_t, std::uint32_t)`
- [ ] `SetCenter` — `virtual bool (std::int32_t, std::int32_t)`
- [ ] `SwapItem` — `virtual void (std::uint32_t, std::uint32_t, std::uint32_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/H/HUDMenu.h</code></summary>

## [`RE/H/HUDMenu.h`](../native/lib/commonlibf4/include/RE/H/HUDMenu.h)

### `RE::HUDMenu`

- [ ] `SetHUDColor` — `void ()`

</details>

<details>
<summary><code>RE/H/HUDMenuUtils.h</code></summary>

## [`RE/H/HUDMenuUtils.h`](../native/lib/commonlibf4/include/RE/H/HUDMenuUtils.h)

### `RE::HUDMenuUtils`

- [ ] `GetGameplayHUDBackgroundColor` — `NiColor ()`
- [ ] `GetGameplayHUDColor` — `NiColor ()`
- [ ] `WorldPtToScreenPt3` — `NiPoint3 (const NiPoint3 &)`
- [ ] `WorldPtToScreenPt3` — `void (const NiPoint3 &, NiPoint3 &)`

</details>

<details>
<summary><code>RE/H/HUDModeEvent.h</code></summary>

## [`RE/H/HUDModeEvent.h`](../native/lib/commonlibf4/include/RE/H/HUDModeEvent.h)

### `RE::HUDModeEvent`

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/H/HUDSubtitleDisplayData.h</code></summary>

## [`RE/H/HUDSubtitleDisplayData.h`](../native/lib/commonlibf4/include/RE/H/HUDSubtitleDisplayData.h)

### `RE::HUDSubtitleDisplayData`

- [ ] `operator!=` — `bool (const HUDSubtitleDisplayData &)`
- [ ] `operator==` — `bool (const HUDSubtitleDisplayData &)`

</details>

<details>
<summary><code>RE/H/HeldStateHandler.h</code></summary>

## [`RE/H/HeldStateHandler.h`](../native/lib/commonlibf4/include/RE/H/HeldStateHandler.h)

### `RE::HeldStateHandler`

- [ ] `SetHeldStateActive` — `virtual void (bool)`
- [ ] `UpdateHeldStateActive` — `virtual void (const ButtonEvent *)`

</details>

<details>
<summary><code>RE/H/HolotapeMenu.h</code></summary>

## [`RE/H/HolotapeMenu.h`](../native/lib/commonlibf4/include/RE/H/HolotapeMenu.h)

### `RE::HolotapeMenu`

- [ ] `Call` — `virtual void (const Params &)`
- [ ] `CanHandleWhenDisabled` — `virtual bool (const ButtonEvent *)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `ProcessCancel` — `virtual void ()`
- [ ] `ProcessChatterImpl` — `virtual void (const Params &)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const MenuOpenCloseEvent &, BSTEventSource<MenuOpenCloseEvent> *)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `ShowHolotapeInPipboy` — `static void (const BSFixedString &)`
- [ ] `ShowHolotapeInTerminal` — `static void (const BSFixedString &)`

</details>

<details>
<summary><code>RE/H/hkArray.h</code></summary>

## [`RE/H/hkArray.h`](../native/lib/commonlibf4/include/RE/H/hkArray.h)

### `RE::hkArrayBase<T>`

- [ ] `back` — `const_reference () const`
- [ ] `back` — `reference ()`
- [ ] `begin` — `const_iterator () const`
- [ ] `begin` — `iterator ()`
- [ ] `capacity` — `std::int32_t () const noexcept`
- [ ] `cbegin` — `const_iterator () const`
- [ ] `cend` — `const_iterator () const`
- [ ] `data` — `T *()`
- [ ] `data` — `const T *() const`
- [ ] `empty` — `bool () const`
- [ ] `end` — `const_iterator () const`
- [ ] `end` — `iterator ()`
- [ ] `front` — `const_reference () const`
- [ ] `front` — `reference ()`
- [ ] `operator[]` — `const_reference (std::int32_t) const`
- [ ] `operator[]` — `reference (std::int32_t)`
- [ ] `push_back` — `void (const T &)`
- [ ] `reserve` — `void (const std::int32_t)`
- [ ] `size` — `std::int32_t () const noexcept`

</details>

<details>
<summary><code>RE/H/hkBaseObject.h</code></summary>

## [`RE/H/hkBaseObject.h`](../native/lib/commonlibf4/include/RE/H/hkBaseObject.h)

### `RE::hkBaseObject`

- [ ] `__first_virtual_table_function__` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hkBool.h</code></summary>

## [`RE/H/hkBool.h`](../native/lib/commonlibf4/include/RE/H/hkBool.h)

### `RE::hkBool`

- [ ] `operator bool` — `bool ()`
- [ ] `operator!=` — `bool (const hkBool &) const`
- [ ] `operator=` — `hkBool &(bool)`
- [ ] `operator==` — `bool (const hkBool &) const`

</details>

<details>
<summary><code>RE/H/hkContainerHeapAllocator.h</code></summary>

## [`RE/H/hkContainerHeapAllocator.h`](../native/lib/commonlibf4/include/RE/H/hkContainerHeapAllocator.h)

### `RE::hkContainerHeapAllocator`

- [ ] `GetSingleton` — `static Allocator *()`

### `RE::hkContainerHeapAllocator::Allocator`

- [ ] `BlockAlloc` — `virtual void *(std::int32_t)`
- [ ] `BlockFree` — `virtual void (void *, std::int32_t)`
- [ ] `BufAlloc` — `virtual void *(std::int32_t &)`
- [ ] `BufFree` — `virtual void (void *, std::int32_t)`
- [ ] `GetAllocatedSize` — `virtual std::int32_t (const void *, std::int32_t) const`
- [ ] `GetMemoryStatistics` — `virtual void (MemoryStatistics &) const`

</details>

<details>
<summary><code>RE/H/hkCriticalSection.h</code></summary>

## [`RE/H/hkCriticalSection.h`](../native/lib/commonlibf4/include/RE/H/hkCriticalSection.h)

### `RE::hkCriticalSection`

- [ ] `Enter` — `void ()`
- [ ] `Leave` — `void ()`

</details>

<details>
<summary><code>RE/H/hkFreeListArray.h</code></summary>

## [`RE/H/hkFreeListArray.h`](../native/lib/commonlibf4/include/RE/H/hkFreeListArray.h)

### `RE::hkDefaultFreeListArrayOperations<T>`

- [ ] `GetNext` — `static std::uint32_t (const T &)`
- [ ] `SetEmpty` — `static void (T &, std::uint32_t)`

</details>

<details>
<summary><code>RE/H/hkHardwareInfo.h</code></summary>

## [`RE/H/hkHardwareInfo.h`](../native/lib/commonlibf4/include/RE/H/hkHardwareInfo.h)

### `RE::hkHardwareInfo`

- [ ] `CalcNumHardwareThreads` — `static std::int32_t ()`

</details>

<details>
<summary><code>RE/H/hkIArchive.h</code></summary>

## [`RE/H/hkIArchive.h`](../native/lib/commonlibf4/include/RE/H/hkIArchive.h)

### `RE::hkIArchive`

- [ ] `IsOk` — `bool () const`

</details>

<details>
<summary><code>RE/H/hkLifoAllocator.h</code></summary>

## [`RE/H/hkLifoAllocator.h`](../native/lib/commonlibf4/include/RE/H/hkLifoAllocator.h)

### `RE::hkLifoAllocator`

- [ ] `BlockAlloc` — `virtual void *(std::int32_t)`
- [ ] `BlockFree` — `virtual void (void *, std::int32_t)`
- [ ] `BufAlloc` — `virtual void *(std::int32_t &)`
- [ ] `BufFree` — `virtual void (void *, std::int32_t)`
- [ ] `BufRealloc` — `virtual void *(void *, std::int32_t, std::int32_t &)`
- [ ] `GetAllocatedSize` — `virtual std::int32_t (const void *, std::int32_t) const`
- [ ] `GetMemoryStatistics` — `virtual void (MemoryStatistics &) const`
- [ ] `Init` — `void (hkMemoryAllocator *, hkMemoryAllocator *, hkMemoryAllocator *)`
- [ ] `Quit` — `void (hkMemoryAllocator **)`

</details>

<details>
<summary><code>RE/H/hkLocalArray.h</code></summary>

## [`RE/H/hkLocalArray.h`](../native/lib/commonlibf4/include/RE/H/hkLocalArray.h)

### `RE::hkLocalArray<T>`

- [ ] `WasReallocated` — `hkBool () const`

</details>

<details>
<summary><code>RE/H/hkMatrix3.h</code></summary>

## [`RE/H/hkMatrix3.h`](../native/lib/commonlibf4/include/RE/H/hkMatrix3.h)

### `RE::hkMatrix3f`

- [ ] `operator!=` — `bool (const hkMatrix3f &) const noexcept`
- [ ] `operator*` — `hkMatrix3f (const hkMatrix3f &) const noexcept`
- [ ] `operator*` — `hkMatrix3f (float) const noexcept`
- [ ] `operator==` — `bool (const hkMatrix3f &) const noexcept`
- [ ] `operator[]` — `const hkVector4f &(std::size_t) const noexcept`
- [ ] `operator[]` — `hkVector4f &(std::size_t) noexcept`

</details>

<details>
<summary><code>RE/H/hkMemoryAllocator.h</code></summary>

## [`RE/H/hkMemoryAllocator.h`](../native/lib/commonlibf4/include/RE/H/hkMemoryAllocator.h)

### `RE::hkMemoryAllocator`

- [ ] `BlockAlloc` — `virtual void *(std::int32_t)`
- [ ] `BlockAllocBatch` — `virtual void (void **, std::int32_t, std::int32_t)`
- [ ] `BlockFree` — `virtual void (void *, std::int32_t)`
- [ ] `BlockFreeBatch` — `virtual void (void **, std::int32_t, std::int32_t)`
- [ ] `BufAlloc` — `virtual void *(std::int32_t &)`
- [ ] `BufFree` — `virtual void (void *, std::int32_t)`
- [ ] `BufRealloc` — `virtual void *(void *, std::int32_t, std::int32_t &)`
- [ ] `GetAllocatedSize` — `virtual std::int32_t (const void *, std::int32_t) const`
- [ ] `GetExtendedInterface` — `virtual ExtendedInterface *()`
- [ ] `GetMemoryStatistics` — `virtual void (MemoryStatistics &) const`
- [ ] `ResetPeakMemoryStatistics` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hkMemoryRouter.h</code></summary>

## [`RE/H/hkMemoryRouter.h`](../native/lib/commonlibf4/include/RE/H/hkMemoryRouter.h)

### `RE::hkMemoryRouter`

- [ ] `GetInstance` — `static hkMemoryRouter &()`
- [ ] `GetInstancePtr` — `static hkMemoryRouter *()`
- [ ] `GetStack` — `Stack &() noexcept`
- [ ] `ReplaceInstance` — `static void (hkMemoryRouter *)`
- [ ] `SetDebug` — `void (Allocator *) noexcept`
- [ ] `SetHeap` — `void (Allocator *) noexcept`
- [ ] `SetSolver` — `void (Allocator *) noexcept`
- [ ] `SetTemp` — `void (Allocator *) noexcept`

</details>

<details>
<summary><code>RE/H/hkMemorySystem.h</code></summary>

## [`RE/H/hkMemorySystem.h`](../native/lib/commonlibf4/include/RE/H/hkMemorySystem.h)

### `RE::hkMemorySystem`

- [ ] `AdvanceFrame` — `virtual void ()`
- [ ] `GarbageCollect` — `virtual void ()`
- [ ] `GarbageCollectShared` — `virtual void ()`
- [ ] `GarbageCollectThread` — `virtual void (hkMemoryRouter &)`
- [ ] `GetAllocationCallStack` — `virtual hkResult (const void *, std::uint64_t *, std::int32_t &, std::size_t &)`
- [ ] `GetDebugInterface` — `virtual hkDebugMemorySystem *()`
- [ ] `GetHeapSoftLimit` — `virtual hkResult (std::int32_t)`
- [ ] `GetHeapSoftLimit` — `virtual std::int32_t () const`
- [ ] `GetMemorySnapshot` — `virtual hkResult (hkMemorySnapshot &) const`
- [ ] `GetMemoryStatistics` — `virtual void (MemoryStatistics &)`
- [ ] `GetUncachedLockedHeapAllocator` — `virtual hkMemoryAllocator *()`
- [ ] `HeapCanAllocTotal` — `virtual bool (std::int32_t)`
- [ ] `IsOk` — `virtual std::uint32_t () const`
- [ ] `MainInit` — `virtual hkMemoryRouter *(const FrameInfo &, hkFlags<FlagBits, std::int32_t>)`
- [ ] `MainQuit` — `virtual hkResult (hkFlags<FlagBits, std::int32_t>)`
- [ ] `PrintStatistics` — `virtual void (hkOstream &) const`
- [ ] `SetHeapScrubValues` — `virtual void (std::uint32_t, std::uint32_t)`
- [ ] `SolverCanAllocSingleBlock` — `virtual bool (std::int32_t)`
- [ ] `ThreadInit` — `virtual void (hkMemoryRouter &, const char *, hkFlags<FlagBits, std::int32_t>)`
- [ ] `ThreadQuit` — `virtual void (hkMemoryRouter &, hkFlags<FlagBits, std::int32_t>)`

</details>

<details>
<summary><code>RE/H/hkMonitorStream.h</code></summary>

## [`RE/H/hkMonitorStream.h`](../native/lib/commonlibf4/include/RE/H/hkMonitorStream.h)

### `RE::hkMonitorStream`

- [ ] `Clear` — `void ()`
- [ ] `GetSingleton` — `static hkMonitorStream *()`
- [ ] `Reset` — `void ()`
- [ ] `Resize` — `void (const std::int32_t)`

</details>

<details>
<summary><code>RE/H/hkOArchive.h</code></summary>

## [`RE/H/hkOArchive.h`](../native/lib/commonlibf4/include/RE/H/hkOArchive.h)

### `RE::hkOArchive`

- [ ] `IsOk` — `bool () const`

</details>

<details>
<summary><code>RE/H/hkPadSpu.h</code></summary>

## [`RE/H/hkPadSpu.h`](../native/lib/commonlibf4/include/RE/H/hkPadSpu.h)

### `RE::hkPadSpu<T>`

- [ ] `operator*` — `T &() const`
- [ ] `operator->` — `T *() const`
- [ ] `operator=` — `void (T)`
- [ ] `val` — `T () const`

</details>

<details>
<summary><code>RE/H/hkProcess.h</code></summary>

## [`RE/H/hkProcess.h`](../native/lib/commonlibf4/include/RE/H/hkProcess.h)

### `RE::hkProcess`

- [ ] `ConsumeCommand` — `virtual void (std::uint8_t)`
- [ ] `GetConsumableCommands` — `virtual void (std::uint8_t **, std::int32_t *)`
- [ ] `GetType` — `virtual std::int64_t ()`
- [ ] `Init` — `virtual void ()`
- [ ] `IsOk` — `virtual bool ()`
- [ ] `Step` — `virtual void (float)`
- [ ] `Unk01` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hkProcessContext.h</code></summary>

## [`RE/H/hkProcessContext.h`](../native/lib/commonlibf4/include/RE/H/hkProcessContext.h)

### `RE::hkProcessContext`

- [ ] `GetType` — `virtual const char *()`
- [ ] `SetOwner` — `virtual void (hkVisualDebugger *)`

</details>

<details>
<summary><code>RE/H/hkProcessFactory.h</code></summary>

## [`RE/H/hkProcessFactory.h`](../native/lib/commonlibf4/include/RE/H/hkProcessFactory.h)

### `RE::hkProcessFactory`

- [ ] `CreateProcess` — `hkProcess *(const char *, hkArray<hkProcessContext *> &)`
- [ ] `GetSingleton` — `static hkProcessFactory *()`

</details>

<details>
<summary><code>RE/H/hkRefPtr.h</code></summary>

## [`RE/H/hkRefPtr.h`](../native/lib/commonlibf4/include/RE/H/hkRefPtr.h)

### `RE::hkRefPtr<T>`

- [ ] `get` — `T *() const noexcept`
- [ ] `operator bool` — `bool () const noexcept`
- [ ] `operator*` — `T &() const noexcept`
- [ ] `operator->` — `T *() const noexcept`
- [ ] `operator=` — `hkRefPtr<T> &(T *)`

</details>

<details>
<summary><code>RE/H/hkReferencedObject.h</code></summary>

## [`RE/H/hkReferencedObject.h`](../native/lib/commonlibf4/include/RE/H/hkReferencedObject.h)

### `RE::hkReferencedObject`

- [ ] `AddReference` — `void ()`
- [ ] `DeleteThisReferencedObject` — `virtual void () const`
- [ ] `GetClassType` — `virtual const hkClass *() const`
- [ ] `RemoveReference` — `void ()`

</details>

<details>
<summary><code>RE/H/hkRelArray.h</code></summary>

## [`RE/H/hkRelArray.h`](../native/lib/commonlibf4/include/RE/H/hkRelArray.h)

### `RE::hkRelArray<T>`

- [ ] `begin` — `T *()`
- [ ] `begin` — `const T *() const`
- [ ] `operator[]` — `T &(const std::int32_t)`
- [ ] `operator[]` — `const T &(const std::int32_t) const`

</details>

<details>
<summary><code>RE/H/hkResult.h</code></summary>

## [`RE/H/hkResult.h`](../native/lib/commonlibf4/include/RE/H/hkResult.h)

### `RE::hkResult`

- [ ] `operator!=` — `bool (const hkResult &) const`
- [ ] `operator=` — `hkResult &(hkResultEnum)`
- [ ] `operator==` — `bool (const hkResult &) const`

</details>

<details>
<summary><code>RE/H/hkSeekableStreamReader.h</code></summary>

## [`RE/H/hkSeekableStreamReader.h`](../native/lib/commonlibf4/include/RE/H/hkSeekableStreamReader.h)

### `RE::hkSeekableStreamReader`

- [ ] `Seek` — `virtual hkResult (std::int32_t, SeekWhence)`
- [ ] `Tell` — `virtual std::int32_t ()`

</details>

<details>
<summary><code>RE/H/hkSlot.h</code></summary>

## [`RE/H/hkSlot.h`](../native/lib/commonlibf4/include/RE/H/hkSlot.h)

### `RE::hkSlot`

- [ ] `matchMethod` — `virtual std::uint32_t (const void *, std::int32_t)`

</details>

<details>
<summary><code>RE/H/hkStreamReader.h</code></summary>

## [`RE/H/hkStreamReader.h`](../native/lib/commonlibf4/include/RE/H/hkStreamReader.h)

### `RE::hkStreamReader`

- [ ] `IsOk` — `virtual hkBool ()`
- [ ] `IsSeekTellSupported` — `virtual hkSeekableStreamReader *()`
- [ ] `Peek` — `virtual std::int32_t (void *, std::int32_t)`
- [ ] `Read` — `virtual std::int32_t (void *, std::int32_t)`
- [ ] `Skip` — `virtual std::int32_t (std::int32_t)`

</details>

<details>
<summary><code>RE/H/hkStreamWriter.h</code></summary>

## [`RE/H/hkStreamWriter.h`](../native/lib/commonlibf4/include/RE/H/hkStreamWriter.h)

### `RE::hkStreamWriter`

- [ ] `Flush` — `virtual void ()`
- [ ] `IsBuffered` — `virtual hkBool ()`
- [ ] `IsOk` — `virtual hkBool ()`
- [ ] `Seek` — `virtual hkResult (std::int32_t, SeekWhence)`
- [ ] `SeekTellSupported` — `virtual hkBool ()`
- [ ] `Tell` — `virtual std::int32_t ()`
- [ ] `Write` — `virtual std::int32_t (const void *, std::int32_t)`

</details>

<details>
<summary><code>RE/H/hkStridedVertices.h</code></summary>

## [`RE/H/hkStridedVertices.h`](../native/lib/commonlibf4/include/RE/H/hkStridedVertices.h)

### `RE::hkStridedVertices`

- [ ] `hkStridedVertices` — `template: void (const T *, const std::int32_t)`
- [ ] `size` — `std::int32_t () const`

</details>

<details>
<summary><code>RE/H/hkStringPtr.h</code></summary>

## [`RE/H/hkStringPtr.h`](../native/lib/commonlibf4/include/RE/H/hkStringPtr.h)

### `RE::hkStringPtr`

- [ ] `c_str` — `const char *() const noexcept`
- [ ] `data` — `const char *() const noexcept`
- [ ] `empty` — `bool () const noexcept`
- [ ] `length` — `size_type () const`
- [ ] `size` — `size_type () const`

</details>

<details>
<summary><code>RE/H/hkVector4.h</code></summary>

## [`RE/H/hkVector4.h`](../native/lib/commonlibf4/include/RE/H/hkVector4.h)

### `RE::hkVector4f`

- [ ] `Dot` — `float (const hkVector4f &) const`
- [ ] `GetNormalized` — `hkVector4f () const`
- [ ] `Length` — `float () const`
- [ ] `Normalize` — `hkVector4f &()`
- [ ] `operator!=` — `bool (const hkVector4f &) const noexcept`
- [ ] `operator*` — `hkVector4f (const hkVector4f &) const noexcept`
- [ ] `operator*` — `hkVector4f (float) const noexcept`
- [ ] `operator*=` — `hkVector4f &(const hkVector4f &) noexcept`
- [ ] `operator*=` — `hkVector4f &(float) noexcept`
- [ ] `operator+` — `hkVector4f (const hkVector4f &) const noexcept`
- [ ] `operator+=` — `hkVector4f &(const hkVector4f &) noexcept`
- [ ] `operator+=` — `hkVector4f &(float) noexcept`
- [ ] `operator-` — `hkVector4f () const noexcept`
- [ ] `operator-` — `hkVector4f (const hkVector4f &) const noexcept`
- [ ] `operator-=` — `hkVector4f &(const hkVector4f &) noexcept`
- [ ] `operator-=` — `hkVector4f &(float) noexcept`
- [ ] `operator/` — `hkVector4f (const hkVector4f &) const noexcept`
- [ ] `operator/` — `hkVector4f (float) const noexcept`
- [ ] `operator/=` — `hkVector4f &(const hkVector4f &) noexcept`
- [ ] `operator/=` — `hkVector4f &(float) noexcept`
- [ ] `operator<` — `bool (const hkVector4f &) const noexcept`
- [ ] `operator==` — `bool (const hkVector4f &) const noexcept`
- [ ] `operator>` — `bool (const hkVector4f &) const noexcept`
- [ ] `operator[]` — `const float &(std::size_t) const noexcept`
- [ ] `operator[]` — `float &(std::size_t) noexcept`

</details>

<details>
<summary><code>RE/H/hkVisualDebugger.h</code></summary>

## [`RE/H/hkVisualDebugger.h`](../native/lib/commonlibf4/include/RE/H/hkVisualDebugger.h)

### `RE::hkVisualDebugger`

- [ ] `AddContext` — `void (hkProcessContext *)`
- [ ] `AddDefaultProcess` — `void (const char *)`
- [ ] `PollForNewClients` — `virtual void ()`
- [ ] `Serve` — `void (const std::uint32_t)`
- [ ] `Shutdown` — `void ()`
- [ ] `Step` — `virtual void (float)`

</details>

<details>
<summary><code>RE/H/hkVtableClassRegistry.h</code></summary>

## [`RE/H/hkVtableClassRegistry.h`](../native/lib/commonlibf4/include/RE/H/hkVtableClassRegistry.h)

### `RE::hkVtableClassRegistry`

- [ ] `GetSingleton` — `static hkVtableClassRegistry *()`

</details>

<details>
<summary><code>RE/H/hknpAllHitsCollector.h</code></summary>

## [`RE/H/hknpAllHitsCollector.h`](../native/lib/commonlibf4/include/RE/H/hknpAllHitsCollector.h)

### `RE::hknpAllHitsCollector`

- [ ] `AddHit` — `virtual void (const hknpCollisionResult &)`
- [ ] `GetHits` — `virtual const hknpCollisionResult *() const`
- [ ] `GetNumHits` — `virtual std::int32_t () const`
- [ ] `HasHit` — `virtual bool () const`
- [ ] `Reset` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hknpBSWorld.h</code></summary>

## [`RE/H/hknpBSWorld.h`](../native/lib/commonlibf4/include/RE/H/hknpBSWorld.h)

### `RE::hknpBSWorld`

- [ ] `AccessMotion` — `hknpMotion *(hknpMotionId)`
- [ ] `ActivateBody` — `void (hknpBodyId)`
- [ ] `SetBodyAngularVelocity` — `void (hknpBodyId, const hkVector4 &)`
- [ ] `SetBodyKeyframed` — `void (hknpBodyId, RebuildCachesMode)`
- [ ] `SetBodyLinearVelocity` — `void (hknpBodyId, const hkVector4 &)`
- [ ] `SetBodyStatic` — `void (hknpBodyId, RebuildCachesMode)`
- [ ] `SetBodyVelocity` — `void (hknpBodyId, const hkVector4 &, const hkVector4 &)`

</details>

<details>
<summary><code>RE/H/hknpCapsuleShape.h</code></summary>

## [`RE/H/hknpCapsuleShape.h`](../native/lib/commonlibf4/include/RE/H/hknpCapsuleShape.h)

### `RE::hknpCapsuleShape`

- [ ] `CreateCapsuleShape` — `static hknpCapsuleShape *(const hkVector4f &, const hkVector4f &, float)`
- [ ] `Init` — `void (const hkVector4f &, const hkVector4f &)`

</details>

<details>
<summary><code>RE/H/hknpClosestHitCollector.h</code></summary>

## [`RE/H/hknpClosestHitCollector.h`](../native/lib/commonlibf4/include/RE/H/hknpClosestHitCollector.h)

### `RE::hknpClosestHitCollector`

- [ ] `AddHit` — `virtual void (const hknpCollisionResult &)`
- [ ] `GetHits` — `virtual const hknpCollisionResult *() const`
- [ ] `GetNumHits` — `virtual std::int32_t () const`
- [ ] `HasHit` — `virtual bool () const`
- [ ] `Reset` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hknpCollisionQueryCollector.h</code></summary>

## [`RE/H/hknpCollisionQueryCollector.h`](../native/lib/commonlibf4/include/RE/H/hknpCollisionQueryCollector.h)

### `RE::hknpCollisionQueryCollector`

- [ ] `AddHit` — `virtual void (const hknpCollisionResult &)`
- [ ] `GetHits` — `virtual const hknpCollisionResult *() const`
- [ ] `GetNumHits` — `virtual std::int32_t () const`
- [ ] `HasHit` — `virtual bool () const`
- [ ] `Reset` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hknpCompoundShape.h</code></summary>

## [`RE/H/hknpCompoundShape.h`](../native/lib/commonlibf4/include/RE/H/hknpCompoundShape.h)

### `RE::hknpCompoundShape`

- [ ] `GetInstanceAabb` — `virtual void (hknpShapeInstanceId, hkAabb &) const`
- [ ] `UpdateAabb` — `virtual bool ()`

</details>

<details>
<summary><code>RE/H/hknpConvexPolytopeShape.h</code></summary>

## [`RE/H/hknpConvexPolytopeShape.h`](../native/lib/commonlibf4/include/RE/H/hknpConvexPolytopeShape.h)

### `RE::hknpConvexPolytopeShape`

- [ ] `CreateFromVerticesInternal` — `static hknpConvexPolytopeShape *(const hkStridedVertices &, const float, const BuildConfig &)`

</details>

<details>
<summary><code>RE/H/hknpConvexShape.h</code></summary>

## [`RE/H/hknpConvexShape.h`](../native/lib/commonlibf4/include/RE/H/hknpConvexShape.h)

### `RE::hknpConvexShape`

- [ ] `CreateFromAabb` — `static hknpConvexShape *(const hkAabb &, const float, const BuildConfig &)`
- [ ] `CreateFromCylinder` — `static hknpConvexShape *(const hkVector4f &, const std::int32_t, const float, const BuildConfig &)`
- [ ] `CreateFromHalfExtents` — `static hknpConvexShape *(const hkVector4f &, const float, const BuildConfig &)`
- [ ] `CreateFromIndexedVertices` — `static hknpConvexShape *(const hkVector4f *, const std::uint16_t *, std::int32_t, const float, const BuildConfig &)`
- [ ] `CreateFromVertices` — `static hknpConvexShape *(const hkStridedVertices &, const float, const BuildConfig &)`

</details>

<details>
<summary><code>RE/H/hknpDefaultViewerColorScheme.h</code></summary>

## [`RE/H/hknpDefaultViewerColorScheme.h`](../native/lib/commonlibf4/include/RE/H/hknpDefaultViewerColorScheme.h)

### `RE::hknpDefaultViewerColorScheme`

- [ ] `GetBodyColor` — `virtual std::uint32_t (const hknpWorld *, hknpBodyId, hknpViewer *)`
- [ ] `IsBodyVisible` — `virtual bool (const hknpWorld *, hknpBodyId, hknpViewer *)`

</details>

<details>
<summary><code>RE/H/hknpMotionCinfo.h</code></summary>

## [`RE/H/hknpMotionCinfo.h`](../native/lib/commonlibf4/include/RE/H/hknpMotionCinfo.h)

### `RE::hknpMotionCinfo`

- [ ] `InitializeAsKeyFramed` — `void (hknpBodyCinfo *, std::uint32_t)`

</details>

<details>
<summary><code>RE/H/hknpPhysicsSystem.h</code></summary>

## [`RE/H/hknpPhysicsSystem.h`](../native/lib/commonlibf4/include/RE/H/hknpPhysicsSystem.h)

### `RE::hknpPhysicsSystem`

- [ ] `AddToWorld` — `void (hknpWorld::AdditionMode, hkFlags<hknpWorld::AdditionFlagsEnum, std::uint8_t>, hknpActivationMode::Enum)`
- [ ] `RemoveFromWorld` — `void ()`

</details>

<details>
<summary><code>RE/H/hknpProcessContext.h</code></summary>

## [`RE/H/hknpProcessContext.h`](../native/lib/commonlibf4/include/RE/H/hknpProcessContext.h)

### `RE::hknpProcessContext`

- [ ] `AddWorld` — `void (hknpWorld *)`
- [ ] `GetType` — `virtual const char *()`
- [ ] `SetColorScheme` — `void (hknpViewerColorScheme *)`

</details>

<details>
<summary><code>RE/H/hknpProcessContextListener.h</code></summary>

## [`RE/H/hknpProcessContextListener.h`](../native/lib/commonlibf4/include/RE/H/hknpProcessContextListener.h)

### `RE::hknpProcessContextListener`

- [ ] `GetProcess` — `virtual hkProcess *()`
- [ ] `WorldAddedCallback` — `virtual void (hknpWorld *)`
- [ ] `WorldRemovedCallback` — `virtual void (hknpWorld *)`

</details>

<details>
<summary><code>RE/H/hknpShape.h</code></summary>

## [`RE/H/hknpShape.h`](../native/lib/commonlibf4/include/RE/H/hknpShape.h)

### `RE::hknpShape`

- [ ] `BuildMassProperties` — `virtual void (const MassConfig &, hkDiagonalizedMassProperties &) const`
- [ ] `BuildSurfaceGeometry` — `virtual hkResult (const BuildSurfaceGeometryConfig &, hkGeometry *) const`
- [ ] `CalcAabb` — `virtual void (const hkTransformf &, hkAabb &) const`
- [ ] `CalcMinAngleBetweenFaces` — `virtual float () const`
- [ ] `CalcSize` — `virtual std::int32_t () const`
- [ ] `CastRayImpl` — `virtual void (hknpCollisionQueryContext *, const hknpRayCastQuery &, const hknpQueryFilterData &, const hknpShapeQueryInfo &, hknpCollisionQueryCollector *) const`
- [ ] `CheckConsistency` — `virtual void () const`
- [ ] `ConvertVertexIdsToVertices` — `virtual void (const std::uint8_t *, std::int32_t, hkcdVertex *) const`
- [ ] `CreateShapeKeyMask` — `virtual hknpShapeKeyMask *() const`
- [ ] `GetFaceInfo` — `virtual void (std::int32_t, hkVector4f &, std::int32_t &) const`
- [ ] `GetFaceVertices` — `virtual std::int32_t (std::int32_t, hkVector4f &, hkcdVertex *) const`
- [ ] `GetLeafShapes` — `virtual std::int32_t (const std::uint32_t *, std::int32_t, hknpShapeCollector *) const`
- [ ] `GetMutationSignals` — `virtual hknpShapeSignals *()`
- [ ] `GetNumberOfFaces` — `virtual std::int32_t () const`
- [ ] `GetNumberOfSupportVertices` — `virtual std::int32_t () const`
- [ ] `GetShapeKeys` — `virtual std::int32_t (std::uint32_t *, std::int32_t, std::uint32_t, const GetShapeKeysConfig &) const`
- [ ] `GetSignedDistanceContacts` — `virtual std::int32_t (const hknpCdBody &, float, std::int32_t, hkBlockStream<SdfContactPoint>::Writer &) const`
- [ ] `GetSignedDistances` — `virtual void (const SdfQuery &, SdfContactPoint *) const`
- [ ] `GetSupportVertices` — `virtual const hkcdVertex *(hkcdVertex *, std::int32_t) const`
- [ ] `GetSupportingFace` — `virtual std::int32_t (hkVector4f &, hkVector4f &, const hkcdGsk::Cache *, bool, std::uint32_t, hkVector4f &, std::int32_t &) const`
- [ ] `GetSupportingVertex` — `virtual void (const hkVector4f &, hkcdVertex *) const`
- [ ] `GetType` — `virtual hknpShapeType::Enum () const`
- [ ] `QueryAabbImpl` — `virtual void (hknpCollisionQueryContext *, const hknpAabbQuery &, const hknpShapeQueryInfo &, const hknpQueryFilterData &, const hknpShapeQueryInfo &, hkArray<std::uint32_t, hkContainerHeapAllocator> *, hkAabb *) const`
- [ ] `QueryAabbImpl` — `virtual void (hknpCollisionQueryContext *, const hknpAabbQuery &, const hknpShapeQueryInfo &, const hknpQueryFilterData &, const hknpShapeQueryInfo &, hknpCollisionQueryCollector *, hkAabb *) const`
- [ ] `QueryPointImpl` — `virtual void (hknpCollisionQueryContext *, const hknpPointQuery &, const hknpQueryFilterData &, const hknpShapeQueryInfo &, hknpCollisionQueryCollector *) const`
- [ ] `SelectLevelOfDetail` — `virtual std::int32_t (const hknpSolverInfo &, const hknpCdBody &, std::int32_t) const`

</details>

<details>
<summary><code>RE/H/hknpSphereShape.h</code></summary>

## [`RE/H/hknpSphereShape.h`](../native/lib/commonlibf4/include/RE/H/hknpSphereShape.h)

### `RE::hknpSphereShape`

- [ ] `CreateSphereShape` — `static hknpSphereShape *(const hkVector4f &, float)`

</details>

<details>
<summary><code>RE/H/hknpTriangleShape.h</code></summary>

## [`RE/H/hknpTriangleShape.h`](../native/lib/commonlibf4/include/RE/H/hknpTriangleShape.h)

### `RE::hknpTriangleShape`

- [ ] `CreateEmptyTriangleShape` — `static hknpTriangleShape *(const float)`
- [ ] `CreateTriangleShape` — `static hknpTriangleShape *(const hkVector4f &, const hkVector4f &, const hkVector4f &, const float)`
- [ ] `SetVertices` — `void (const hkVector4f &, const hkVector4f &, const hkVector4f &)`

</details>

<details>
<summary><code>RE/H/hknpViewer.h</code></summary>

## [`RE/H/hknpViewer.h`](../native/lib/commonlibf4/include/RE/H/hknpViewer.h)

### `RE::hknpViewer`

- [ ] `OnSetViewerSpecificBody` — `virtual void ()`

</details>

<details>
<summary><code>RE/H/hknpViewerColorScheme.h</code></summary>

## [`RE/H/hknpViewerColorScheme.h`](../native/lib/commonlibf4/include/RE/H/hknpViewerColorScheme.h)

### `RE::hknpViewerColorScheme`

- [ ] `GetBodyColor` — `virtual std::uint32_t (const hknpWorld *, hknpBodyId, hknpViewer *)`
- [ ] `IsBodyVisible` — `virtual bool (const hknpWorld *, hknpBodyId, hknpViewer *)`

</details>

<details>
<summary><code>RE/H/hknpWorld.h</code></summary>

## [`RE/H/hknpWorld.h`](../native/lib/commonlibf4/include/RE/H/hknpWorld.h)

### `RE::hknpWorld`

- [ ] `AddBodies` — `void (hknpBodyId *, std::uint32_t, AdditionMode, hkFlags<AdditionFlagsEnum, std::uint8_t>)`
- [ ] `CreateBody` — `hknpBodyId &(const hknpBodyCinfo &, AdditionMode, hkFlags<AdditionFlagsEnum, std::uint8_t>)`
- [ ] `CreateMotion` — `hknpMotionId &(const hknpMotionCinfo &)`
- [ ] `DisableBodyFlags` — `void (hknpBodyId, hknpCollisionFlags, RebuildCachesMode)`
- [ ] `EnableBodyFlags` — `void (hknpBodyId, hknpCollisionFlags, RebuildCachesMode)`
- [ ] `GetActionManager` — `hknpActionManager *()`
- [ ] `SetBodyCollisionFilterInfo` — `void (hknpBodyId, std::uint32_t, RebuildCachesMode)`
- [ ] `SetBodyMotion` — `void (hknpBodyId, hknpMotionId, RebuildCachesMode)`

</details>

<details>
<summary><code>RE/I/IAnimationGraphManagerHolder.h</code></summary>

## [`RE/I/IAnimationGraphManagerHolder.h`](../native/lib/commonlibf4/include/RE/I/IAnimationGraphManagerHolder.h)

### `RE::IAnimationGraphManagerHolder`

- [ ] `ConstructAnimationGraph` — `virtual bool (BSTSmartPointer<BShkbAnimationGraph> &)`
- [ ] `CreateAnimationChannels` — `virtual bool (BSScrapArray<BSTSmartPointer<BSAnimationGraphChannel>> &)`
- [ ] `DoFailedToLoadGraph` — `virtual void () const`
- [ ] `EventSuccessfullyProcessed` — `virtual void ()`
- [ ] `GetAnimationGraphManagerImpl` — `virtual bool (BSTSmartPointer<BSAnimationGraphManager> &) const`
- [ ] `GetGraphVariableCacheSize` — `virtual std::uint32_t () const`
- [ ] `GetGraphVariableImpl` — `virtual bool (std::uint32_t, bool &) const`
- [ ] `GetGraphVariableImpl` — `virtual bool (std::uint32_t, float &) const`
- [ ] `GetGraphVariableImpl` — `virtual bool (std::uint32_t, std::int32_t &) const`
- [ ] `GetGraphVariableImplBool` — `virtual bool (const BSFixedString &, bool &) const`
- [ ] `GetGraphVariableImplFloat` — `virtual bool (const BSFixedString &, float &) const`
- [ ] `GetGraphVariableImplInt` — `virtual bool (const BSFixedString &, std::int32_t &) const`
- [ ] `InitializeAnimationGraphVariables` — `virtual bool (const BSTSmartPointer<BShkbAnimationGraph> &) const`
- [ ] `ModifyInitialAnimationStateImpl` — `virtual void (const bool)`
- [ ] `NotifyAnimationGraphImpl` — `virtual bool (const BSFixedString &)`
- [ ] `PopulateGraphNodesToTarget` — `virtual bool (BSScrapArray<NiAVObject *> &) const`
- [ ] `PostChangeAnimationManager` — `virtual void (const BSTSmartPointer<BSAnimationGraphManager> &, const BSTSmartPointer<BSAnimationGraphManager> &)`
- [ ] `PostCreateAnimationGraphManager` — `virtual void (BSTSmartPointer<BSAnimationGraphManager> &)`
- [ ] `PostLoadAnimationGraphManager` — `virtual void (const BSTSmartPointer<BSAnimationGraphManager> &)`
- [ ] `PostUpdateAnimationGraphManager` — `virtual void (const BSTSmartPointer<BSAnimationGraphManager> &) const`
- [ ] `PreLoadAnimationGraphManager` — `virtual void (const BSTSmartPointer<BSAnimationGraphManager> &)`
- [ ] `PreUpdateAnimationGraphManager` — `virtual void (const BSTSmartPointer<BSAnimationGraphManager> &) const`
- [ ] `RevertAnimationGraphManager` — `bool (bool)`
- [ ] `SetAnimationGraphManagerImpl` — `virtual bool (const BSTSmartPointer<BSAnimationGraphManager> &)`
- [ ] `SetGraphVariableBool` — `bool (const BSFixedString &, bool)`
- [ ] `SetGraphVariableFloat` — `bool (const BSFixedString &, float)`
- [ ] `SetGraphVariableInt` — `bool (const BSFixedString &, int)`
- [ ] `SetupAnimEventSinks` — `virtual bool (const BSTSmartPointer<BShkbAnimationGraph> &)`
- [ ] `ShouldUpdateAnimation` — `virtual bool ()`

</details>

<details>
<summary><code>RE/I/IDEvent.h</code></summary>

## [`RE/I/IDEvent.h`](../native/lib/commonlibf4/include/RE/I/IDEvent.h)

### `RE::IDEvent`

- [ ] `HasIDCode` — `virtual bool () const`
- [ ] `QDisabled` — `const bool () const noexcept`
- [ ] `QIDCode` — `const std::uint32_t () const noexcept`
- [ ] `QRawUserEvent` — `const BSFixedString &() const noexcept`
- [ ] `QUserEvent` — `virtual const BSFixedString &() const`

</details>

<details>
<summary><code>RE/I/IEventCallback.h</code></summary>

## [`RE/I/IEventCallback.h`](../native/lib/commonlibf4/include/RE/I/IEventCallback.h)

### `RE::REFREventCallbacks::IEventCallback`

- [ ] `GetType` — `virtual const BSFixedString *()`
- [ ] `Load` — `virtual bool (const BSStorage &)`
- [ ] `Save` — `virtual bool (BSStorage &)`
- [ ] `operator()` — `virtual void ()`

</details>

<details>
<summary><code>RE/I/IFormFactory.h</code></summary>

## [`RE/I/IFormFactory.h`](../native/lib/commonlibf4/include/RE/I/IFormFactory.h)

### `RE::IFormFactory`

- [ ] `DoCreate` — `virtual TESForm *()`
- [ ] `GetFormFactories` — `static auto () -> std::span<IFormFactory *, std::to_underlying(ENUM_FORM_ID::kTotal)>`
- [ ] `GetFormID` — `virtual ENUM_FORM_ID () const`
- [ ] `GetFormName` — `virtual const char *() const`
- [ ] `GetObjectCategory` — `virtual OBJECT_CATEGORY_TYPE () const`
- [ ] `GetObjectName` — `virtual const char *() const`
- [ ] `GetObjectType` — `virtual OBJECT_TYPE () const`
- [ ] `GetPropertyBridge` — `virtual BGSMod::Property::BridgeI *() const`

</details>

<details>
<summary><code>RE/I/IKeywordFormBase.h</code></summary>

## [`RE/I/IKeywordFormBase.h`](../native/lib/commonlibf4/include/RE/I/IKeywordFormBase.h)

### `RE::IKeywordFormBase`

- [ ] `CollectAllKeywords` — `virtual void (BSScrapArray<const BGSKeyword *> &, const TBO_InstanceData *) const`
- [ ] `HasKeyword` — `virtual bool (const BGSKeyword *, const TBO_InstanceData *) const`

</details>

<details>
<summary><code>RE/I/IMemoryHeap.h</code></summary>

## [`RE/I/IMemoryHeap.h`](../native/lib/commonlibf4/include/RE/I/IMemoryHeap.h)

### `RE::IMemoryHeap`

- [ ] `Allocate` — `virtual void *(std::size_t, std::uint32_t)`
- [ ] `AllocateAlignImpl` — `virtual void *(std::size_t, std::uint32_t)`
- [ ] `ContainsBlockImpl` — `virtual bool (const void *) const`
- [ ] `Deallocate` — `virtual void (void *, std::uint32_t)`
- [ ] `DeallocateAlignImpl` — `virtual void (void *&)`
- [ ] `GetHeapStats` — `virtual void (HeapStats *, bool)`
- [ ] `GetName` — `virtual const char *() const`
- [ ] `GetPageSize` — `virtual std::uint32_t () const`
- [ ] `PointerInHeap` — `virtual bool (const void *) const`
- [ ] `ShouldTrySmallBlockPools` — `virtual bool (std::size_t, MEM_CONTEXT)`
- [ ] `TotalSize` — `virtual std::size_t (const void *) const`

</details>

<details>
<summary><code>RE/I/IMemoryStore.h</code></summary>

## [`RE/I/IMemoryStore.h`](../native/lib/commonlibf4/include/RE/I/IMemoryStore.h)

### `RE::IMemoryStore`

- [ ] `AllocateAlignImpl` — `virtual void *(std::size_t, std::uint32_t)`
- [ ] `DeallocateAlignImpl` — `virtual void (void *&)`
- [ ] `TryAllocateImpl` — `virtual void *(std::size_t, std::uint32_t)`

</details>

<details>
<summary><code>RE/I/IMemoryStoreBase.h</code></summary>

## [`RE/I/IMemoryStoreBase.h`](../native/lib/commonlibf4/include/RE/I/IMemoryStoreBase.h)

### `RE::IMemoryStoreBase`

- [ ] `ContainsBlockImpl` — `virtual bool (const void *) const`
- [ ] `GetMemoryStats` — `virtual void (MemoryStats *)`
- [ ] `Size` — `virtual std::size_t (const void *) const`

</details>

<details>
<summary><code>RE/I/IMenu.h</code></summary>

## [`RE/I/IMenu.h`](../native/lib/commonlibf4/include/RE/I/IMenu.h)

### `RE::IMenu`

- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `AdvancesUnderPauseMenu` — `bool () const noexcept`
- [ ] `AssignsCursorToRenderer` — `bool () const noexcept`
- [ ] `CacheShaderFXQuadsForRenderer_Impl` — `virtual bool ()`
- [ ] `CanAdvanceMovie` — `virtual bool (bool)`
- [ ] `CanHandleWhenDisabled` — `virtual bool (const ButtonEvent *)`
- [ ] `DoAdvanceMovie` — `void (float)`
- [ ] `IsMenuDisplayEnabled` — `bool () const noexcept`
- [ ] `OnAddedToMenuStack` — `virtual void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [ ] `OnMenuDisplayStateChanged` — `virtual void ()`
- [ ] `OnMenuStackChanged` — `virtual void (const BSFixedString &, bool)`
- [ ] `OnRemovedFromMenuStack` — `virtual void ()`
- [ ] `OnSetSafeRect` — `void ()`
- [ ] `OnStack` — `bool () const noexcept`
- [ ] `PassesRenderConditionText` — `virtual bool (MENU_RENDER_CONTEXT, const BSFixedString &) const`
- [ ] `PostDisplay` — `virtual void ()`
- [ ] `PreDisplay` — `virtual void ()`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `ProcessScaleformEvent` — `UI_MESSAGE_RESULTS (Scaleform::GFx::Movie *, const IUIMessageData *)`
- [ ] `RefreshPlatform` — `void ()`
- [ ] `RendersUnderPauseMenu` — `bool () const noexcept`
- [ ] `SetIsTopButtonBar` — `virtual void (bool)`
- [ ] `SetMenuCodeObject` — `void (Scaleform::GFx::Movie &, std::string_view)`
- [ ] `SetViewportRect` — `virtual void (const NiRect<float> &)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `TransferCachedShaderFXQuadsForRenderer` — `virtual void (const BSFixedString &)`
- [ ] `UpdateFlag` — `void (UI_MENU_FLAGS, bool) noexcept`
- [ ] `UsesCursor` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/I/IMessageBoxCallback.h</code></summary>

## [`RE/I/IMessageBoxCallback.h`](../native/lib/commonlibf4/include/RE/I/IMessageBoxCallback.h)

### `RE::IMessageBoxCallback`

- [ ] `operator()` — `virtual void (std::uint8_t)`

</details>

<details>
<summary><code>RE/I/IMovementPlayerControls.h</code></summary>

## [`RE/I/IMovementPlayerControls.h`](../native/lib/commonlibf4/include/RE/I/IMovementPlayerControls.h)

### `RE::IMovementPlayerControls`

- [ ] `GetControllerOutput` — `virtual void (std::uint32_t, PlayerControlsMovementData &)`

</details>

<details>
<summary><code>RE/I/IMovementPlayerControlsFilter.h</code></summary>

## [`RE/I/IMovementPlayerControlsFilter.h`](../native/lib/commonlibf4/include/RE/I/IMovementPlayerControlsFilter.h)

### `RE::IMovementPlayerControlsFilter`

- [ ] `DampenInput` — `virtual bool (float &, float &) const`
- [ ] `DampenRotationInput` — `virtual bool () const`
- [ ] `FilterControllerOutput` — `virtual void (const MovementData &, MovementData &, float) const`
- [ ] `FilterDampenedOutput` — `virtual void (const MovementData &, MovementData &) const`
- [ ] `ForceWalkBeforeRun` — `virtual bool () const`
- [ ] `GetNormalizedAngleAccelerationMultiplier` — `virtual float () const`
- [ ] `IsInCombatStance` — `virtual bool () const`
- [ ] `IsInThirdPerson` — `virtual bool () const`
- [ ] `ShouldPlayLargeDeltas` — `virtual bool () const`

</details>

<details>
<summary><code>RE/I/IMovementState.h</code></summary>

## [`RE/I/IMovementState.h`](../native/lib/commonlibf4/include/RE/I/IMovementState.h)

### `RE::IMovementState`

- [ ] `DoCanRotate` — `virtual bool () const`
- [ ] `DoGetAnimationSpeed` — `virtual float () const`
- [ ] `DoGetCharacterState` — `virtual CHARACTER_STATE () const`
- [ ] `DoGetCollisionFilter` — `virtual std::uint32_t () const`
- [ ] `DoGetCurrentMaxSpeeds` — `virtual bool (Movement::MaxSpeeds &) const`
- [ ] `DoGetCurrentSpeed` — `virtual float () const`
- [ ] `DoGetDefaultMovementParameters` — `virtual const IMovementParameters &() const`
- [ ] `DoGetEulerAngles` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetFaceTargetAllowRoll` — `virtual bool () const`
- [ ] `DoGetFaceTargetSource` — `virtual void (NiPoint3 &, NiPoint3 &) const`
- [ ] `DoGetFlightAngleGain` — `virtual float () const`
- [ ] `DoGetLocation` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetLookingHeight` — `virtual float () const`
- [ ] `DoGetLookingLocation` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetMaxAngles` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetMovementHeight` — `virtual float () const`
- [ ] `DoGetMovementLength` — `virtual float () const`
- [ ] `DoGetMovementPitch` — `virtual float () const`
- [ ] `DoGetMovementRadius` — `virtual float () const`
- [ ] `DoGetMovementRotation` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetMovementSpeed` — `virtual float () const`
- [ ] `DoGetMovementWidth` — `virtual float () const`
- [ ] `DoGetNumericID` — `virtual std::uint32_t () const`
- [ ] `DoGetPathingLocation` — `virtual void (BSPathingLocation &) const`
- [ ] `DoGetPathingRadius` — `virtual float () const`
- [ ] `DoGetRotationSpeed` — `virtual void (NiPoint3 &) const`
- [ ] `DoGetSprinting` — `virtual bool () const`
- [ ] `DoGetUseVelocityObstacles` — `virtual bool () const`
- [ ] `DoIsHovering` — `virtual bool () const`
- [ ] `DoMakeDefaultMovementParameters` — `virtual bool (BSTSmartPointer<IMovementParameters> &) const`
- [ ] `DoShouldDecelerateToStop` — `virtual bool (float, float &) const`
- [ ] `DoUpdatePathingRequest` — `virtual bool (const BSTSmartPointer<BSPathingRequest> &) const`

</details>

<details>
<summary><code>RE/I/IPathFollowerState.h</code></summary>

## [`RE/I/IPathFollowerState.h`](../native/lib/commonlibf4/include/RE/I/IPathFollowerState.h)

### `RE::IPathFollowerState`

- [ ] `LoadGame` — `virtual void (BSPathingStreamRead *, const ICheckEndReachedFunctorMapper *)`
- [ ] `SaveGame` — `virtual void (BSPathingStreamWrite *, const ICheckEndReachedFunctorMapper *)`
- [ ] `Update` — `virtual IPathFollowerState::PATH_FOLLOWER_STATE_RESULT (const PathFollowerStateUpdateData *, MovementPlannerAgentReturnDataSmallDelta *, MovementTweenerAgentOutputData *)`

</details>

<details>
<summary><code>RE/I/IPipboyThrottledValue.h</code></summary>

## [`RE/I/IPipboyThrottledValue.h`](../native/lib/commonlibf4/include/RE/I/IPipboyThrottledValue.h)

### `RE::IPipboyThrottledValue`

- [ ] `Update` — `void *()`

</details>

<details>
<summary><code>RE/I/IPostAnimationChannelUpdateFunctor.h</code></summary>

## [`RE/I/IPostAnimationChannelUpdateFunctor.h`](../native/lib/commonlibf4/include/RE/I/IPostAnimationChannelUpdateFunctor.h)

### `RE::IPostAnimationChannelUpdateFunctor`

- [ ] `DoPostAnimationChannelUpdate` — `virtual void ()`

</details>

<details>
<summary><code>RE/I/IRendererResourceManager.h</code></summary>

## [`RE/I/IRendererResourceManager.h`](../native/lib/commonlibf4/include/RE/I/IRendererResourceManager.h)

### `RE::IRendererResourceManager`

- [ ] `ApplyMaterials` — `virtual void (NiAVObject *)`
- [ ] `ConvertBSTriShapeToBSDynamicTriShape` — `virtual void (NiNode *, NiDefaultAVObjectPalette *)`
- [ ] `CreateDefaultEffectShaderProperty` — `virtual NiShadeProperty *(bool, bool)`
- [ ] `CreateDynamicLineShape` — `virtual BSDynamicLines *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateDynamicLineShape` — `virtual BSDynamicLines *(std::uint32_t, std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateDynamicLineShape` — `virtual void *(NiStream *, std::uint64_t, std::uint32_t, std::uint32_t)`
- [ ] `CreateDynamicTriShape` — `virtual BSDynamicTriShape *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateDynamicTriShape` — `virtual BSDynamicTriShape *(std::uint32_t, std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateLineShape` — `virtual BSLines *(std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateMeshLODTriShape` — `virtual BSMeshLODTriShape *(BSTriShape *, std::uint32_t *, std::uint32_t)`
- [ ] `CreateMeshLODTriShape` — `virtual BSMeshLODTriShape *(std::uint32_t *, std::uint32_t, std::uint64_t, std::uint32_t, std::uint32_t, void *)`
- [ ] `CreateParticleShape` — `virtual void *()`
- [ ] `CreateStreamingTexture` — `virtual void (NiTexture *, const void *, void *)`
- [ ] `CreateStreamingTextureArraySlice` — `virtual bool (NiTexture *, const void *, void *, std::uint32_t)`
- [ ] `CreateSubIndexTriShape` — `virtual BSSubIndexTriShape *(std::uint32_t, std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *)`
- [ ] `CreateTangentSpace` — `virtual void (std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiPoint3 *, NiPoint3 *, NiPoint3 *)`
- [ ] `CreateTriShape` — `virtual BSTriShape *(std::uint32_t, std::uint16_t *, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, NiPoint3 *, NiPoint3 *, NiPoint3 *, NiColorA *, NiColorA *, std::uint8_t *, NiColorA *, NiColorA *, float *, bool)`
- [ ] `CreateTriShape` — `virtual BSTriShape *(std::uint32_t, std::uint32_t, NiPoint3 *, NiPoint2 *, NiColorA *, std::uint16_t *)`
- [ ] `CreateTriShape` — `virtual void *(NiStream *, std::uint64_t, std::uint32_t, std::uint32_t, char **)`
- [ ] `CreateTriShapeRendererData` — `virtual void *(void *, std::uint64_t, std::uint16_t *, std::uint32_t)`
- [ ] `CreateVertexBuffer` — `virtual void *(std::uint32_t *, void *, std::uint32_t, std::uint64_t)`
- [ ] `DecRefDynamicLines` — `virtual void (void *)`
- [ ] `DecRefDynamicTriShape` — `virtual void (void *)`
- [ ] `DecRefLines` — `virtual void (void *)`
- [ ] `DecRefParticleShape` — `virtual void (void *)`
- [ ] `DecRefTexture` — `virtual void (BSGraphics::Texture *)`
- [ ] `DecRefTriShape` — `virtual void (void *)`
- [ ] `DecRefVertexBuffer` — `virtual void (void *)`
- [ ] `FindIntersectionsTriShapeFastPath` — `virtual bool (const NiPoint3 *, const NiPoint3 *, NiPick *, BSTriShape *)`
- [ ] `FinishStreamingTexture` — `virtual void (NiTexture *)`
- [ ] `FinishStreamingTextureUpgade` — `virtual void (NiTexture *)`
- [ ] `GetCameraVectors` — `virtual void (NiPoint3 *, NiPoint3 *, NiPoint3 *)`
- [ ] `GetFadeNodeSettings` — `virtual void (FadeNodeSettings *)`
- [ ] `GetShaderFrameCount` — `virtual float ()`
- [ ] `GetShaderTimerDelta` — `virtual float ()`
- [ ] `GetTextureFormat` — `virtual std::uint32_t (NiTexture *)`
- [ ] `GetTextureWidthHeight` — `virtual void (NiTexture *, std::uint32_t *, std::uint32_t *)`
- [ ] `IncRefDynamicLines` — `virtual void (void *)`
- [ ] `IncRefDynamicTriShape` — `virtual void (void *)`
- [ ] `IncRefLines` — `virtual void (void *)`
- [ ] `IncRefParticleShape` — `virtual void (void *)`
- [ ] `IncRefTexture` — `virtual void (BSGraphics::Texture *)`
- [ ] `IncRefTriShape` — `virtual void (void *)`
- [ ] `LoadTexture` — `virtual void (NiTexture *)`
- [ ] `LoadUpgradeTextureData` — `virtual void (NiTexture *)`
- [ ] `ReadStreamingTextureData` — `virtual bool (NiTexture *, void *)`
- [ ] `ReadStreamingTextureDataToArraySlice` — `virtual bool (NiTexture *, void *, std::uint32_t)`
- [ ] `SetTriShapeStreamDynamicFlags` — `virtual void (std::uint32_t)`
- [ ] `UpdateIndexBufferForInstancing` — `virtual std::uint32_t (BSMultiStreamInstanceTriShape *, std::uint32_t)`
- [ ] `UpdateStreamingTextureToDesiredMipLevel` — `virtual bool (NiTexture *, std::uint32_t *, void *, void *)`
- [ ] `UpdateTextureToDesiredMipLevel` — `virtual bool (NiTexture *, std::uint32_t *)`

</details>

<details>
<summary><code>RE/I/IUIMessageData.h</code></summary>

## [`RE/I/IUIMessageData.h`](../native/lib/commonlibf4/include/RE/I/IUIMessageData.h)

### `RE::IUIMessageData`

- [ ] `QData` — `virtual IUIMessageData *()`
- [ ] `QData` — `virtual const IUIMessageData *() const`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffect.h</code></summary>

## [`RE/I/ImageSpaceEffect.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffect.h)

### `RE::ImageSpaceEffect`

- [ ] `BorrowTextures` — `virtual void (ImageSpaceEffectParam *)`
- [ ] `Dispatch` — `virtual void (ImageSpaceEffectParam *, bool, std::uint32_t, EffectDesc *)`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `RestoreRenderStates` — `virtual bool (ImageSpaceEffectParam *)`
- [ ] `ReturnTextures` — `virtual void ()`
- [ ] `SetRenderStates` — `virtual bool (ImageSpaceEffectParam *)`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `Shutdown` — `virtual void ()`
- [ ] `UpdateComputeShaderParam` — `virtual void (std::uint32_t)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectBokehDepthOfField.h</code></summary>

## [`RE/I/ImageSpaceEffectBokehDepthOfField.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectBokehDepthOfField.h)

### `RE::ImageSpaceEffectBokehDepthOfField`

- [ ] `IsActive` — `virtual bool ()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectDepthOfField.h</code></summary>

## [`RE/I/ImageSpaceEffectDepthOfField.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectDepthOfField.h)

### `RE::ImageSpaceEffectDepthOfField`

- [ ] `BorrowTextures` — `virtual void (ImageSpaceEffectParam *)`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `ReturnTextures` — `virtual void ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectFullScreenBlur.h</code></summary>

## [`RE/I/ImageSpaceEffectFullScreenBlur.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectFullScreenBlur.h)

### `RE::ImageSpaceEffectFullScreenBlur`

- [ ] `BorrowTextures` — `virtual void (ImageSpaceEffectParam *)`
- [ ] `GetDisable` — `static bool *()`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `ReturnTextures` — `virtual void ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectGetHit.h</code></summary>

## [`RE/I/ImageSpaceEffectGetHit.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectGetHit.h)

### `RE::ImageSpaceEffectGetHit`

- [ ] `BorrowTextures` — `virtual void (ImageSpaceEffectParam *)`
- [ ] `GetDisable` — `static bool *()`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `ReturnTextures` — `virtual void ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectHDR.h</code></summary>

## [`RE/I/ImageSpaceEffectHDR.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectHDR.h)

### `RE::ImageSpaceEffectHDR`

- [ ] `GetUsePipboyScreenMask` — `static bool *()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `Shutdown` — `virtual void ()`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectMotionBlur.h</code></summary>

## [`RE/I/ImageSpaceEffectMotionBlur.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectMotionBlur.h)

### `RE::ImageSpaceEffectMotionBlur`

- [ ] `IsActive` — `virtual bool ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectPipboyScreen.h</code></summary>

## [`RE/I/ImageSpaceEffectPipboyScreen.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectPipboyScreen.h)

### `RE::ImageSpaceEffectPipboyScreen`

- [ ] `GetPowerArmorPipboy` — `static bool *()`
- [ ] `ReturnTextures` — `virtual void ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectRadialBlur.h</code></summary>

## [`RE/I/ImageSpaceEffectRadialBlur.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectRadialBlur.h)

### `RE::ImageSpaceEffectRadialBlur`

- [ ] `GetDisable` — `static bool *()`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceEffectTemporalAA.h</code></summary>

## [`RE/I/ImageSpaceEffectTemporalAA.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceEffectTemporalAA.h)

### `RE::ImageSpaceEffectTemporalAA`

- [ ] `GetMaskS` — `static std::uint32_t *()`
- [ ] `IsActive` — `virtual bool ()`
- [ ] `Render` — `virtual void (BSTriShape *, ImageSpaceEffectParam *)`
- [ ] `Setup` — `virtual void (ImageSpaceManager *, ImageSpaceEffectParam *)`
- [ ] `UpdateParams` — `virtual bool (ImageSpaceEffectParam *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceManager.h</code></summary>

## [`RE/I/ImageSpaceManager.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceManager.h)

### `RE::ImageSpaceManager`

- [ ] `GetSingleton` — `static ImageSpaceManager *()`

</details>

<details>
<summary><code>RE/I/ImageSpaceModifierInstance.h</code></summary>

## [`RE/I/ImageSpaceModifierInstance.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceModifierInstance.h)

### `RE::ImageSpaceModifierInstance`

- [ ] `Apply` — `virtual void ()`
- [ ] `IsExpired` — `virtual bool ()`
- [ ] `IsForm` — `virtual ImageSpaceModifierInstanceForm *()`
- [ ] `PrintInfo` — `virtual void (char *)`
- [ ] `Stop` — `void ()`

</details>

<details>
<summary><code>RE/I/ImageSpaceModifierInstanceDOF.h</code></summary>

## [`RE/I/ImageSpaceModifierInstanceDOF.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceModifierInstanceDOF.h)

### `RE::ImageSpaceModifierInstanceDOF`

- [ ] `Apply` — `virtual void ()`
- [ ] `PrintInfo` — `virtual void (char *)`
- [ ] `Trigger` — `static ImageSpaceModifierInstanceDOF *(float, float, float, float, DepthOfFieldMode, float, float)`

</details>

<details>
<summary><code>RE/I/ImageSpaceModifierInstanceForm.h</code></summary>

## [`RE/I/ImageSpaceModifierInstanceForm.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceModifierInstanceForm.h)

### `RE::ImageSpaceModifierInstanceForm`

- [ ] `Apply` — `virtual void ()`
- [ ] `IsExpired` — `virtual bool ()`
- [ ] `IsForm` — `virtual ImageSpaceModifierInstanceForm *()`
- [ ] `PrintInfo` — `virtual void (char *)`
- [ ] `Stop` — `static void (TESImageSpaceModifier *)`
- [ ] `Stop` — `static void (const BSFixedString &)`
- [ ] `Trigger` — `static ImageSpaceModifierInstanceForm *(TESImageSpaceModifier *, float, NiAVObject *)`
- [ ] `Trigger` — `static ImageSpaceModifierInstanceForm *(const BSFixedString &)`

</details>

<details>
<summary><code>RE/I/ImageSpaceModifierInstanceRB.h</code></summary>

## [`RE/I/ImageSpaceModifierInstanceRB.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceModifierInstanceRB.h)

### `RE::ImageSpaceModifierInstanceRB`

- [ ] `Apply` — `virtual void ()`
- [ ] `PrintInfo` — `virtual void (char *)`

</details>

<details>
<summary><code>RE/I/ImageSpaceModifierInstanceTemp.h</code></summary>

## [`RE/I/ImageSpaceModifierInstanceTemp.h`](../native/lib/commonlibf4/include/RE/I/ImageSpaceModifierInstanceTemp.h)

### `RE::ImageSpaceModifierInstanceTemp`

- [ ] `IsExpired` — `virtual bool ()`
- [ ] `PrintInfo` — `virtual void (char *)`

</details>

<details>
<summary><code>RE/I/InputEvent.h</code></summary>

## [`RE/I/InputEvent.h`](../native/lib/commonlibf4/include/RE/I/InputEvent.h)

### `RE::InputEvent`

- [ ] `As` — `template: T *()`
- [ ] `As` — `template: T *() noexcept`
- [ ] `As` — `template: const T *() const`
- [ ] `As` — `template: const T *() const noexcept`
- [ ] `HasIDCode` — `virtual bool () const`
- [ ] `QUserEvent` — `virtual const BSFixedString &() const`

</details>

<details>
<summary><code>RE/I/Interface3D.h</code></summary>

## [`RE/I/Interface3D.h`](../native/lib/commonlibf4/include/RE/I/Interface3D.h)

### `RE::Interface3D::Renderer`

- [ ] `Create` — `static Renderer *(const BSFixedString &, UI_DEPTH_PRIORITY, float, bool)`
- [ ] `Disable` — `void ()`
- [ ] `DisableAll` — `static void (bool)`
- [ ] `Enable` — `void (bool)`
- [ ] `GetByName` — `static Renderer *(const BSFixedString &)`
- [ ] `MainScreen_AddPointLight` — `void (NiPoint3, NiColor, float, float)`
- [ ] `MainScreen_AddSpotLight` — `void (NiPoint3, NiPoint3, NiAVObject *, float, NiColor, float, float, bool)`
- [ ] `MainScreen_ClearLights` — `void ()`
- [ ] `MainScreen_EnableAO` — `void (bool)`
- [ ] `MainScreen_EnableScreenAttached3DMasking` — `void (const char *, const char *)`
- [ ] `MainScreen_RegisterGeometryRequiringFullViewport` — `void (NiAVObject *)`
- [ ] `MainScreen_SetBackgroundMode` — `void (BackgroundMode)`
- [ ] `MainScreen_SetClearDepthStencil` — `void (bool)`
- [ ] `MainScreen_SetHideScreenWhenDisabled` — `void (bool)`
- [ ] `MainScreen_SetMenuBlendMode` — `void (OffscreenMenuBlendMode)`
- [ ] `MainScreen_SetMenuIntensity` — `void (float, float)`
- [ ] `MainScreen_SetOpacityAlpha` — `void (float)`
- [ ] `MainScreen_SetPostAA` — `void (bool)`
- [ ] `MainScreen_SetScreenAttached3D` — `void (NiAVObject *)`
- [ ] `MainScreen_SetUseDeferredRenderer` — `void (bool)`
- [ ] `MainScreen_SetWorldAttached3D` — `void (NiAVObject *)`
- [ ] `MainScreen_SetWorldAttachedMenuIntensity` — `void (float, float)`
- [ ] `Offscreen_AddLight` — `void (NiPoint3, NiColor, NiColor, float)`
- [ ] `Offscreen_Clear3D` — `void ()`
- [ ] `Offscreen_ClearLights` — `void ()`
- [ ] `Offscreen_Enable3D` — `void (bool)`
- [ ] `Offscreen_GetRenderTargetHeight` — `std::uint32_t ()`
- [ ] `Offscreen_GetRenderTargetWidth` — `std::uint32_t ()`
- [ ] `Offscreen_Set3D` — `void (NiAVObject *)`
- [ ] `Offscreen_SetBackgroundColor` — `void (const NiColorA &)`
- [ ] `Offscreen_SetClearDepthStencil` — `void (bool)`
- [ ] `Offscreen_SetClearRenderTarget` — `void (bool)`
- [ ] `Offscreen_SetDebugMode` — `void (bool, bool, std::uint32_t)`
- [ ] `Offscreen_SetDirectionalLight` — `void (float, float, NiColor, float)`
- [ ] `Offscreen_SetDisplayMode` — `void (ScreenMode, const char *, const char *)`
- [ ] `Offscreen_SetPostEffect` — `void (PostEffect)`
- [ ] `Offscreen_SetRenderTargetSize` — `void (OffscreenMenuSize)`
- [ ] `Offscreen_SetUseLongRangeCamera` — `void (bool)`
- [ ] `Release` — `void ()`
- [ ] `SetViewport` — `void (Scaleform::GFx::Movie &, const NiRect<float> &)`

</details>

<details>
<summary><code>RE/I/Inventory3DManager.h</code></summary>

## [`RE/I/Inventory3DManager.h`](../native/lib/commonlibf4/include/RE/I/Inventory3DManager.h)

### `RE::Inventory3DManager`

- [ ] `Begin3D` — `void ()`
- [ ] `ClearModel` — `void ()`
- [ ] `DisableRendering` — `void (const BSFixedString &)`
- [ ] `EnableRendering` — `void (const BSFixedString &)`
- [ ] `End3D` — `void ()`
- [ ] `SetModelScale` — `void (float)`
- [ ] `SetModelScreenPosition` — `void (const NiPoint3 &, bool)`

</details>

<details>
<summary><code>RE/I/InventoryInterface.h</code></summary>

## [`RE/I/InventoryInterface.h`](../native/lib/commonlibf4/include/RE/I/InventoryInterface.h)

### `RE::BSCRC32<InventoryInterface::Handle>`

- [ ] `operator()` — `std::uint32_t (InventoryInterface::Handle) const noexcept`

</details>

<details>
<summary><code>RE/I/InventoryItemDisplayData.h</code></summary>

## [`RE/I/InventoryItemDisplayData.h`](../native/lib/commonlibf4/include/RE/I/InventoryItemDisplayData.h)

### `RE::InventoryItemDisplayData`

- [ ] `PopulateFlashObject` — `void (Scaleform::GFx::Value &)`

</details>

<details>
<summary><code>RE/I/InventoryUserUIUtils.h</code></summary>

## [`RE/I/InventoryUserUIUtils.h`](../native/lib/commonlibf4/include/RE/I/InventoryUserUIUtils.h)

### `RE::InventoryUserUIUtils`

- [ ] `AddItemCardInfoEntry` — `void (Scaleform::GFx::Value &, Scaleform::GFx::Value &, const char *, Scaleform::GFx::Value)`
- [ ] `AddItemCardInfoEntry` — `void (Scaleform::GFx::Value &, Scaleform::GFx::Value &, const char *, Scaleform::GFx::Value, float, float, float)`
- [ ] `AddItemCardInfoEntry` — `void (Scaleform::GFx::Value &, const char *, Scaleform::GFx::Value)`

### `RE::InventoryUserUIUtils::detail`

- [ ] `AddItemCardInfoEntry` — `void (Scaleform::GFx::Value &, Scaleform::GFx::Value &, const BSFixedStringCS &, Scaleform::GFx::Value &, float, float, float)`

</details>

<details>
<summary><code>RE/I/ItemCrafted.h</code></summary>

## [`RE/I/ItemCrafted.h`](../native/lib/commonlibf4/include/RE/I/ItemCrafted.h)

### `RE::ItemCrafted`

- [ ] `NotifyOfItemCrafted` — `void (const TESFurniture *, const BGSConstructibleObject *)`
- [ ] `RegisterSink` — `void (BSTEventSink<Event> *)`
- [ ] `UnregisterSink` — `void (BSTEventSink<Event> *)`

</details>

<details>
<summary><code>RE/L/LevelIncrease.h</code></summary>

## [`RE/L/LevelIncrease.h`](../native/lib/commonlibf4/include/RE/L/LevelIncrease.h)

### `RE::LevelIncrease`

- [ ] `GetEventSource` — `BSTEventSource<LevelIncrease::Event> *()`

</details>

<details>
<summary><code>RE/L/LoadingMenu.h</code></summary>

## [`RE/L/LoadingMenu.h`](../native/lib/commonlibf4/include/RE/L/LoadingMenu.h)

### `RE::LoadingMenu`

- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `Call` — `virtual void (const Params &)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `PopulateLoadScreens` — `void ()`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `StartTestingLoadMenu` — `static void ()`

</details>

<details>
<summary><code>RE/L/LockpickingMenu.h</code></summary>

## [`RE/L/LockpickingMenu.h`](../native/lib/commonlibf4/include/RE/L/LockpickingMenu.h)

### `RE::LockpickingMenu`

- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `DamageLockpick` — `static void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [ ] `OnMouseMoveEvent` — `virtual void (const MouseMoveEvent *)`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `OpenLockpickingMenu` — `static void (TESObjectREFR *)`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`

</details>

<details>
<summary><code>RE/L/LocksPicked.h</code></summary>

## [`RE/L/LocksPicked.h`](../native/lib/commonlibf4/include/RE/L/LocksPicked.h)

### `RE::LocksPicked`

- [ ] `GetEventSource` — `static BSTEventSource<LocksPicked::Event> *()`

</details>

<details>
<summary><code>RE/M/MagicItem.h</code></summary>

## [`RE/M/MagicItem.h`](../native/lib/commonlibf4/include/RE/M/MagicItem.h)

### `RE::MagicItem`

- [ ] `AdjustCost` — `virtual void (float &, Actor *) const`
- [ ] `CopyMagicItemData` — `virtual void (MagicItem *)`
- [ ] `GetAssociatedSkill` — `virtual ActorValueInfo *() const`
- [ ] `GetCastingType` — `virtual MagicSystem::CastingType () const`
- [ ] `GetChargeTime` — `virtual float () const`
- [ ] `GetChunkID` — `virtual CHUNK_ID ()`
- [ ] `GetData` — `virtual Data *()`
- [ ] `GetData` — `virtual const Data *() const`
- [ ] `GetDataSize` — `virtual std::size_t () const`
- [ ] `GetDelivery` — `virtual MagicSystem::Delivery () const`
- [ ] `GetFixedCastDuration` — `virtual float () const`
- [ ] `GetMaxEffectCount` — `virtual std::uint32_t () const`
- [ ] `GetNoAbsorb` — `virtual bool () const`
- [ ] `GetNoDualCastModifications` — `virtual bool () const`
- [ ] `GetRange` — `virtual float () const`
- [ ] `GetSkillUsageData` — `virtual bool (SkillUsageData &) const`
- [ ] `GetSpellType` — `virtual MagicSystem::SpellType () const`
- [ ] `IgnoreLOS` — `virtual bool () const`
- [ ] `IgnoreResistance` — `virtual bool () const`
- [ ] `InitFromChunk` — `virtual void (TESFile *)`
- [ ] `IsFood` — `virtual bool () const`
- [ ] `IsMedicine` — `virtual bool () const`
- [ ] `IsPoison` — `virtual bool () const`
- [ ] `IsTwoHanded` — `virtual bool () const`
- [ ] `IsValidDelivery` — `virtual bool (MagicSystem::Delivery)`
- [ ] `LoadChunkDataPostProcess` — `virtual void (TESFile *)`
- [ ] `LoadMagicItemChunk` — `virtual void (TESFile *, CHUNK_ID)`
- [ ] `SetCastingType` — `virtual void (MagicSystem::CastingType)`
- [ ] `SetDelivery` — `virtual void (MagicSystem::Delivery)`

</details>

<details>
<summary><code>RE/M/MagicTarget.h</code></summary>

## [`RE/M/MagicTarget.h`](../native/lib/commonlibf4/include/RE/M/MagicTarget.h)

### `RE::MagicTarget`

- [ ] `AddTarget` — `virtual bool (AddTargetData &)`
- [ ] `CanAddActiveEffect` — `virtual bool () const`
- [ ] `CheckAbsorb` — `virtual bool (Actor *, MagicItem *, const EffectItem *)`
- [ ] `CheckResistance` — `virtual float (MagicItem *, EffectItem *, TESBoundObject *) const`
- [ ] `EffectActiveStatusChanged` — `virtual void (ActiveEffect *)`
- [ ] `EffectAdded` — `virtual void (ActiveEffect *)`
- [ ] `EffectRemoved` — `virtual void (ActiveEffect *)`
- [ ] `GetActiveEffectList` — `virtual ActiveEffectList *()`
- [ ] `GetTargetStatsObject` — `virtual TESObjectREFR *()`
- [ ] `InvalidateCommandedActorEffect` — `virtual void (ActiveEffect *)`
- [ ] `IsInvulnerable` — `virtual bool () const`
- [ ] `IsTakingHealthDamageFromActiveEffect` — `bool ()`
- [ ] `IsTakingRadDamageFromActiveEffect` — `bool ()`
- [ ] `MagicTargetIsActor` — `virtual bool ()`

</details>

<details>
<summary><code>RE/M/Main.h</code></summary>

## [`RE/M/Main.h`](../native/lib/commonlibf4/include/RE/M/Main.h)

### `RE::Main`

- [ ] `GetLandLODRoot` — `static NiNode *()`
- [ ] `GetObjectLODRoot` — `static NiNode *()`
- [ ] `GetSingleton` — `static Main *()`
- [ ] `GetWorldRootNode` — `static SceneGraph *()`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PositionPlayerEvent &, BSTEventSource<PositionPlayerEvent> *)`
- [ ] `QGameDataLoaded` — `static bool ()`
- [ ] `QGameSystemsShouldUpdate` — `static bool ()`
- [ ] `SetCameraFOV` — `void (float)`
- [ ] `WorldRootCamera` — `static NiCamera *()`

</details>

<details>
<summary><code>RE/M/MemoryManager.h</code></summary>

## [`RE/M/MemoryManager.h`](../native/lib/commonlibf4/include/RE/M/MemoryManager.h)

### `RE`

- [ ] `aligned_alloc` — `template: T *()`
- [ ] `aligned_alloc` — `void *(std::size_t, std::size_t)`
- [ ] `aligned_free` — `void (void *)`
- [ ] `aligned_realloc` — `void *(void *, std::size_t, std::size_t)`
- [ ] `calloc` — `template: T *(std::size_t)`
- [ ] `calloc` — `void *(std::size_t, std::size_t)`
- [ ] `free` — `void (void *)`
- [ ] `malloc` — `template: T *()`
- [ ] `malloc` — `void *(std::size_t)`
- [ ] `realloc` — `void *(void *, std::size_t)`

### `RE::BGSInventoryList`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BGSTextureSet`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSExtraData`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSFlattenedBoneTree`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSInputEventUser`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSResource::Location`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSResource::StreamBase`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSScript::ArrayWrapper<BSScript::Variable>`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSScript::ArrayWrapper<T>`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSScript::IFunction`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSScript::Variable`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSSimpleList<T>`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSTArray<T, Allocator>`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSTObjectArena<T, Allocator, N>`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSTObjectArena<T, Allocator, N>::Page`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BSTTuple<T1, T2>`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BaseBotConfirmCallback`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::BaseFormComponent`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::ContainerItemExtra`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::ContainerItemExtra::Conditional`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::ContainerObject`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::ExamineConfirmMenu::ICallback`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::ExamineConfirmMenu::InitData`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::ExamineConfirmMenu::InitDataRepairFailure`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::ExamineConfirmMenu::InitDataScrap`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::ExtraDataList`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::GameScript::DelayFunctor`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::MemoryManager`

- [ ] `Allocate` — `void *(std::size_t, std::uint32_t, bool)`
- [ ] `Deallocate` — `void (void *, bool)`
- [ ] `GetSingleton` — `static MemoryManager &()`
- [ ] `GetThreadScrapHeap` — `ScrapHeap *()`
- [ ] `Reallocate` — `void *(void *, std::size_t, std::uint32_t, bool)`
- [ ] `RegisterMemoryManager` — `void ()`

### `RE::MemoryManager::AutoScrapBuffer`

- [ ] `GetPtr` — `void *() const noexcept`

### `RE::ModConfirmCallback`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::NiAVObject`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::NiAlphaProperty`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::NiNode`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::NiObject`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::NiObjectNET`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::NiRefObject`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::NiTMapItem<Key, T>`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::PerkRankData`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::PipboyValue`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::RepairFailureCallback`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::ScrapItemCallback`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::Setting`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::TESObjectREFR`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::TESSpellList::SpellData`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::UIMessage`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::Workshop::WorkshopMenuNode`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::bhkPhysicsSystem`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

### `RE::bhkPickData`

- [ ] `operator delete` — `static void (void *) noexcept`
- [ ] `operator delete` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete` — `static void (void *, void *) noexcept`
- [ ] `operator delete[]` — `static void (void *) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, std::size_t, std::align_val_t) noexcept`
- [ ] `operator delete[]` — `static void (void *, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new` — `static void *(std::size_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t)`
- [ ] `operator new[]` — `static void *(std::size_t, std::align_val_t, void *) noexcept`
- [ ] `operator new[]` — `static void *(std::size_t, void *) noexcept`

</details>

<details>
<summary><code>RE/M/MenuControls.h</code></summary>

## [`RE/M/MenuControls.h`](../native/lib/commonlibf4/include/RE/M/MenuControls.h)

### `RE::MenuControls`

- [ ] `ForcePauseGame` — `void () const`
- [ ] `ForceResumeGame` — `void () const`
- [ ] `GetSingleton` — `static MenuControls *()`
- [ ] `QueueScreenshot` — `bool () const`
- [ ] `RegisterHandler` — `void (BSInputEventUser *)`
- [ ] `UnregisterHandler` — `void (BSInputEventUser *)`

</details>

<details>
<summary><code>RE/M/MenuCursor.h</code></summary>

## [`RE/M/MenuCursor.h`](../native/lib/commonlibf4/include/RE/M/MenuCursor.h)

### `RE::MenuCursor`

- [ ] `CenterCursor` — `void ()`
- [ ] `ClearConstraints` — `void () noexcept`
- [ ] `ConstrainForPipboy` — `void ()`
- [ ] `ConstrainForPipboyPA` — `void ()`
- [ ] `GetSingleton` — `static MenuCursor *()`
- [ ] `RegisterCursor` — `void ()`
- [ ] `SetCursorConstraintsRaw` — `void (std::uint32_t, std::uint32_t, std::uint32_t, std::uint32_t)`
- [ ] `UnregisterCursor` — `void ()`

</details>

<details>
<summary><code>RE/M/MenuTopicManager.h</code></summary>

## [`RE/M/MenuTopicManager.h`](../native/lib/commonlibf4/include/RE/M/MenuTopicManager.h)

### `RE::MenuTopicManager`

- [ ] `GetSingleton` — `static MenuTopicManager *()`
- [ ] `IsCurrentSpeaker` — `bool (const ObjectRefHandle &) const`

</details>

<details>
<summary><code>RE/M/MessageBoxMenu.h</code></summary>

## [`RE/M/MessageBoxMenu.h`](../native/lib/commonlibf4/include/RE/M/MessageBoxMenu.h)

### `RE::MessageBoxMenu`

- [ ] `Call` — `virtual void (const Params &)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `ShowMessage` — `void ()`

</details>

<details>
<summary><code>RE/M/MessageMenuManager.h</code></summary>

## [`RE/M/MessageMenuManager.h`](../native/lib/commonlibf4/include/RE/M/MessageMenuManager.h)

### `RE::MessageMenuManager`

- [ ] `Create` — `void (const char *, const char *, IMessageBoxCallback *, WARNING_TYPES, const char *, const char *, const char *, const char *, bool)`
- [ ] `GetSingleton` — `static MessageMenuManager *()`

</details>

<details>
<summary><code>RE/M/MissileProjectile.h</code></summary>

## [`RE/M/MissileProjectile.h`](../native/lib/commonlibf4/include/RE/M/MissileProjectile.h)

### `RE::MissileProjectile`

- [ ] `ShouldReorient` — `virtual bool () const`

</details>

<details>
<summary><code>RE/M/ModConfirmCallback.h</code></summary>

## [`RE/M/ModConfirmCallback.h`](../native/lib/commonlibf4/include/RE/M/ModConfirmCallback.h)

### `RE::ModConfirmCallback`

- [ ] `OnAccept` — `virtual void ()`

</details>

<details>
<summary><code>RE/M/MonitorAPO.h</code></summary>

## [`RE/M/MonitorAPO.h`](../native/lib/commonlibf4/include/RE/M/MonitorAPO.h)

### `RE::MonitorAPO`

- [ ] `LockForProcess` — `virtual REX::W32::HRESULT (std::uint32_t, const REX::W32::XAPO_LOCKFORPROCESS_BUFFER_PARAMETERS *, std::uint32_t, const REX::W32::XAPO_LOCKFORPROCESS_BUFFER_PARAMETERS *) noexcept`
- [ ] `Process` — `virtual void (std::uint32_t, const REX::W32::XAPO_PROCESS_BUFFER_PARAMETERS *, uint32_t, REX::W32::XAPO_PROCESS_BUFFER_PARAMETERS *, REX::W32::BOOL) noexcept`
- [ ] `Reset` — `virtual void () noexcept`

</details>

<details>
<summary><code>RE/N/NEW_REFR_DATA.h</code></summary>

## [`RE/N/NEW_REFR_DATA.h`](../native/lib/commonlibf4/include/RE/N/NEW_REFR_DATA.h)

### `RE::NEW_REFR_DATA`

- [ ] `HandlePre3D` — `virtual void (TESObjectREFR *)`

</details>

<details>
<summary><code>RE/N/NavMesh.h</code></summary>

## [`RE/N/NavMesh.h`](../native/lib/commonlibf4/include/RE/N/NavMesh.h)

### `RE::NavMesh`

- [ ] `ProcessBeforeSave` — `virtual bool ()`
- [ ] `Save` — `virtual void ()`
- [ ] `SavesBefore` — `virtual bool (FORM *)`
- [ ] `SavesBefore` — `virtual bool (TESForm *)`

</details>

<details>
<summary><code>RE/N/NiAVObject.h</code></summary>

## [`RE/N/NiAVObject.h`](../native/lib/commonlibf4/include/RE/N/NiAVObject.h)

### `RE::NiAVObject`

- [ ] `AttachProperty` — `virtual void (NiAlphaProperty *)`
- [ ] `CullGeometry` — `void (bool)`
- [ ] `CullNode` — `void (bool)`
- [ ] `GetAppCulled` — `bool () const noexcept`
- [ ] `GetCollisionObject` — `NiPointer<NiCollisionObject> () const noexcept`
- [ ] `GetFlags` — `std::uint64_t () const noexcept`
- [ ] `GetLocalRotate` — `const NiMatrix3 &() const noexcept`
- [ ] `GetLocalScale` — `float () const noexcept`
- [ ] `GetLocalTransform` — `const NiTransform &() const noexcept`
- [ ] `GetLocalTranslate` — `const NiPoint3 &() const noexcept`
- [ ] `GetObjectByName` — `virtual NiAVObject *(const BSFixedString &)`
- [ ] `GetWorldRotate` — `const NiMatrix3 &() const noexcept`
- [ ] `GetWorldScale` — `float () const noexcept`
- [ ] `GetWorldTransform` — `const NiTransform &() const noexcept`
- [ ] `GetWorldTranslate` — `const NiPoint3 &() const noexcept`
- [ ] `OnVisible` — `virtual void (NiCullingProcess &)`
- [ ] `PerformOp` — `virtual void (PerformOpFunc &)`
- [ ] `PostAttachUpdate` — `virtual void ()`
- [ ] `PreAttachUpdate` — `virtual void (NiNode *, NiUpdateData &)`
- [ ] `SetAppCulled` — `virtual void (bool)`
- [ ] `SetDefaultMaterialNeedsUpdateFlag` — `virtual void (bool)`
- [ ] `SetLocalRotate` — `void (const NiMatrix3 &) noexcept`
- [ ] `SetLocalScale` — `void (float) noexcept`
- [ ] `SetLocalTransform` — `void (const NiTransform &) noexcept`
- [ ] `SetLocalTranslate` — `void (const NiPoint3 &) noexcept`
- [ ] `SetMaterialNeedsUpdate` — `virtual void (bool)`
- [ ] `SetSelectiveUpdateFlags` — `virtual void (bool &, bool, bool &)`
- [ ] `SetWorldRotate` — `void (const NiMatrix3 &) noexcept`
- [ ] `SetWorldScale` — `void (float) noexcept`
- [ ] `SetWorldTransform` — `void (const NiTransform &) noexcept`
- [ ] `SetWorldTranslate` — `void (const NiPoint3 &) noexcept`
- [ ] `ShadowCaster` — `bool () const noexcept`
- [ ] `Update` — `void (NiUpdateData &)`
- [ ] `UpdateControllers` — `virtual void (NiUpdateData &)`
- [ ] `UpdateDownwardPass` — `virtual void (NiUpdateData &, std::uint32_t)`
- [ ] `UpdateRigidDownwardPass` — `virtual void (NiUpdateData &, std::uint32_t)`
- [ ] `UpdateSelectedDownwardPass` — `virtual void (NiUpdateData &, std::uint32_t)`
- [ ] `UpdateTransformAndBounds` — `virtual void (NiUpdateData &)`
- [ ] `UpdateTransforms` — `virtual void (NiUpdateData &)`
- [ ] `UpdateWorldBound` — `virtual void ()`
- [ ] `UpdateWorldData` — `virtual void (NiUpdateData *)`

</details>

<details>
<summary><code>RE/N/NiAccumulator.h</code></summary>

## [`RE/N/NiAccumulator.h`](../native/lib/commonlibf4/include/RE/N/NiAccumulator.h)

### `RE::NiAccumulator`

- [ ] `FinishAccumulating` — `virtual void ()`
- [ ] `RegisterObject` — `virtual void (BSGeometry *)`
- [ ] `RegisterObjectArray` — `virtual void (NiVisibleArray *)`
- [ ] `StartAccumulating` — `virtual void (const NiCamera *)`
- [ ] `StartGroupingAlphas` — `virtual void (const NiBound *, bool)`
- [ ] `StopGroupingAlphas` — `virtual void ()`

</details>

<details>
<summary><code>RE/N/NiAlphaProperty.h</code></summary>

## [`RE/N/NiAlphaProperty.h`](../native/lib/commonlibf4/include/RE/N/NiAlphaProperty.h)

### `RE::NiAlphaProperty`

- [ ] `SetAlphaBlending` — `void (bool)`
- [ ] `SetAlphaTesting` — `void (bool)`
- [ ] `SetDestBlendMode` — `void (AlphaFunction)`
- [ ] `SetSrcBlendMode` — `void (AlphaFunction)`
- [ ] `SetTestMode` — `void (TestFunction)`
- [ ] `Type` — `virtual std::int32_t ()`

</details>

<details>
<summary><code>RE/N/NiBinaryExtraData.h</code></summary>

## [`RE/N/NiBinaryExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiBinaryExtraData.h)

### `RE::NiBinaryExtraData`

- [ ] `GetValue` — `void (void **, std::uint32_t *) const`
- [ ] `SetValue` — `void (void *, const std::uint32_t)`

</details>

<details>
<summary><code>RE/N/NiBinaryStream.h</code></summary>

## [`RE/N/NiBinaryStream.h`](../native/lib/commonlibf4/include/RE/N/NiBinaryStream.h)

### `RE::NiBinaryStream`

- [ ] `DoRead` — `virtual std::size_t (void *, std::size_t)`
- [ ] `DoWrite` — `virtual std::size_t (const void *, std::size_t)`
- [ ] `GetBufferInfo` — `virtual void (BufferInfo &)`
- [ ] `GetPosition` — `virtual std::size_t () const`
- [ ] `Seek` — `virtual void (std::ptrdiff_t)`
- [ ] `binary_read` — `std::size_t (void *, std::size_t)`
- [ ] `binary_write` — `std::size_t (const void *, std::size_t)`
- [ ] `get` — `template: bool (CharT &)`
- [ ] `operator bool` — `virtual bool () const`
- [ ] `put` — `template: bool (CharT)`
- [ ] `read` — `template: bool (CharT *, std::size_t)`
- [ ] `write` — `template: bool (const CharT *, std::size_t)`

### `std`

- [ ] `getline` — `template: bool (RE::NiBinaryStream &, std::basic_string<CharT, Traits, Allocator> &)`
- [ ] `getline` — `template: bool (RE::NiBinaryStream &, std::basic_string<CharT, Traits, Allocator> &, CharT)`

</details>

<details>
<summary><code>RE/N/NiBooleanExtraData.h</code></summary>

## [`RE/N/NiBooleanExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiBooleanExtraData.h)

### `RE::NiBooleanExtraData`

- [ ] `GetValue` — `bool () const`
- [ ] `SetValue` — `void (const bool)`

</details>

<details>
<summary><code>RE/N/NiCamera.h</code></summary>

## [`RE/N/NiCamera.h`](../native/lib/commonlibf4/include/RE/N/NiCamera.h)

### `RE::NiCamera`

- [ ] `BoundInFrustum` — `static bool (const NiBound &, NiCamera *)`
- [ ] `CreateClone` — `virtual NiObject *(NiCloningProcess &)`
- [ ] `GetRTTI` — `virtual const NiRTTI *() const`
- [ ] `IsEqual` — `virtual bool (NiObject *)`
- [ ] `LinkObject` — `virtual void (NiStream &)`
- [ ] `LoadBinary` — `virtual void (NiStream &)`
- [ ] `NodeInFrustum` — `bool (NiAVObject *)`
- [ ] `PointInFrustum` — `bool (const NiPoint3 &, float)`
- [ ] `RegisterStreamables` — `virtual bool (NiStream &)`
- [ ] `SaveBinary` — `virtual void (NiStream &)`
- [ ] `UpdateWorldBound` — `virtual void ()`
- [ ] `UpdateWorldData` — `virtual void (NiUpdateData *)`
- [ ] `ViewPointToRay` — `void (float, float, NiPoint3 *, NiPoint3 *)`
- [ ] `WorldPtToScreenPt3` — `bool (const NiPoint3 &, float &, float &, float &, float) const`
- [ ] `WorldPtToScreenPt3` — `static bool (const float (*)[4], const NiRect<float> &, const NiPoint3 &, float &, float &, float &, float)`

</details>

<details>
<summary><code>RE/N/NiCollisionObject.h</code></summary>

## [`RE/N/NiCollisionObject.h`](../native/lib/commonlibf4/include/RE/N/NiCollisionObject.h)

### `RE::NiCollisionObject`

- [ ] `Convert` — `virtual void (std::uint32_t, void *)`
- [ ] `GetSceneGraphObject` — `NiAVObject *() const`
- [ ] `Initialize` — `virtual void (void *)`
- [ ] `SetSceneGraphObject` — `virtual void (NiAVObject *)`
- [ ] `UpdateWorldData` — `virtual void (NiUpdateData &)`

</details>

<details>
<summary><code>RE/N/NiColorExtraData.h</code></summary>

## [`RE/N/NiColorExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiColorExtraData.h)

### `RE::NiColorExtraData`

- [ ] `GetValue` — `const NiColorA &() const`
- [ ] `SetValue` — `void (const NiColor &)`
- [ ] `SetValue` — `void (const NiColorA &)`

</details>

<details>
<summary><code>RE/N/NiControllerManager.h</code></summary>

## [`RE/N/NiControllerManager.h`](../native/lib/commonlibf4/include/RE/N/NiControllerManager.h)

### `RE::NiControllerManager`

- [ ] `GetNiControllerManager` — `static NiControllerManager *(const NiObjectNET *)`
- [ ] `GetSequenceAt` — `NiControllerSequence *(std::uint16_t)`
- [ ] `GetSequenceByName` — `NiControllerSequence *(const BSFixedString &)`
- [ ] `GetSequenceCount` — `std::uint16_t () const noexcept`

</details>

<details>
<summary><code>RE/N/NiControllerSequence.h</code></summary>

## [`RE/N/NiControllerSequence.h`](../native/lib/commonlibf4/include/RE/N/NiControllerSequence.h)

### `RE::NiControllerSequence`

- [ ] `Activate` — `bool (std::uint8_t, bool, float, float, NiControllerSequence *, bool)`

</details>

<details>
<summary><code>RE/N/NiCullingProcess.h</code></summary>

## [`RE/N/NiCullingProcess.h`](../native/lib/commonlibf4/include/RE/N/NiCullingProcess.h)

### `RE::NiCullingProcess`

- [ ] `AppendVirtual` — `virtual void (BSGeometry *)`
- [ ] `GetRTTI` — `virtual const NiRTTI *() const`
- [ ] `IsBhkBlendCollisionObject` — `virtual bhkBlendCollisionObject ()`
- [ ] `IsBhkLimitedHingeConstraint` — `virtual bhkLimitedHingeConstraint ()`
- [ ] `IsBhkNiCollisionObject` — `virtual bhkNiCollisionObject *()`
- [ ] `IsBhkRigidBody` — `virtual bhkRigidBody ()`
- [ ] `IsDynamicTriShape` — `virtual BSDynamicTriShape *()`
- [ ] `IsFadeNode` — `virtual BSFadeNode *()`
- [ ] `IsGeometry` — `virtual BSGeometry *()`
- [ ] `IsLight` — `virtual NiLight *()`
- [ ] `IsLinesGeom` — `virtual BSLines *()`
- [ ] `IsMultiBoundNode` — `virtual BSMultiBoundNode *()`
- [ ] `IsNiGeometry` — `virtual NiGeometry *()`
- [ ] `IsNiTriBasedGeom` — `virtual NiTriBasedGeom *()`
- [ ] `IsNiTriShape` — `virtual NiTriShape *()`
- [ ] `IsNode` — `virtual NiNode *()`
- [ ] `IsNode` — `virtual const NiNode *() const`
- [ ] `IsParticleSystem` — `virtual NiParticleSystem *()`
- [ ] `IsParticlesGeom` — `virtual NiParticles *()`
- [ ] `IsSegmentedTriShape` — `virtual BSSegmentedTriShape *()`
- [ ] `IsSubIndexTriShape` — `virtual BSSubIndexTriShape *()`
- [ ] `IsSwitchNode` — `virtual NiSwitchNode *()`
- [ ] `IsTriShape` — `virtual BSTriShape *()`
- [ ] `IsTriStrips` — `virtual NiTriStrips *()`
- [ ] `IsbhkNPCollisionObject` — `virtual bhkNPCollisionObject ()`
- [ ] `Process` — `virtual void (NiAVObject *)`
- [ ] `Process` — `virtual void (const NiCamera *, NiAVObject *, NiVisibleArray *)`
- [ ] `SetFrustum` — `void (const NiFrustum *)`

</details>

<details>
<summary><code>RE/N/NiExtraData.h</code></summary>

## [`RE/N/NiExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiExtraData.h)

### `RE::NiExtraData`

- [ ] `GetName` — `const BSFixedString &() const`
- [ ] `IsCloneable` — `virtual bool () const`
- [ ] `IsStreamable` — `virtual bool () const`
- [ ] `KeepForExport` — `virtual bool () const`
- [ ] `KeepForExporterOnly` — `virtual bool () const`
- [ ] `SetName` — `void (const BSFixedString &)`

</details>

<details>
<summary><code>RE/N/NiExtraDataContainer.h</code></summary>

## [`RE/N/NiExtraDataContainer.h`](../native/lib/commonlibf4/include/RE/N/NiExtraDataContainer.h)

### `RE::NiExtraDataContainer`

- [ ] `Add` — `void (NiExtraData *)`
- [ ] `FindExtra` — `NiExtraData *(const BSFixedString &) const`
- [ ] `FindExtra` — `template: T *(const BSFixedString &) const`
- [ ] `FindIndex` — `std::int32_t (const BSFixedString &) const`
- [ ] `GetSize` — `std::uint32_t () const`
- [ ] `RemoveExtra` — `bool (const BSFixedString &)`

</details>

<details>
<summary><code>RE/N/NiFloatExtraData.h</code></summary>

## [`RE/N/NiFloatExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiFloatExtraData.h)

### `RE::NiFloatExtraData`

- [ ] `GetValue` — `float () const`
- [ ] `SetValue` — `void (const float)`

</details>

<details>
<summary><code>RE/N/NiIntegerExtraData.h</code></summary>

## [`RE/N/NiIntegerExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiIntegerExtraData.h)

### `RE::NiIntegerExtraData`

- [ ] `GetValue` — `std::int32_t () const`
- [ ] `SetValue` — `void (const std::int32_t)`

</details>

<details>
<summary><code>RE/N/NiMatrix3.h</code></summary>

## [`RE/N/NiMatrix3.h`](../native/lib/commonlibf4/include/RE/N/NiMatrix3.h)

### `RE::NiMatrix3`

- [ ] `FromEulerAnglesXYZ` — `void (const NiPoint3 &)`
- [ ] `FromEulerAnglesXYZ` — `void (float, float, float)`
- [ ] `FromEulerAnglesXZY` — `void (float, float, float)`
- [ ] `FromEulerAnglesYXZ` — `void (float, float, float)`
- [ ] `FromEulerAnglesYZX` — `void (float, float, float)`
- [ ] `FromEulerAnglesZXY` — `void (float, float, float)`
- [ ] `FromEulerAnglesZYX` — `void (float, float, float)`
- [ ] `MakeIdentity` — `void () noexcept`
- [ ] `ToEulerAnglesXYZ` — `bool (NiPoint3 &) const`
- [ ] `ToEulerAnglesXYZ` — `bool (float &, float &, float &) const`
- [ ] `ToEulerAnglesXZY` — `bool (float &, float &, float &) const`
- [ ] `ToEulerAnglesYXZ` — `bool (float &, float &, float &) const`
- [ ] `ToEulerAnglesYZX` — `bool (float &, float &, float &) const`
- [ ] `ToEulerAnglesZXY` — `bool (float &, float &, float &) const`
- [ ] `ToEulerAnglesZYX` — `bool (float &, float &, float &) const`
- [ ] `Transpose` — `NiMatrix3 () const noexcept`
- [ ] `operator!=` — `bool (const NiMatrix3 &) const noexcept`
- [ ] `operator*` — `NiMatrix3 (const NiMatrix3 &) const noexcept`
- [ ] `operator*` — `NiMatrix3 (float) const noexcept`
- [ ] `operator*` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator==` — `bool (const NiMatrix3 &) const noexcept`
- [ ] `operator[]` — `NiPoint4 &(std::size_t) noexcept`
- [ ] `operator[]` — `const NiPoint4 &(std::size_t) const noexcept`

### `formatter<RE::NiMatrix3>`

- [ ] `format` — `template: auto (const RE::NiMatrix3 &, FormatContext &) const`
- [ ] `parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/N/NiMemManager.h</code></summary>

## [`RE/N/NiMemManager.h`](../native/lib/commonlibf4/include/RE/N/NiMemManager.h)

### `RE`

- [ ] `NiFree` — `void (void *)`
- [ ] `NiMalloc` — `void *(std::size_t)`

### `RE::NiTMallocInterface<T>`

- [ ] `allocate` — `static T *(std::size_t)`
- [ ] `deallocate` — `static void (T *)`

### `RE::NiTNewInterface<T>`

- [ ] `allocate` — `static T *(std::size_t)`
- [ ] `deallocate` — `static void (T *)`

</details>

<details>
<summary><code>RE/N/NiNode.h</code></summary>

## [`RE/N/NiNode.h`](../native/lib/commonlibf4/include/RE/N/NiNode.h)

### `RE::NiNode`

- [ ] `AttachChild` — `virtual void (NiAVObject *, bool)`
- [ ] `DetachChild` — `virtual void (NiAVObject *)`
- [ ] `DetachChild` — `virtual void (NiAVObject *, NiPointer<NiAVObject> &)`
- [ ] `DetachChildAt` — `virtual void (std::uint32_t)`
- [ ] `DetachChildAt` — `virtual void (std::uint32_t, NiPointer<NiAVObject> &)`
- [ ] `InsertChildAt` — `virtual void (std::uint32_t, NiAVObject *)`
- [ ] `SetAt` — `virtual void (std::uint32_t, NiAVObject *)`
- [ ] `SetAt` — `virtual void (std::uint32_t, NiAVObject *, NiPointer<NiAVObject> &)`
- [ ] `UpdateUpwardPass` — `virtual void (NiUpdateData &)`

</details>

<details>
<summary><code>RE/N/NiObject.h</code></summary>

## [`RE/N/NiObject.h`](../native/lib/commonlibf4/include/RE/N/NiObject.h)

### `RE::NiObject`

- [ ] `CreateClone` — `virtual NiObject *(NiCloningProcess &)`
- [ ] `GetBlockAllocationSize` — `virtual std::uint32_t () const`
- [ ] `GetGroup` — `virtual NiObjectGroup *() const`
- [ ] `GetRTTI` — `virtual const NiRTTI *() const`
- [ ] `GetStreamableRTTI` — `virtual const NiRTTI *()`
- [ ] `IsBhkBlendCollisionObject` — `virtual bhkBlendCollisionObject *()`
- [ ] `IsBhkLimitedHingeConstraint` — `virtual bhkLimitedHingeConstraint *()`
- [ ] `IsBhkNiCollisionObject` — `virtual bhkNiCollisionObject *()`
- [ ] `IsBhkRigidBody` — `virtual bhkRigidBody *()`
- [ ] `IsDynamicTriShape` — `virtual BSDynamicTriShape *()`
- [ ] `IsEqual` — `virtual bool (NiObject *)`
- [ ] `IsFadeNode` — `virtual BSFadeNode *()`
- [ ] `IsGeometry` — `virtual BSGeometry *()`
- [ ] `IsLight` — `virtual NiLight *()`
- [ ] `IsLinesGeom` — `virtual BSLines *()`
- [ ] `IsMultiBoundNode` — `virtual BSMultiBoundNode *()`
- [ ] `IsNiControllerManager` — `virtual NiControllerManager *()`
- [ ] `IsNiGeometry` — `virtual NiGeometry *()`
- [ ] `IsNiTriBasedGeom` — `virtual NiTriBasedGeom *()`
- [ ] `IsNiTriShape` — `virtual NiTriShape *()`
- [ ] `IsNode` — `virtual NiNode *()`
- [ ] `IsNode` — `virtual const NiNode *() const`
- [ ] `IsParticleSystem` — `virtual NiParticleSystem *()`
- [ ] `IsParticlesGeom` — `virtual NiParticles *()`
- [ ] `IsSegmentedTriShape` — `virtual BSSegmentedTriShape *()`
- [ ] `IsSubIndexTriShape` — `virtual BSSubIndexTriShape *()`
- [ ] `IsSwitchNode` — `virtual NiSwitchNode *()`
- [ ] `IsTriShape` — `virtual BSTriShape *()`
- [ ] `IsTriStrips` — `virtual NiTriStrips *()`
- [ ] `IsbhkNPCollisionObject` — `virtual bhkNPCollisionObject *()`
- [ ] `LinkObject` — `virtual void (NiStream &)`
- [ ] `LoadBinary` — `virtual void (NiStream &)`
- [ ] `PostLinkObject` — `virtual void (NiStream &)`
- [ ] `ProcessClone` — `virtual void (NiCloningProcess &)`
- [ ] `RegisterStreamables` — `virtual bool (NiStream &)`
- [ ] `SaveBinary` — `virtual void (NiStream &)`
- [ ] `SetGroup` — `virtual void (NiObjectGroup *)`
- [ ] `StreamCanSkip` — `virtual bool ()`

</details>

<details>
<summary><code>RE/N/NiObjectNET.h</code></summary>

## [`RE/N/NiObjectNET.h`](../native/lib/commonlibf4/include/RE/N/NiObjectNET.h)

### `RE::NiObjectNET`

- [ ] `AddExtraData` — `bool (NiExtraData *)`
- [ ] `AddExtraData` — `bool (const BSFixedString &, NiExtraData *)`
- [ ] `GetExtraData` — `NiExtraData *(const BSFixedString &) const`
- [ ] `GetExtraData` — `template: T *(const BSFixedString &) const`
- [ ] `GetExtraDataSize` — `std::uint16_t () const`
- [ ] `GetName` — `const BSFixedString &() const`
- [ ] `HasExtraData` — `bool (const BSFixedString &) const`
- [ ] `InsertExtraData` — `bool (NiExtraData *)`
- [ ] `RemoveExtraData` — `bool (const BSFixedString &)`

</details>

<details>
<summary><code>RE/N/NiPoint2.h</code></summary>

## [`RE/N/NiPoint2.h`](../native/lib/commonlibf4/include/RE/N/NiPoint2.h)

### `RE::NiPoint2`

- [ ] `operator!=` — `bool (const NiPoint2 &) const noexcept`
- [ ] `operator*` — `NiPoint2 (const NiPoint2 &) const noexcept`
- [ ] `operator*` — `NiPoint2 (float) const noexcept`
- [ ] `operator*=` — `NiPoint2 &(const NiPoint2 &) noexcept`
- [ ] `operator*=` — `NiPoint2 &(float) noexcept`
- [ ] `operator+` — `NiPoint2 (const NiPoint2 &) const noexcept`
- [ ] `operator+=` — `NiPoint2 &(const NiPoint2 &) noexcept`
- [ ] `operator+=` — `NiPoint2 &(float) noexcept`
- [ ] `operator-` — `NiPoint2 () const noexcept`
- [ ] `operator-` — `NiPoint2 (const NiPoint2 &) const noexcept`
- [ ] `operator-=` — `NiPoint2 &(const NiPoint2 &) noexcept`
- [ ] `operator-=` — `NiPoint2 &(float) noexcept`
- [ ] `operator/` — `NiPoint2 (const NiPoint2 &) const noexcept`
- [ ] `operator/` — `NiPoint2 (float) const noexcept`
- [ ] `operator/=` — `NiPoint2 &(const NiPoint2 &) noexcept`
- [ ] `operator/=` — `NiPoint2 &(float) noexcept`
- [ ] `operator<` — `bool (const NiPoint2 &) const noexcept`
- [ ] `operator==` — `bool (const NiPoint2 &) const noexcept`
- [ ] `operator>` — `bool (const NiPoint2 &) const noexcept`
- [ ] `operator[]` — `const float &(std::size_t) const noexcept`
- [ ] `operator[]` — `float &(std::size_t) noexcept`

### `formatter<RE::NiPoint2>`

- [ ] `format` — `template: auto (const RE::NiPoint2 &, FormatContext &) const`
- [ ] `parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/N/NiPoint3.h</code></summary>

## [`RE/N/NiPoint3.h`](../native/lib/commonlibf4/include/RE/N/NiPoint3.h)

### `RE::NiPoint3`

- [ ] `Cross` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `Dot` — `float (const NiPoint3 &) const noexcept`
- [ ] `GetDistance` — `float (const NiPoint3 &) const noexcept`
- [ ] `GetSquaredDistance` — `float (const NiPoint3 &) const noexcept`
- [ ] `GetZAngleFromVector` — `float () const`
- [ ] `Length` — `float () const noexcept`
- [ ] `SqrLength` — `float () const noexcept`
- [ ] `UnitCross` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `Unitize` — `float () noexcept`
- [ ] `operator!=` — `bool (const NiPoint3 &) const noexcept`
- [ ] `operator*` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator*` — `NiPoint3 (float) const noexcept`
- [ ] `operator*=` — `NiPoint3 &(const NiPoint3 &) noexcept`
- [ ] `operator*=` — `NiPoint3 &(float) noexcept`
- [ ] `operator+` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator+=` — `NiPoint3 &(const NiPoint3 &) noexcept`
- [ ] `operator+=` — `NiPoint3 &(float) noexcept`
- [ ] `operator-` — `NiPoint3 () const noexcept`
- [ ] `operator-` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator-=` — `NiPoint3 &(const NiPoint3 &) noexcept`
- [ ] `operator-=` — `NiPoint3 &(float) noexcept`
- [ ] `operator/` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator/` — `NiPoint3 (float) const noexcept`
- [ ] `operator/=` — `NiPoint3 &(const NiPoint3 &) noexcept`
- [ ] `operator/=` — `NiPoint3 &(float) noexcept`
- [ ] `operator<` — `bool (const NiPoint3 &) const noexcept`
- [ ] `operator==` — `bool (const NiPoint3 &) const noexcept`
- [ ] `operator>` — `bool (const NiPoint3 &) const noexcept`
- [ ] `operator[]` — `const float &(std::size_t) const noexcept`
- [ ] `operator[]` — `float &(std::size_t) noexcept`

### `formatter<RE::NiPoint3>`

- [ ] `format` — `template: auto (const RE::NiPoint3 &, FormatContext &) const`
- [ ] `parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/N/NiPoint4.h</code></summary>

## [`RE/N/NiPoint4.h`](../native/lib/commonlibf4/include/RE/N/NiPoint4.h)

### `RE::NiPoint4`

- [ ] `operator!=` — `bool (const NiPoint4 &) const noexcept`
- [ ] `operator*` — `NiPoint4 (const NiPoint4 &) const noexcept`
- [ ] `operator*` — `NiPoint4 (float) const noexcept`
- [ ] `operator*=` — `NiPoint4 &(const NiPoint4 &) noexcept`
- [ ] `operator*=` — `NiPoint4 &(float) noexcept`
- [ ] `operator+` — `NiPoint4 (const NiPoint4 &) const noexcept`
- [ ] `operator+=` — `NiPoint4 &(const NiPoint4 &) noexcept`
- [ ] `operator+=` — `NiPoint4 &(float) noexcept`
- [ ] `operator-` — `NiPoint4 () const noexcept`
- [ ] `operator-` — `NiPoint4 (const NiPoint4 &) const noexcept`
- [ ] `operator-=` — `NiPoint4 &(const NiPoint4 &) noexcept`
- [ ] `operator-=` — `NiPoint4 &(float) noexcept`
- [ ] `operator/` — `NiPoint4 (const NiPoint4 &) const noexcept`
- [ ] `operator/` — `NiPoint4 (float) const noexcept`
- [ ] `operator/=` — `NiPoint4 &(const NiPoint4 &) noexcept`
- [ ] `operator/=` — `NiPoint4 &(float) noexcept`
- [ ] `operator<` — `bool (const NiPoint4 &) const noexcept`
- [ ] `operator==` — `bool (const NiPoint4 &) const noexcept`
- [ ] `operator>` — `bool (const NiPoint4 &) const noexcept`
- [ ] `operator[]` — `const float &(std::size_t) const noexcept`
- [ ] `operator[]` — `float &(std::size_t) noexcept`

### `formatter<RE::NiPoint4>`

- [ ] `format` — `template: auto (const RE::NiPoint4 &, FormatContext &) const`
- [ ] `parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/N/NiPointer.h</code></summary>

## [`RE/N/NiPointer.h`](../native/lib/commonlibf4/include/RE/N/NiPointer.h)

### `RE`

- [ ] `make_nismart` — `template: NiPointer<T> (Args &&...)`
- [ ] `operator<=>` — `template: std::strong_ordering (const NiPointer<T> &, const NiPointer<U> &) noexcept`
- [ ] `operator<=>` — `template: std::strong_ordering (const NiPointer<T> &, std::nullptr_t) noexcept`
- [ ] `operator==` — `template: bool (const NiPointer<T> &, const NiPointer<U> &) noexcept`
- [ ] `operator==` — `template: bool (const NiPointer<T> &, std::nullptr_t) noexcept`

### `RE::BSCRC32<NiPointer<T>>`

- [ ] `operator()` — `std::uint32_t (const NiPointer<T> &) const noexcept`

### `RE::NiPointer<T>`

- [ ] `NiPointer<T>` — `template: void (NiPointer<Y> &&) noexcept`
- [ ] `NiPointer<T>` — `template: void (Y *)`
- [ ] `NiPointer<T>` — `template: void (const NiPointer<Y> &)`
- [ ] `get` — `element_type *() const noexcept`
- [ ] `operator bool` — `bool () const noexcept`
- [ ] `operator*` — `element_type &() const noexcept`
- [ ] `operator->` — `element_type *() const noexcept`
- [ ] `operator=` — `NiPointer<T> &(NiPointer<T> &&) noexcept`
- [ ] `operator=` — `NiPointer<T> &(const NiPointer<T> &)`
- [ ] `operator=` — `template: NiPointer<T> &(NiPointer<Y> &&) noexcept`
- [ ] `operator=` — `template: NiPointer<T> &(const NiPointer<Y> &)`
- [ ] `reset` — `template: void (Y *)`
- [ ] `reset` — `void ()`

</details>

<details>
<summary><code>RE/N/NiProperty.h</code></summary>

## [`RE/N/NiProperty.h`](../native/lib/commonlibf4/include/RE/N/NiProperty.h)

### `RE::NiProperty`

- [ ] `Type` — `virtual std::int32_t ()`
- [ ] `Update` — `virtual void (NiUpdateData &)`

</details>

<details>
<summary><code>RE/N/NiRTTI.h</code></summary>

## [`RE/N/NiRTTI.h`](../native/lib/commonlibf4/include/RE/N/NiRTTI.h)

### Global namespace

- [ ] `netimmerse_cast` — `template: To (const From *)`

### `RE::NiRTTI`

- [ ] `GetBaseRTTI` — `const NiRTTI *() const noexcept`
- [ ] `GetName` — `const char *() const noexcept`
- [ ] `IsKindOf` — `bool (const NiRTTI *) const noexcept`

</details>

<details>
<summary><code>RE/N/NiRefObject.h</code></summary>

## [`RE/N/NiRefObject.h`](../native/lib/commonlibf4/include/RE/N/NiRefObject.h)

### `RE::NiRefObject`

- [ ] `DecRefCount` — `std::uint32_t ()`
- [ ] `DeleteThis` — `virtual void ()`
- [ ] `IncRefCount` — `std::uint32_t ()`

</details>

<details>
<summary><code>RE/N/NiShadeProperty.h</code></summary>

## [`RE/N/NiShadeProperty.h`](../native/lib/commonlibf4/include/RE/N/NiShadeProperty.h)

### `RE::NiShadeProperty`

- [ ] `SetupGeometry` — `virtual bool (BSGeometry *)`

</details>

<details>
<summary><code>RE/N/NiStream.h</code></summary>

## [`RE/N/NiStream.h`](../native/lib/commonlibf4/include/RE/N/NiStream.h)

### `RE::NiStream`

- [ ] `ChangeObject` — `void (NiObject *)`
- [ ] `GetFileName` — `std::string_view () const`
- [ ] `GetLinkIDFromObject` — `std::uint32_t (const NiObject *) const`
- [ ] `Load` — `bool (NiBinaryStream *)`
- [ ] `Load` — `bool (char *, std::uint64_t)`
- [ ] `Load` — `bool (const char *)`
- [ ] `LoadHeader` — `bool ()`
- [ ] `LoadObject` — `bool ()`
- [ ] `LoadObjectSizeTable` — `bool ()`
- [ ] `LoadStream` — `bool ()`
- [ ] `LoadTopLevelObjects` — `void ()`
- [ ] `PreSaveObjectSizeTable` — `std::uint64_t ()`
- [ ] `RegisterFixedString` — `bool (const BSFixedString &)`
- [ ] `RegisterObjects` — `void ()`
- [ ] `RegisterSaveObject` — `bool (NiObject *)`
- [ ] `Save` — `bool (NiBinaryStream *)`
- [ ] `Save` — `bool (char *&, std::uint64_t &)`
- [ ] `Save` — `bool (const char *)`
- [ ] `SaveHeader` — `void ()`
- [ ] `SaveLinkID` — `void (const NiObject *)`
- [ ] `SaveObjectSizeTable` — `bool (std::uint64_t)`
- [ ] `SaveStream` — `bool ()`
- [ ] `SaveTopLevelObjects` — `void ()`

</details>

<details>
<summary><code>RE/N/NiStringExtraData.h</code></summary>

## [`RE/N/NiStringExtraData.h`](../native/lib/commonlibf4/include/RE/N/NiStringExtraData.h)

### `RE::NiStringExtraData`

- [ ] `GetValue` — `const BSFixedString &() const`
- [ ] `SetValue` — `void (const BSFixedString &)`

</details>

<details>
<summary><code>RE/N/NiTArray.h</code></summary>

## [`RE/N/NiTArray.h`](../native/lib/commonlibf4/include/RE/N/NiTArray.h)

### `RE::NiTArray<T, Allocator>`

- [ ] `begin` — `const_iterator () const noexcept`
- [ ] `begin` — `iterator () noexcept`
- [ ] `capacity` — `size_type () const noexcept`
- [ ] `cbegin` — `const_iterator () const noexcept`
- [ ] `cend` — `const_iterator () const noexcept`
- [ ] `data` — `const_pointer () const noexcept`
- [ ] `empty` — `bool () const noexcept`
- [ ] `end` — `const_iterator () const noexcept`
- [ ] `end` — `iterator () noexcept`
- [ ] `operator[]` — `const_reference (size_type) const noexcept`
- [ ] `operator[]` — `reference (size_type) noexcept`
- [ ] `size` — `size_type () const noexcept`

### `RE::NiTArray<T, Allocator>::iterator_base<U>`

- [ ] `iterator_base<U>` — `template: void (const iterator_base<V> &)`
- [ ] `operator!=` — `template: bool (const iterator_base<V> &) const noexcept`
- [ ] `operator*` — `reference () const noexcept`
- [ ] `operator++` — `iterator_base<U> &() noexcept`
- [ ] `operator++` — `iterator_base<U> (int) noexcept`
- [ ] `operator--` — `iterator_base<U> &() noexcept`
- [ ] `operator--` — `iterator_base<U> (int) noexcept`
- [ ] `operator->` — `pointer () const noexcept`
- [ ] `operator=` — `iterator_base<U> &(const volatile iterator_base<U> &)`
- [ ] `operator=` — `template: iterator_base<U> &(const iterator_base<V> &)`
- [ ] `operator==` — `template: bool (const iterator_base<V> &) const noexcept`

</details>

<details>
<summary><code>RE/N/NiTexture.h</code></summary>

## [`RE/N/NiTexture.h`](../native/lib/commonlibf4/include/RE/N/NiTexture.h)

### `RE::NiTexture`

- [ ] `GetName` — `std::string_view () const`
- [ ] `IsBSTextureArray` — `virtual BSTextureArray::Texture *()`
- [ ] `SetAllowDegrade` — `static void (bool)`

</details>

<details>
<summary><code>RE/N/NiTimeController.h</code></summary>

## [`RE/N/NiTimeController.h`](../native/lib/commonlibf4/include/RE/N/NiTimeController.h)

### `RE::NiTimeController`

- [ ] `ComputeScaledTime` — `virtual float (float)`
- [ ] `IsStreamable` — `virtual bool () const`
- [ ] `IsTransformController` — `virtual bool () const`
- [ ] `IsVertexController` — `virtual bool () const`
- [ ] `OnPreDisplay` — `virtual void ()`
- [ ] `SetTarget` — `virtual void (NiObjectNET *)`
- [ ] `Start` — `virtual void ()`
- [ ] `Start` — `virtual void (float)`
- [ ] `Stop` — `virtual void ()`
- [ ] `Update` — `virtual void (NiUpdateData &)`

</details>

<details>
<summary><code>RE/N/NiTransform.h</code></summary>

## [`RE/N/NiTransform.h`](../native/lib/commonlibf4/include/RE/N/NiTransform.h)

### `RE::NiTransform`

- [ ] `Invert` — `NiTransform () const noexcept`
- [ ] `MakeIdentity` — `NiTransform &() noexcept`
- [ ] `MakeInvert` — `NiTransform &() noexcept`
- [ ] `operator!=` — `bool (const NiTransform &) const noexcept`
- [ ] `operator*` — `NiPoint3 (const NiPoint3 &) const noexcept`
- [ ] `operator*` — `NiTransform (const NiTransform &) const noexcept`
- [ ] `operator==` — `bool (const NiTransform &) const noexcept`

### `formatter<RE::NiTransform>`

- [ ] `format` — `template: auto (const RE::NiTransform &, FormatContext &) const`
- [ ] `parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/N/nsHUDNotifications.h</code></summary>

## [`RE/N/nsHUDNotifications.h`](../native/lib/commonlibf4/include/RE/N/nsHUDNotifications.h)

### `RE::nsHUDNotifications`

- [ ] `IsLocationDiscoveredNotification` — `bool (const BSFixedString *)`
- [ ] `IsObjectiveNotification` — `bool (const BSFixedString *)`
- [ ] `IsQuestNotification` — `bool (const BSFixedString *)`

</details>

<details>
<summary><code>RE/N/nsStatsMenuUtils.h</code></summary>

## [`RE/N/nsStatsMenuUtils.h`](../native/lib/commonlibf4/include/RE/N/nsStatsMenuUtils.h)

### `RE::nsStatsMenuUtils`

- [ ] `GetEffectDisplayInfo` — `void (MagicItem *, EffectItem *, float &, float &)`

</details>

<details>
<summary><code>RE/P/PerkPointIncreaseEvent.h</code></summary>

## [`RE/P/PerkPointIncreaseEvent.h`](../native/lib/commonlibf4/include/RE/P/PerkPointIncreaseEvent.h)

### `RE::PerkPointIncreaseEvent`

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/P/PerkUtilities.h</code></summary>

## [`RE/P/PerkUtilities.h`](../native/lib/commonlibf4/include/RE/P/PerkUtilities.h)

### `RE::PerkUtilities`

- [ ] `RemoveGrenadeTrajectory` — `void ()`

</details>

<details>
<summary><code>RE/P/PipboyCommand.h</code></summary>

## [`RE/P/PipboyCommand.h`](../native/lib/commonlibf4/include/RE/P/PipboyCommand.h)

### `RE::PipboyCommand`

- [ ] `DoExecute` — `virtual const PipboyCommandResult *()`
- [ ] `DoValidate` — `virtual const PipboyCommandResult *()`
- [ ] `Init` — `virtual void (Json::Value *)`

</details>

<details>
<summary><code>RE/P/PipboyCommandResult.h</code></summary>

## [`RE/P/PipboyCommandResult.h`](../native/lib/commonlibf4/include/RE/P/PipboyCommandResult.h)

### `RE::PipboyCommandResult`

- [ ] `Serialize` — `virtual void (Json::Value *)`

</details>

<details>
<summary><code>RE/P/PipboyDataGroup.h</code></summary>

## [`RE/P/PipboyDataGroup.h`](../native/lib/commonlibf4/include/RE/P/PipboyDataGroup.h)

### `RE::PipboyDataGroup`

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `LockDataGroup` — `void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PipboyValueChangedEvent &, BSTEventSource<PipboyValueChangedEvent> *)`
- [ ] `UnlockDataGroup` — `void ()`

</details>

<details>
<summary><code>RE/P/PipboyDataManager.h</code></summary>

## [`RE/P/PipboyDataManager.h`](../native/lib/commonlibf4/include/RE/P/PipboyDataManager.h)

### `RE::PipboyDataManager`

- [ ] `GetSingleton` — `static PipboyDataManager *()`

</details>

<details>
<summary><code>RE/P/PipboyHolotapeMenu.h</code></summary>

## [`RE/P/PipboyHolotapeMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyHolotapeMenu.h)

### `RE::PipboyHolotapeMenu`

- [ ] `ProcessCancel` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyInventoryData.h</code></summary>

## [`RE/P/PipboyInventoryData.h`](../native/lib/commonlibf4/include/RE/P/PipboyInventoryData.h)

### `RE::PipboyInventoryData`

- [ ] `AddItemCardInfoEntry` — `void (const BSFixedStringCS *, float, PipboyArray *)`
- [ ] `BaseAddItemCardInfoEntry` — `PipboyObject *(const BSFixedStringCS *, PipboyArray *)`
- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `PopulateItemCardInfo` — `void (const BGSInventoryItem *, const BGSInventoryItem::Stack *, PipboyObject *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorEquipManagerEvent::Event &, BSTEventSource<ActorEquipManagerEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryItemEvent::Event &, BSTEventSource<BGSInventoryItemEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryListEvent::Event &, BSTEventSource<BGSInventoryListEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const FavoriteMgr_Events::ComponentFavoriteEvent &, BSTEventSource<FavoriteMgr_Events::ComponentFavoriteEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const HolotapeStateChanged::Event &, BSTEventSource<HolotapeStateChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const InventoryInterface::FavoriteChangedEvent &, BSTEventSource<InventoryInterface::FavoriteChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PerkValueEvents::PerkEntryUpdatedEvent &, BSTEventSource<PerkValueEvents::PerkEntryUpdatedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PerkValueEvents::PerkValueChangedEvent &, BSTEventSource<PerkValueEvents::PerkValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PipboyValueChangedEvent &, BSTEventSource<PipboyValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerDifficultySettingChanged::Event &, BSTEventSource<PlayerDifficultySettingChanged::Event> *)`
- [ ] `QueueItemCardRepopulate` — `void (ENUM_FORM_ID)`
- [ ] `RepopulateItemCardOnSection` — `void (ENUM_FORM_ID)`

</details>

<details>
<summary><code>RE/P/PipboyInventoryMenu.h</code></summary>

## [`RE/P/PipboyInventoryMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyInventoryMenu.h)

### `RE::PipboyInventoryMenu`

- [ ] `SetQuickkey` — `void (int, int)`
- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyInventoryUtils.h</code></summary>

## [`RE/P/PipboyInventoryUtils.h`](../native/lib/commonlibf4/include/RE/P/PipboyInventoryUtils.h)

### `RE::PipboyInventoryUtils`

- [ ] `DoSlotsOverlap` — `bool (const TESObjectARMO *, const TESObjectARMO *)`
- [ ] `FillDamageTypeInfo` — `void (const BGSInventoryItem &, const BGSInventoryItem::Stack *, BSScrapArray<BSTTuple<std::uint32_t, float>> &)`
- [ ] `FillResistTypeInfo` — `void (const BGSInventoryItem &, const BGSInventoryItem::Stack *, BSScrapArray<BSTTuple<std::uint32_t, float>> &, float)`

</details>

<details>
<summary><code>RE/P/PipboyLightEvent.h</code></summary>

## [`RE/P/PipboyLightEvent.h`](../native/lib/commonlibf4/include/RE/P/PipboyLightEvent.h)

### `RE::PipboyLightEvent`

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/P/PipboyLogData.h</code></summary>

## [`RE/P/PipboyLogData.h`](../native/lib/commonlibf4/include/RE/P/PipboyLogData.h)

### `RE::PipboyLogData`

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESTrackedStatsEvent &, BSTEventSource<TESTrackedStatsEvent> *)`

</details>

<details>
<summary><code>RE/P/PipboyLogMenu.h</code></summary>

## [`RE/P/PipboyLogMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyLogMenu.h)

### `RE::PipboyLogMenu`

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyManager.h</code></summary>

## [`RE/P/PipboyManager.h`](../native/lib/commonlibf4/include/RE/P/PipboyManager.h)

### `RE::PipboyManager`

- [ ] `AddMenuToPipboy` — `void (IMenu &, const NiRect<float> &, const NiRect<float> &)`
- [ ] `ClosedownPipboy` — `void ()`
- [ ] `EnablePipboyShader` — `void ()`
- [ ] `GetSingleton` — `static PipboyManager *()`
- [ ] `InitPipboy` — `void ()`
- [ ] `LowerPipboy` — `void (LOWER_REASON)`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnMouseMoveEvent` — `virtual void (const MouseMoveEvent *)`
- [ ] `OnPipboyCloseAnim` — `void ()`
- [ ] `OnPipboyCloseAnimFailed` — `void ()`
- [ ] `OnPipboyClosed` — `void ()`
- [ ] `OnPipboyOpenAnim` — `void ()`
- [ ] `OnPipboyOpenAnimFailed` — `void ()`
- [ ] `OnPipboyOpened` — `void ()`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `PlayItemAnimOnClose` — `void ()`
- [ ] `PlayPipboyCloseAnim` — `void (bool)`
- [ ] `PlayPipboyGenericOpenAnim` — `void (const BSFixedString &, const BSFixedString &, bool)`
- [ ] `PlayPipboyLoadHolotapeAnim` — `void (BGSNote *, bool)`
- [ ] `PlayPipboyOpenAnim` — `void (const BSFixedString &)`
- [ ] `PlayPipboyOpenTerminalAnim` — `void (BGSTerminal *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BSAnimationGraphEvent &, BSTEventSource<BSAnimationGraphEvent> *)`
- [ ] `ProcessLoweringReason` — `void ()`
- [ ] `QPipboyActive` — `bool ()`
- [ ] `RaisePipboy` — `void ()`
- [ ] `RefreshPipboyRenderSurface` — `void ()`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `StartAnimationGraphListening` — `void ()`
- [ ] `StopAnimationGraphListening` — `void ()`
- [ ] `UpdateCursorConstraint` — `void (bool)`

</details>

<details>
<summary><code>RE/P/PipboyMapData.h</code></summary>

## [`RE/P/PipboyMapData.h`](../native/lib/commonlibf4/include/RE/P/PipboyMapData.h)

### `RE::PipboyMapData`

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `GetTravelLocationRefr` — `ObjectRefHandle (ObjectRefHandle *, std::uint32_t)`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSActorCellEvent &, BSTEventSource<BGSActorCellEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const CustomMarkerUpdate::Event &, BSTEventSource<CustomMarkerUpdate::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const LocalMapCameraUpdate::Event &, BSTEventSource<LocalMapCameraUpdate::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const LocationMarkerArrayUpdate::Event &, BSTEventSource<LocationMarkerArrayUpdate::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerCharacterQuestEvent::Event &, BSTEventSource<PlayerCharacterQuestEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerUpdateEvent &, BSTEventSource<PlayerUpdateEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESLocationClearedEvent &, BSTEventSource<TESLocationClearedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESQuestEvent::Event &, BSTEventSource<TESQuestEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TravelMarkerStateChange::Event &, BSTEventSource<TravelMarkerStateChange::Event> *)`

</details>

<details>
<summary><code>RE/P/PipboyMapMenu.h</code></summary>

## [`RE/P/PipboyMapMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyMapMenu.h)

### `RE::PipboyMapMenu`

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyMenu.h</code></summary>

## [`RE/P/PipboyMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyMenu.h)

### `RE::PipboyMenu`

- [ ] `RefreshMapMarkers` — `void (std::uint32_t)`

</details>

<details>
<summary><code>RE/P/PipboyObject.h</code></summary>

## [`RE/P/PipboyObject.h`](../native/lib/commonlibf4/include/RE/P/PipboyObject.h)

### `RE::PipboyObject`

- [ ] `AddMember` — `void (const BSFixedString *, PipboyValue *)`
- [ ] `CleanDirtyToGame` — `virtual void ()`
- [ ] `GetMember` — `template: T (const BSFixedString &)`
- [ ] `GetType` — `virtual SERIALIZATION_DATA_TYPE ()`
- [ ] `Serialize` — `virtual void (Json::Value *)`
- [ ] `SerializeChanges` — `virtual void (BSBinarySerializer &, bool)`

</details>

<details>
<summary><code>RE/P/PipboyPerksData.h</code></summary>

## [`RE/P/PipboyPerksData.h`](../native/lib/commonlibf4/include/RE/P/PipboyPerksData.h)

### `RE::PipboyPerksData`

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PerkValueEvents::PerkValueChangedEvent &, BSTEventSource<PerkValueEvents::PerkValueChangedEvent> *)`

</details>

<details>
<summary><code>RE/P/PipboyPerksMenu.h</code></summary>

## [`RE/P/PipboyPerksMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyPerksMenu.h)

### `RE::PipboyPerksMenu`

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyPlayerInfoData.h</code></summary>

## [`RE/P/PipboyPlayerInfoData.h`](../native/lib/commonlibf4/include/RE/P/PipboyPlayerInfoData.h)

### `RE::PipboyPlayerInfoData`

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorEquipManagerEvent::Event &, BSTEventSource<ActorEquipManagerEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryItemEvent::Event &, BSTEventSource<BGSInventoryItemEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryListEvent::Event &, BSTEventSource<BGSInventoryListEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const HourPassed::Event &, BSTEventSource<HourPassed::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const LevelIncrease::Event &, BSTEventSource<LevelIncrease::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PerkPointIncreaseEvent &, BSTEventSource<PerkPointIncreaseEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PerkValueEvents::PerkEntryUpdatedEvent &, BSTEventSource<PerkValueEvents::PerkEntryUpdatedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerActiveEffectChanged::Event &, BSTEventSource<PlayerActiveEffectChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerCharacterQuestEvent::Event &, BSTEventSource<PlayerCharacterQuestEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerDifficultySettingChanged::Event &, BSTEventSource<PlayerDifficultySettingChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerUpdateEvent &, BSTEventSource<PlayerUpdateEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const SPECIALMenuEvent::NameChangedEvent &, BSTEventSource<SPECIALMenuEvent::NameChangedEvent> *)`
- [ ] `UpdateCarryWeightData` — `void ()`

</details>

<details>
<summary><code>RE/P/PipboyPlayerInfoMenu.h</code></summary>

## [`RE/P/PipboyPlayerInfoMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyPlayerInfoMenu.h)

### `RE::PipboyPlayerInfoMenu`

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyPrimitiveValue.h</code></summary>

## [`RE/P/PipboyPrimitiveValue.h`](../native/lib/commonlibf4/include/RE/P/PipboyPrimitiveValue.h)

### `RE::PipboyPrimitiveValue<bool>`

- [ ] `CleanDirtyToGame` — `virtual void ()`
- [ ] `GetType` — `virtual SERIALIZATION_DATA_TYPE ()`
- [ ] `Serialize` — `virtual void (Json::Value *)`
- [ ] `SerializeChanges` — `virtual void (BSBinarySerializer &, bool)`
- [ ] `ctor` — `void (bool, PipboyValue *)`
- [ ] `operator bool` — `bool () const`

### `RE::PipboyPrimitiveValue<std::uint32_t>`

- [ ] `CleanDirtyToGame` — `virtual void ()`
- [ ] `GetType` — `virtual SERIALIZATION_DATA_TYPE ()`
- [ ] `Serialize` — `virtual void (Json::Value *)`
- [ ] `SerializeChanges` — `virtual void (BSBinarySerializer &, bool)`
- [ ] `ctor` — `void (std::uint32_t, PipboyValue *)`
- [ ] `operator unsigned int` — `std::uint32_t () const`

</details>

<details>
<summary><code>RE/P/PipboyQuestData.h</code></summary>

## [`RE/P/PipboyQuestData.h`](../native/lib/commonlibf4/include/RE/P/PipboyQuestData.h)

### `RE::PipboyQuestData`

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerCharacterQuestEvent::Event &, BSTEventSource<PlayerCharacterQuestEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESQuestEvent::Event &, BSTEventSource<TESQuestEvent::Event> *)`

</details>

<details>
<summary><code>RE/P/PipboyQuestMenu.h</code></summary>

## [`RE/P/PipboyQuestMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyQuestMenu.h)

### `RE::PipboyQuestMenu`

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyRadioData.h</code></summary>

## [`RE/P/PipboyRadioData.h`](../native/lib/commonlibf4/include/RE/P/PipboyRadioData.h)

### `RE::PipboyRadioData`

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const RadioManager::PipboyFrequencyDetectionEvent &, BSTEventSource<RadioManager::PipboyFrequencyDetectionEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const RadioManager::PipboyRadioTuningEvent &, BSTEventSource<RadioManager::PipboyRadioTuningEvent> *)`

</details>

<details>
<summary><code>RE/P/PipboyRadioMenu.h</code></summary>

## [`RE/P/PipboyRadioMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyRadioMenu.h)

### `RE::PipboyRadioMenu`

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboySpecialData.h</code></summary>

## [`RE/P/PipboySpecialData.h`](../native/lib/commonlibf4/include/RE/P/PipboySpecialData.h)

### `RE::PipboySpecialData`

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`

</details>

<details>
<summary><code>RE/P/PipboySpecialMenu.h</code></summary>

## [`RE/P/PipboySpecialMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboySpecialMenu.h)

### `RE::PipboySpecialMenu`

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyStatsData.h</code></summary>

## [`RE/P/PipboyStatsData.h`](../native/lib/commonlibf4/include/RE/P/PipboyStatsData.h)

### `RE::PipboyStatsData`

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorItemEquipped::Event &, BSTEventSource<ActorItemEquipped::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryItemEvent::Event &, BSTEventSource<BGSInventoryItemEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryListEvent::Event &, BSTEventSource<BGSInventoryListEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ConditionBoyEvent &, BSTEventSource<ConditionBoyEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerActiveEffectChanged::Event &, BSTEventSource<PlayerActiveEffectChanged::Event> *)`

</details>

<details>
<summary><code>RE/P/PipboyStatsMenu.h</code></summary>

## [`RE/P/PipboyStatsMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyStatsMenu.h)

### `RE::PipboyStatsMenu`

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyStatusData.h</code></summary>

## [`RE/P/PipboyStatusData.h`](../native/lib/commonlibf4/include/RE/P/PipboyStatusData.h)

### `RE::PipboyStatusData`

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BGSInventoryListEvent::Event &, BSTEventSource<BGSInventoryListEvent::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const LoadingStatusChanged::Event &, BSTEventSource<LoadingStatusChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const MenuOpenCloseEvent &, BSTEventSource<MenuOpenCloseEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerInDialogueChanged::Event &, BSTEventSource<PlayerInDialogueChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PlayerLifeStateChanged::Event &, BSTEventSource<PlayerLifeStateChanged::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const UserEventEnabledEvent &, BSTEventSource<UserEventEnabledEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const VATSEvents::ModeChange &, BSTEventSource<VATSEvents::ModeChange> *)`

</details>

<details>
<summary><code>RE/P/PipboySubMenu.h</code></summary>

## [`RE/P/PipboySubMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboySubMenu.h)

### `RE::PipboySubMenu`

- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PipboyValueChangedEvent &, BSTEventSource<PipboyValueChangedEvent> *)`
- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PipboyValue.h</code></summary>

## [`RE/P/PipboyValue.h`](../native/lib/commonlibf4/include/RE/P/PipboyValue.h)

### `RE::PipboyValue`

- [ ] `CleanDirtyToGame` — `virtual void ()`
- [ ] `GetType` — `virtual SERIALIZATION_DATA_TYPE ()`
- [ ] `Serialize` — `virtual void (Json::Value *)`
- [ ] `SerializeChanges` — `virtual void (BSBinarySerializer &, bool)`
- [ ] `ctor` — `void (PipboyValue *)`

</details>

<details>
<summary><code>RE/P/PipboyWorkshopData.h</code></summary>

## [`RE/P/PipboyWorkshopData.h`](../native/lib/commonlibf4/include/RE/P/PipboyWorkshopData.h)

### `RE::PipboyWorkshopData`

- [ ] `DoClearData` — `virtual void ()`
- [ ] `DoClearSink` — `virtual void ()`
- [ ] `Populate` — `virtual void (bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ActorValueEvents::ActorValueChangedEvent &, BSTEventSource<ActorValueEvents::ActorValueChangedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const Workshop::WorkshopModeEvent &, BSTEventSource<Workshop::WorkshopModeEvent> *)`

</details>

<details>
<summary><code>RE/P/PipboyWorkshopMenu.h</code></summary>

## [`RE/P/PipboyWorkshopMenu.h`](../native/lib/commonlibf4/include/RE/P/PipboyWorkshopMenu.h)

### `RE::PipboyWorkshopMenu`

- [ ] `UpdateData` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PlayerCamera.h</code></summary>

## [`RE/P/PlayerCamera.h`](../native/lib/commonlibf4/include/RE/P/PlayerCamera.h)

### `RE::PlayerCamera`

- [ ] `GetCameraCurrentState` — `BSTSmartPointer<TESCameraState> () const`
- [ ] `GetCameraPosition` — `bool (NiPoint3 &, bool) const`
- [ ] `GetSingleton` — `static PlayerCamera *()`
- [ ] `GetState` — `BSTSmartPointer<TESCameraState> (CameraState) const`
- [ ] `GetState` — `template: BSTSmartPointer<T> () const`
- [ ] `PopState` — `TESCameraState *()`
- [ ] `PushState` — `TESCameraState *(CameraState)`
- [ ] `QCameraEquals` — `bool (CameraState) const`
- [ ] `SetState` — `void (TESCameraState *)`
- [ ] `StartFurnitureMode` — `void (TESObjectREFR *)`
- [ ] `StartPipboyMode` — `void (bool)`
- [ ] `StopPipboyMode` — `void ()`
- [ ] `ToggleFreeCameraMode` — `void (bool)`

</details>

<details>
<summary><code>RE/P/PlayerCharacter.h</code></summary>

## [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)

### `RE`

- [ ] `IsPlayerInDialogue` — `bool ()`

### `RE::PlayerCharacter`

- [ ] `ClearAllCrimeGold` — `virtual void (TESFaction *)`
- [ ] `ClearPrison` — `void ()`
- [ ] `EnableRadio` — `void (bool)`
- [ ] `GetDifficultyLevel` — `DifficultyLevel ()`
- [ ] `GetNonViolentCrimeGoldValue` — `virtual std::uint32_t (const TESFaction *)`
- [ ] `GetPlayerHandle` — `static ActorHandle ()`
- [ ] `GetSingleton` — `static PlayerCharacter *()`
- [ ] `GetViolentCrimeGoldValue` — `virtual std::uint32_t (const TESFaction *)`
- [ ] `HandlePositionPlayerRequest` — `bool ()`
- [ ] `HasLOSToTarget` — `bool (Actor *, bool *)`
- [ ] `InitiateSpectator` — `virtual void (Actor *)`
- [ ] `IsGodMode` — `bool ()`
- [ ] `IsHolotapePlaying` — `bool (BGSNote *)`
- [ ] `IsImmortal` — `bool ()`
- [ ] `IsLockedOutOfTerminal` — `bool (ObjectRefHandle)`
- [ ] `IsPipboyLightOn` — `bool ()`
- [ ] `LockOutOfTerminal` — `void (ObjectRefHandle)`
- [ ] `PauseHolotape` — `void (BGSNote *)`
- [ ] `PlayHolotape` — `void (BGSNote *)`
- [ ] `QueueFastTravel` — `void (ObjectRefHandle, bool)`
- [ ] `ReloadWeapon` — `bool (const BGSObjectInstanceT<TESObjectWEAP> *, BGSEquipIndex)`
- [ ] `RemoveLastUsedPowerArmor` — `void ()`
- [ ] `SelectPerk` — `void (TESFormID, std::int8_t)`
- [ ] `SetAIControlledPackage` — `void (bool)`
- [ ] `SetEscaping` — `void (bool, bool)`
- [ ] `SetLastDialogueInput` — `void (uint32_t)`
- [ ] `SetPerkCount` — `void (std::uint8_t)`
- [ ] `SetVATSCriticalCount` — `void (uint32_t)`
- [ ] `ShowPipboyLight` — `void (bool, bool)`
- [ ] `UpdateAnimation` — `virtual void (float)`

</details>

<details>
<summary><code>RE/P/PlayerControls.h</code></summary>

## [`RE/P/PlayerControls.h`](../native/lib/commonlibf4/include/RE/P/PlayerControls.h)

### `RE::PlayerControls`

- [ ] `DoAction` — `bool (DEFAULT_OBJECT, ActionInput::ACTIONPRIORITY)`
- [ ] `GetSingleton` — `static PlayerControls *()`
- [ ] `RegisterHandler` — `void (HeldStateHandler *)`
- [ ] `RegisterHandler` — `void (PlayerInputHandler *)`

</details>

<details>
<summary><code>RE/P/PlayerCrosshairModeEvent.h</code></summary>

## [`RE/P/PlayerCrosshairModeEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerCrosshairModeEvent.h)

### `RE::PlayerCrosshairModeEvent`

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/P/PlayerInputHandler.h</code></summary>

## [`RE/P/PlayerInputHandler.h`](../native/lib/commonlibf4/include/RE/P/PlayerInputHandler.h)

### `RE::PlayerInputHandler`

- [ ] `PerFrameUpdate` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PowerArmor.h</code></summary>

## [`RE/P/PowerArmor.h`](../native/lib/commonlibf4/include/RE/P/PowerArmor.h)

### `RE::PowerArmor`

- [ ] `ActorInPowerArmor` — `bool (const Actor &)`
- [ ] `GetArmorKeyword` — `BGSKeyword *()`
- [ ] `GetBatteryKeyword` — `BGSKeyword *()`
- [ ] `GetDefaultBatteryObject` — `TESAmmo *()`
- [ ] `GetNewBatteryCapacity` — `SettingT<GameSettingCollection> *()`
- [ ] `IsPowerArmorBattery` — `bool (const TESBoundObject *)`
- [ ] `PlayerInPowerArmor` — `bool ()`
- [ ] `SyncFurnitureVisualsToInventory` — `void (TESObjectREFR *, bool, BGSInventoryItem *, bool)`

</details>

<details>
<summary><code>RE/P/PowerArmorGeometry.h</code></summary>

## [`RE/P/PowerArmorGeometry.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorGeometry.h)

### `RE::PowerArmorGeometry`

- [ ] `BackgroundTaskFinishedLoading` — `virtual void ()`
- [ ] `GetSingleton` — `static PowerArmorGeometry *()`
- [ ] `HidePipboyPAGeometry` — `void ()`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ExitPowerArmor::Event &, BSTEventSource<ExitPowerArmor::Event> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PreloadPowerArmor::Event &, BSTEventSource<PreloadPowerArmor::Event> *)`
- [ ] `ShowPipboyPAGeometry` — `void ()`

</details>

<details>
<summary><code>RE/P/PowerArmorLightData.h</code></summary>

## [`RE/P/PowerArmorLightData.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorLightData.h)

### `RE::PowerArmorLightData`

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/P/PowerArmorModMenu.h</code></summary>

## [`RE/P/PowerArmorModMenu.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorModMenu.h)

### `RE::PowerArmorModMenu`

- [ ] `BuildCanceled` — `virtual void ()`
- [ ] `BuildConfirmed` — `virtual void (bool)`
- [ ] `CreateModdedInventoryItem` — `virtual void ()`
- [ ] `GetBuildConfirmButtonLabel` — `virtual const char *()`
- [ ] `GetBuildConfirmQuestion` — `virtual void (char *, std::uint32_t)`
- [ ] `GetCanRepairSelectedItem` — `virtual bool ()`
- [ ] `GetCurrent3D` — `virtual NiAVObject *()`
- [ ] `GetCurrent3DLoaded` — `virtual bool ()`
- [ ] `GetInventoryEntryEquipState` — `virtual EQUIP_TYPE (const InventoryUserUIInterfaceEntry &)`
- [ ] `GetIsValidInventoryItem` — `virtual bool (const BGSInventoryItem &, std::uint32_t)`
- [ ] `GetMenuName` — `virtual const char *()`
- [ ] `GetWorkbenchHasInventory` — `virtual bool ()`
- [ ] `HighlightWeaponPart` — `virtual void ()`
- [ ] `OnSwitchBaseItem` — `virtual void ()`
- [ ] `PopulateInventoryItemObj` — `virtual void (ObjectRefHandle, const InventoryUserUIInterfaceEntry &, Scaleform::GFx::Value &)`
- [ ] `PreDisplay` — `virtual void ()`
- [ ] `QCurrentModChoiceData` — `virtual const ModChoiceData *()`
- [ ] `RegisterMenuComponents` — `virtual void (const Scaleform::GFx::FunctionHandler::Params &)`
- [ ] `RepairSelectedItem` — `virtual void ()`
- [ ] `ResetHighlight` — `virtual void ()`
- [ ] `SetFilter` — `virtual void ()`
- [ ] `ShowBuildFailureMessage` — `virtual void ()`
- [ ] `ShowCurrent3D` — `virtual void ()`
- [ ] `ToggleItemEquipped` — `virtual void ()`
- [ ] `UpdateModChoiceList` — `virtual void ()`

</details>

<details>
<summary><code>RE/P/PowerUtils.h</code></summary>

## [`RE/P/PowerUtils.h`](../native/lib/commonlibf4/include/RE/P/PowerUtils.h)

### `RE::BSCRC32<PowerUtils::GridConnection>`

- [ ] `operator()` — `std::uint32_t (const PowerUtils::GridConnection &) const noexcept`

### `RE::PowerUtils`

- [ ] `ItemIsPowerConnection` — `bool (const TESObjectREFR *)`
- [ ] `ItemIsPowerReceiver` — `bool (const TESObjectREFR *)`

</details>

<details>
<summary><code>RE/P/ProcessLists.h</code></summary>

## [`RE/P/ProcessLists.h`](../native/lib/commonlibf4/include/RE/P/ProcessLists.h)

### `RE::ProcessLists`

- [ ] `AreHostileActorsNear` — `bool (BSScrapArray<ActorHandle> *)`
- [ ] `ForEachMagicTempEffect` — `void (std::function<BSContainer::ForEachResult (BSTempEffect *)>)`
- [ ] `ForEachModelEffect` — `void (std::function<BSContainer::ForEachResult (ModelReferenceEffect *)>)`
- [ ] `ForEachShaderEffect` — `void (std::function<BSContainer::ForEachResult (ShaderReferenceEffect *)>)`
- [ ] `GetSingleton` — `static ProcessLists *()`
- [ ] `IsActorTargetingREFinPackage` — `bool (const TESObjectREFR *, PTYPE, bool)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PositionPlayerEvent &, BSTEventSource<PositionPlayerEvent> *)`
- [ ] `RequestHighestDetectionLevelAgainstActor` — `std::int16_t (Actor *, std::uint32_t &)`

</details>

<details>
<summary><code>RE/P/Projectile.h</code></summary>

## [`RE/P/Projectile.h`](../native/lib/commonlibf4/include/RE/P/Projectile.h)

### `RE::Projectile`

- [ ] `AddImpact` — `virtual std::uint32_t (const ImpactCreation &)`
- [ ] `AddInitialVelocity` — `virtual void ()`
- [ ] `CleanUpPointersOnDisable` — `virtual void ()`
- [ ] `GetAllowMovement` — `virtual bool () const`
- [ ] `GetCollisionGroup` — `virtual std::uint32_t () const`
- [ ] `GetCollisionShape` — `virtual hknpShape *()`
- [ ] `GetGravity` — `virtual float () const`
- [ ] `GetKillOnCollision` — `virtual bool () const`
- [ ] `GetPowerSpeedMult` — `virtual float () const`
- [ ] `GetStopMainSoundAfterImpact` — `virtual bool () const`
- [ ] `GetWeaponSpeedMult` — `virtual float () const`
- [ ] `Handle3DLoaded` — `virtual void ()`
- [ ] `HandleHits` — `virtual bool (const hknpAllHitsCollector &, const NiPoint3 &, const NiPoint3 &)`
- [ ] `InitializeImpl` — `virtual void ()`
- [ ] `IsBarrierProjectile` — `virtual bool () const`
- [ ] `IsBeamProjectile` — `virtual bool () const`
- [ ] `IsFlameProjectile` — `virtual bool () const`
- [ ] `IsFogProjectile` — `virtual bool () const`
- [ ] `IsGrenadeProjectile` — `virtual bool () const`
- [ ] `IsMine` — `virtual bool () const`
- [ ] `IsMissileProjectile` — `virtual bool () const`
- [ ] `IsPermanent` — `virtual bool ()`
- [ ] `OnEnterTrigger` — `virtual void ()`
- [ ] `OnKill` — `virtual void ()`
- [ ] `PostLoad3D` — `virtual void (NiAVObject *)`
- [ ] `Process3D` — `virtual void ()`
- [ ] `ProcessImpacts` — `virtual bool ()`
- [ ] `Relaunch` — `virtual void ()`
- [ ] `ReportHavokDeactivation` — `virtual void ()`
- [ ] `RunTargetPick` — `virtual bool ()`
- [ ] `ShouldBeLimited` — `virtual bool () const`
- [ ] `ShouldUseDesiredTarget` — `virtual bool ()`
- [ ] `TargetsWholeBody` — `virtual bool () const`
- [ ] `TurnOff` — `virtual bool (Actor *, bool)`
- [ ] `Update3D` — `virtual void (CELLJobs::AnimatedRefJobData *)`
- [ ] `UpdateImpl` — `virtual void (float)`

</details>

<details>
<summary><code>RE/R/REFR_LOCK.h</code></summary>

## [`RE/R/REFR_LOCK.h`](../native/lib/commonlibf4/include/RE/R/REFR_LOCK.h)

### `RE::REFR_LOCK`

- [ ] `GetLockLevel` — `LOCK_LEVEL (TESObjectREFR *)`
- [ ] `IsBroken` — `bool ()`
- [ ] `NumericValueToEnum` — `static LOCK_LEVEL (std::int32_t)`
- [ ] `SetLocked` — `void (bool)`

</details>

<details>
<summary><code>RE/R/RadioManager.h</code></summary>

## [`RE/R/RadioManager.h`](../native/lib/commonlibf4/include/RE/R/RadioManager.h)

### `RE::RadioManager`

- [ ] `EnablePlayerRadio` — `void (bool, bool)`
- [ ] `QCurrentPlayerFreq` — `float ()`
- [ ] `QPlayerRadioEnabled` — `bool ()`

</details>

<details>
<summary><code>RE/R/ReferenceEffect.h</code></summary>

## [`RE/R/ReferenceEffect.h`](../native/lib/commonlibf4/include/RE/R/ReferenceEffect.h)

### `RE::ReferenceEffect`

- [ ] `ClearTarget` — `virtual void ()`
- [ ] `DetachImpl` — `virtual void ()`
- [ ] `GetAttachRoot` — `virtual NiAVObject *()`
- [ ] `GetAttached` — `virtual bool ()`
- [ ] `Init` — `virtual bool ()`
- [ ] `Resume` — `virtual void ()`
- [ ] `Suspend` — `virtual void ()`
- [ ] `Update3D` — `virtual void ()`
- [ ] `UpdateParentCell` — `virtual void (NiAVObject *)`
- [ ] `UpdatePosition` — `virtual void ()`

</details>

<details>
<summary><code>RE/R/ReferenceEffectController.h</code></summary>

## [`RE/R/ReferenceEffectController.h`](../native/lib/commonlibf4/include/RE/R/ReferenceEffectController.h)

### `RE::ReferenceEffectController`

- [ ] `EffectAttachesToCamera` — `virtual bool ()`
- [ ] `EffectRotatesWithCamera` — `virtual bool ()`
- [ ] `EffectShouldFaceTarget` — `virtual bool ()`
- [ ] `GetAllowNo3D` — `virtual bool ()`
- [ ] `GetAllowTargetRoot` — `virtual bool ()`
- [ ] `GetAttachRoot` — `virtual NiAVObject *()`
- [ ] `GetClearWhenCellIsUnloaded` — `virtual bool ()`
- [ ] `GetDoParticles` — `virtual bool ()`
- [ ] `GetEffectPersists` — `virtual bool ()`
- [ ] `GetElapsedTime` — `virtual float ()`
- [ ] `GetFacingTarget` — `virtual TESObjectREFR *()`
- [ ] `GetGoryVisuals` — `virtual bool ()`
- [ ] `GetHitEffectArt` — `virtual BGSArtObject *()`
- [ ] `GetHitEffectShader` — `virtual TESEffectShader *()`
- [ ] `GetIsRootActor` — `virtual bool ()`
- [ ] `GetManagerHandlesSaveLoad` — `virtual bool ()`
- [ ] `GetNoInitialFlare` — `virtual bool ()`
- [ ] `GetParticleAttachExtent` — `virtual float ()`
- [ ] `GetParticlesUseLocalSpace` — `virtual bool ()`
- [ ] `GetScale` — `virtual float ()`
- [ ] `GetShaderUseParentCell` — `virtual bool ()`
- [ ] `GetSourcePosition` — `virtual const NiPoint3 &()`
- [ ] `GetTargetReference` — `virtual TESObjectREFR *()`
- [ ] `GetUseParticleAttachExtent` — `virtual bool ()`
- [ ] `GetUseRootWorldRotate` — `virtual bool ()`
- [ ] `GetUseSourcePosition` — `virtual bool ()`
- [ ] `GetWindPoint` — `virtual const NiPoint3 &()`
- [ ] `HandleEvent` — `virtual void (const BSFixedString &)`
- [ ] `IsReadyForAttach` — `virtual bool ()`
- [ ] `LoadGame` — `virtual void (BGSLoadGameBuffer *)`
- [ ] `RemoveHitEffect` — `virtual void (ReferenceEffect *)`
- [ ] `SaveGame` — `virtual void (BGSSaveGameBuffer *)`
- [ ] `SetWindPoint` — `virtual void (const NiPoint3 &)`
- [ ] `SwitchAttachedRoot` — `virtual void (NiNode *, NiNode *)`

</details>

<details>
<summary><code>RE/R/RepairFailureCallback.h</code></summary>

## [`RE/R/RepairFailureCallback.h`](../native/lib/commonlibf4/include/RE/R/RepairFailureCallback.h)

### `RE::RepairFailureCallback`

- [ ] `OnAccept` — `virtual void ()`

</details>

<details>
<summary><code>RE/RTTI.h</code></summary>

## [`RE/RTTI.h`](../native/lib/commonlibf4/include/RE/RTTI.h)

### `RE`

- [ ] `RTDynamicCast` — `void *(void *, std::int32_t, void *, void *, std::int32_t)`
- [ ] `fallout_cast` — `template: To (From *)`

### `RE::RTTI::RVA<T>`

- [ ] `get` — `pointer () const`
- [ ] `offset` — `std::uint32_t () const noexcept`
- [ ] `operator bool` — `bool () const noexcept`
- [ ] `operator*` — `reference () const`
- [ ] `operator->` — `pointer () const`

</details>

<details>
<summary><code>RE/S/SCRIPT_FUNCTION.h</code></summary>

## [`RE/S/SCRIPT_FUNCTION.h`](../native/lib/commonlibf4/include/RE/S/SCRIPT_FUNCTION.h)

### `RE::SCRIPT_FUNCTION`

- [ ] `GetConsoleFunctions` — `static std::span<RE::SCRIPT_FUNCTION, 523ULL> ()`
- [ ] `GetScriptFunctions` — `static std::span<RE::SCRIPT_FUNCTION, 818ULL> ()`
- [ ] `LocateConsoleCommand` — `static SCRIPT_FUNCTION *(const std::string_view)`
- [ ] `LocateScriptCommand` — `static SCRIPT_FUNCTION *(const std::string_view)`
- [ ] `SetParameters` — `template: void (SCRIPT_PARAMETER (&)[SIZE])`
- [ ] `SetParameters` — `void ()`

</details>

<details>
<summary><code>RE/S/SEX.h</code></summary>

## [`RE/S/SEX.h`](../native/lib/commonlibf4/include/RE/S/SEX.h)

### `formatter<RE::SEX>`

- [ ] `format` — `template: auto (const RE::SEX &, FormatContext &) const`
- [ ] `parse` — `template: auto (ParseContext &)`

</details>

<details>
<summary><code>RE/S/SWFToCodeFunctionHandler.h</code></summary>

## [`RE/S/SWFToCodeFunctionHandler.h`](../native/lib/commonlibf4/include/RE/S/SWFToCodeFunctionHandler.h)

### `RE::SWFToCodeFunctionHandler`

- [ ] `Call` — `virtual void (const Params &)`
- [ ] `MapCodeMethodToASFunction` — `void (const char *, std::int32_t)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `RegisterCodeObject` — `void (Scaleform::GFx::Movie &, Scaleform::GFx::Value &)`

</details>

<details>
<summary><code>RE/S/SavefileMetadata.h</code></summary>

## [`RE/S/SavefileMetadata.h`](../native/lib/commonlibf4/include/RE/S/SavefileMetadata.h)

### `RE::SavefileMetadata`

- [ ] `FillDataFromFileName` — `void (const char *)`

</details>

<details>
<summary><code>RE/S/ScrapHeap.h</code></summary>

## [`RE/S/ScrapHeap.h`](../native/lib/commonlibf4/include/RE/S/ScrapHeap.h)

### `RE::ScrapHeap`

- [ ] `Allocate` — `void *(std::size_t, std::size_t)`
- [ ] `AllocateAlignImpl` — `virtual void *(std::size_t, std::uint32_t)`
- [ ] `ContainsBlockImpl` — `virtual bool (const void *) const`
- [ ] `Deallocate` — `void (void *)`
- [ ] `DeallocateAlignImpl` — `virtual void (void *&)`
- [ ] `GetMemoryStats` — `virtual void (MemoryStats *)`
- [ ] `Size` — `virtual std::size_t (const void *) const`

</details>

<details>
<summary><code>RE/S/ScrapItemCallback.h</code></summary>

## [`RE/S/ScrapItemCallback.h`](../native/lib/commonlibf4/include/RE/S/ScrapItemCallback.h)

### `RE::ScrapItemCallback`

- [ ] `OnAccept` — `virtual void ()`

</details>

<details>
<summary><code>RE/S/ScreenSplatter.h</code></summary>

## [`RE/S/ScreenSplatter.h`](../native/lib/commonlibf4/include/RE/S/ScreenSplatter.h)

### `RE::ScreenSplatter`

- [ ] `Clear` — `void ()`
- [ ] `Update` — `void ()`

</details>

<details>
<summary><code>RE/S/Script.h</code></summary>

## [`RE/S/Script.h`](../native/lib/commonlibf4/include/RE/S/Script.h)

### `RE::Script`

- [ ] `CompileAndRun` — `void (ScriptCompiler *, COMPILER_NAME, TESObjectREFR *)`
- [ ] `GetProcessScripts` — `static bool ()`
- [ ] `ParseParameters` — `template: bool (const SCRIPT_PARAMETER *, const char *, std::uint32_t &, TESObjectREFR *, TESObjectREFR *, Script *, ScriptLocals *, Args...)`
- [ ] `SetProcessScripts` — `static void (bool)`
- [ ] `SetText` — `void (std::string_view)`

</details>

<details>
<summary><code>RE/S/SendHUDMessage.h</code></summary>

## [`RE/S/SendHUDMessage.h`](../native/lib/commonlibf4/include/RE/S/SendHUDMessage.h)

### `RE::SendHUDMessage`

- [ ] `PopHUDMode` — `void (const HUDModeType &)`
- [ ] `PushHUDMode` — `void (const HUDModeType &)`
- [ ] `SetPowerArmorMode` — `void (bool)`
- [ ] `ShowHUDMessage` — `void (const char *, const char *, bool, bool)`

</details>

<details>
<summary><code>RE/S/Setting.h</code></summary>

## [`RE/S/Setting.h`](../native/lib/commonlibf4/include/RE/S/Setting.h)

### `RE`

- [x] `GetINISetting` — `Setting *(std::string_view)`

### `RE::GameSettingCollection`

- [x] `GetSetting` — `Setting *(std::string_view)`
- [x] `GetSingleton` — `static GameSettingCollection *()`
- [x] `InitCollection` — `static void ()`

### `RE::INIPrefSettingCollection`

- [x] `GetSingleton` — `static INIPrefSettingCollection *()`

### `RE::INISettingCollection`

- [x] `GetSetting` — `Setting *(std::string_view)`
- [x] `GetSingleton` — `static INISettingCollection *()`

### `RE::Setting`

- [x] `GetBinary` — `bool () const noexcept`
- [x] `GetChar` — `char () const noexcept`
- [x] `GetFloat` — `float () const noexcept`
- [x] `GetInt` — `std::int32_t () const noexcept`
- [x] `GetKey` — `std::string_view () const noexcept`
- [x] `GetRGB` — `std::span<const std::uint8_t, 3> () const noexcept`
- [x] `GetRGBA` — `std::span<const std::uint8_t, 4> () const noexcept`
- [x] `GetString` — `std::string_view () const noexcept`
- [x] `GetType` — `SETTING_TYPE () const noexcept`
- [x] `GetUChar` — `std::uint8_t () const noexcept`
- [x] `GetUInt` — `std::uint32_t () const noexcept`
- [x] `IsPrefSetting` — `virtual bool ()`
- [x] `SetBinary` — `void (bool) noexcept`
- [x] `SetChar` — `void (char) noexcept`
- [x] `SetFloat` — `void (float) noexcept`
- [x] `SetInt` — `void (std::int32_t) noexcept`
- [x] `SetRGB` — `void (std::span<const std::uint8_t, 3>) noexcept`
- [x] `SetRGBA` — `void (std::span<const std::uint8_t, 4>) noexcept`
- [x] `SetString` — `void (char *) noexcept`
- [x] `SetUChar` — `void (std::uint8_t) noexcept`
- [x] `SetUInt` — `void (std::uint32_t) noexcept`

### `RE::SettingCollection<T>`

- [x] `Add` — `virtual void (T *)`
- [x] `Close` — `virtual bool ()`
- [x] `Open` — `virtual bool (bool)`
- [x] `ReadSetting` — `virtual bool (T &)`
- [x] `ReadSettings` — `virtual bool ()`
- [x] `ReadSettingsFromProfile` — `virtual bool ()`
- [x] `Remove` — `virtual void (T *)`
- [x] `WriteSetting` — `virtual bool (T &)`
- [x] `WriteSettings` — `virtual bool ()`

### `RE::detail::SettingCollectionMapCompare`

- [x] `operator()` — `bool (const RE::BSFixedString &, const RE::BSFixedString &) const noexcept`

</details>

<details>
<summary><code>RE/S/SimpleAnimationGraphManagerHolder.h</code></summary>

## [`RE/S/SimpleAnimationGraphManagerHolder.h`](../native/lib/commonlibf4/include/RE/S/SimpleAnimationGraphManagerHolder.h)

### `RE::SimpleAnimationGraphManagerHolder`

- [ ] `BackgroundTaskFinishedLoading` — `virtual void ()`

</details>

<details>
<summary><code>RE/S/SitWaitMenu.h</code></summary>

## [`RE/S/SitWaitMenu.h`](../native/lib/commonlibf4/include/RE/S/SitWaitMenu.h)

### `RE::SitWaitMenu`

- [ ] `Call` — `virtual void (const Params &)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `OnEnterFurniture` — `static void (ObjectRefHandle)`
- [ ] `OnExitFurniture` — `static void ()`
- [ ] `OnMenuStackChanged` — `virtual void (const BSFixedString &, bool)`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`

</details>

<details>
<summary><code>RE/S/Sky.h</code></summary>

## [`RE/S/Sky.h`](../native/lib/commonlibf4/include/RE/S/Sky.h)

### `RE::Sky`

- [ ] `ForceWeather` — `void (TESWeather *, bool)`
- [ ] `GetSingleton` — `static Sky *()`
- [ ] `ReleaseWeatherOverride` — `void ()`
- [ ] `ResetWeather` — `void ()`

</details>

<details>
<summary><code>RE/S/SkyEffectController.h</code></summary>

## [`RE/S/SkyEffectController.h`](../native/lib/commonlibf4/include/RE/S/SkyEffectController.h)

### `RE::SkyEffectController`

- [ ] `EffectAttachesToCamera` — `virtual bool ()`
- [ ] `EffectRotatesWithCamera` — `virtual bool ()`
- [ ] `GetAttachRoot` — `virtual NiAVObject *()`
- [ ] `GetHitEffectArt` — `virtual BGSArtObject *()`
- [ ] `GetHitEffectShader` — `virtual TESEffectShader *()`
- [ ] `GetManagerHandlesSaveLoad` — `virtual bool ()`
- [ ] `GetTargetReference` — `virtual TESObjectREFR *()`
- [ ] `RemoveHitEffect` — `virtual void (ReferenceEffect *)`

</details>

<details>
<summary><code>RE/S/SkyObject.h</code></summary>

## [`RE/S/SkyObject.h`](../native/lib/commonlibf4/include/RE/S/SkyObject.h)

### `RE::SkyObject`

- [ ] `GetRoot` — `virtual NiNode *()`
- [ ] `Update` — `virtual void (Sky *, float)`

</details>

<details>
<summary><code>RE/S/SplineUtils.h</code></summary>

## [`RE/S/SplineUtils.h`](../native/lib/commonlibf4/include/RE/S/SplineUtils.h)

### `RE::SplineUtils`

- [ ] `ConnectSpline` — `void (TESObjectREFR *, int32_t, TESObjectREFR *, int32_t, TESObjectREFR *)`
- [ ] `DisconnectSpline` — `void (TESObjectREFR &)`

</details>

<details>
<summary><code>RE/S/StartMenuBase.h</code></summary>

## [`RE/S/StartMenuBase.h`](../native/lib/commonlibf4/include/RE/S/StartMenuBase.h)

### `RE::StartMenuBase`

- [ ] `DoLoadGame` — `virtual void (std::int32_t)`
- [ ] `GetIsMenuReady` — `virtual bool ()`
- [ ] `GetMenuDifficultyLevel` — `DifficultyLevel ()`
- [ ] `InitMainList` — `virtual void ()`
- [ ] `SaveSettings_Derived` — `virtual void ()`
- [ ] `SetMenuColor` — `virtual void ()`

</details>

<details>
<summary><code>RE/S/SubtitleManager.h</code></summary>

## [`RE/S/SubtitleManager.h`](../native/lib/commonlibf4/include/RE/S/SubtitleManager.h)

### `RE::SubtitleManager`

- [ ] `GetRWLock` — `static BSReadWriteLock &()`
- [ ] `GetSingleton` — `static SubtitleManager *()`

</details>

<details>
<summary><code>RE/T/TBO_InstanceData.h</code></summary>

## [`RE/T/TBO_InstanceData.h`](../native/lib/commonlibf4/include/RE/T/TBO_InstanceData.h)

### `RE::TBO_InstanceData`

- [ ] `CreateBlockBashData` — `virtual void ()`
- [ ] `CreateEnchantmentArray` — `virtual void ()`
- [ ] `CreateKeywordData` — `virtual void ()`
- [ ] `CreateMaterialSwapArray` — `virtual void ()`
- [ ] `DeleteBlockBashData` — `virtual void ()`
- [ ] `DeleteEnchantmentArray` — `virtual void ()`
- [ ] `DeleteKeywordData` — `virtual void ()`
- [ ] `DeleteMaterialSwapArray` — `virtual void ()`
- [ ] `GetBlockBashData` — `virtual BGSBlockBashData *() const`
- [ ] `GetColorRemappingIndex` — `virtual float () const`
- [ ] `GetEnchantmentArray` — `virtual BSTArray<EnchantmentItem *> *() const`
- [ ] `GetHealth` — `virtual std::uint32_t () const`
- [ ] `GetKeywordData` — `virtual BGSKeywordForm *() const`
- [ ] `GetMaterialSwapArray` — `virtual BSTArray<BGSMaterialSwap *> *() const`
- [ ] `GetValue` — `virtual std::int32_t () const`
- [ ] `GetWeight` — `virtual float () const`
- [ ] `PostApplyMods` — `virtual void (const TESBoundObject *)`
- [ ] `PostAttach3D` — `virtual void (NiAVObject *, TESObjectREFR *) const`

</details>

<details>
<summary><code>RE/T/TES.h</code></summary>

## [`RE/T/TES.h`](../native/lib/commonlibf4/include/RE/T/TES.h)

### `RE::TES`

- [ ] `ForEachReference` — `void (std::function<BSContainer::ForEachResult (TESObjectREFR *)>)`
- [ ] `ForEachReferenceInRange` — `void (const NiPoint3 &, const float, std::function<BSContainer::ForEachResult (TESObjectREFR *)>)`
- [ ] `ForEachReferenceInRange` — `void (const TESObjectREFR *, const float, std::function<BSContainer::ForEachResult (TESObjectREFR *)>)`
- [ ] `GetSingleton` — `static TES *()`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BSResource::Archive2::StreamOpenedEvent &, BSTEventSource<BSResource::Archive2::StreamOpenedEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const PositionPlayerEvent &, BSTEventSource<PositionPlayerEvent> *)`
- [ ] `UpdateMultiBoundVisibility` — `void (BSCullingProcess *)`

</details>

<details>
<summary><code>RE/T/TESActivateEvent.h</code></summary>

## [`RE/T/TESActivateEvent.h`](../native/lib/commonlibf4/include/RE/T/TESActivateEvent.h)

### `RE::TESActivateEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESActivateEvent> *()`

</details>

<details>
<summary><code>RE/T/TESActorBase.h</code></summary>

## [`RE/T/TESActorBase.h`](../native/lib/commonlibf4/include/RE/T/TESActorBase.h)

### `RE::TESActorBase`

- [ ] `GetAsForm` — `virtual TESForm *()`
- [ ] `GetCombatStyle` — `virtual TESCombatStyle *()`
- [ ] `GetHasPLSpecTex` — `virtual bool () const`
- [ ] `SetCombatStyle` — `virtual void (TESCombatStyle *)`

</details>

<details>
<summary><code>RE/T/TESActorBaseData.h</code></summary>

## [`RE/T/TESActorBaseData.h`](../native/lib/commonlibf4/include/RE/T/TESActorBaseData.h)

### `RE::TESActorBaseData`

- [ ] `AffectsStealthMeter` — `bool () const noexcept`
- [ ] `Bleeds` — `bool () const noexcept`
- [ ] `CopyFromTemplateForms` — `virtual void (TESActorBase **)`
- [ ] `GetInvulnerable` — `virtual bool () const`
- [ ] `GetIsGhost` — `virtual bool () const`
- [ ] `GetLevel` — `std::uint16_t () const`
- [ ] `HasAutoCalcStats` — `bool () const noexcept`
- [ ] `HasBleedoutOverride` — `bool () const noexcept`
- [ ] `HasPCLevelMult` — `bool () const noexcept`
- [ ] `IsEssential` — `bool () const noexcept`
- [ ] `IsFemale` — `bool () const noexcept`
- [ ] `IsGhost` — `bool () const`
- [ ] `IsInvulnerable` — `bool () const`
- [ ] `IsPreset` — `bool () const noexcept`
- [ ] `IsProtected` — `bool () const noexcept`
- [ ] `IsSimpleActor` — `bool () const noexcept`
- [ ] `IsSummonable` — `bool () const noexcept`
- [ ] `IsUnique` — `bool () const noexcept`
- [ ] `Respawns` — `bool () const noexcept`
- [ ] `UsesOppositeGenderAnims` — `bool () const noexcept`
- [ ] `UsesTemplate` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/T/TESAmmo.h</code></summary>

## [`RE/T/TESAmmo.h`](../native/lib/commonlibf4/include/RE/T/TESAmmo.h)

### `RE::TESAmmo`

- [ ] `GetReloadsWithAmmoRef` — `static bool (const TESAmmo *)`

</details>

<details>
<summary><code>RE/T/TESAudio.h</code></summary>

## [`RE/T/TESAudio.h`](../native/lib/commonlibf4/include/RE/T/TESAudio.h)

### `RE::TESAudio::ScriptedMusicState`

- [ ] `GetSingleton` — `static ScriptedMusicState *()`
- [ ] `Remove` — `void (BGSMusicType *)`

</details>

<details>
<summary><code>RE/T/TESBoundObject.h</code></summary>

## [`RE/T/TESBoundObject.h`](../native/lib/commonlibf4/include/RE/T/TESBoundObject.h)

### `RE::TESBoundObject`

- [ ] `ApplyMods` — `void (BSTSmartPointer<TBO_InstanceData> &, const BGSObjectInstanceExtra *) const`
- [ ] `CalculateDoFavor` — `virtual COMMAND_REFUSAL_TYPE (Actor *, bool, TESObjectREFR *, float) const`
- [ ] `Clone3D` — `virtual void (TESObjectREFR *, NiPointer<NiAVObject> &)`
- [ ] `CreateInstanceData` — `virtual TBO_InstanceData *(const TBO_InstanceData *) const`
- [ ] `GetActivateText` — `virtual bool (TESObjectREFR *, BSString &)`
- [ ] `GetAttachedMarkersVisible` — `virtual bool (NiAVObject *) const`
- [ ] `GetBaseInstanceData` — `virtual const TBO_InstanceData *() const`
- [ ] `GetObjectVoiceType` — `virtual BGSVoiceType *() const`
- [ ] `GetSoundForTag` — `virtual BGSSoundDescriptorForm *(const BSFixedString &) const`
- [ ] `HandleRemoveItemFromContainer` — `virtual void (TESObjectREFR *)`
- [ ] `OnCheckModels` — `virtual void ()`
- [ ] `OnCopyReference` — `virtual void ()`
- [ ] `OnFinishScale` — `virtual void ()`
- [ ] `OnRemove3D` — `virtual void (NiAVObject *)`
- [ ] `QSupportsCountPerInstance` — `virtual bool () const`
- [ ] `ReplaceModel` — `virtual bool (const char *)`
- [ ] `SetAttachedMarkersVisible` — `virtual void (NiAVObject *, bool) const`
- [ ] `SetObjectVoiceType` — `virtual void (BGSVoiceType *)`

</details>

<details>
<summary><code>RE/T/TESCamera.h</code></summary>

## [`RE/T/TESCamera.h`](../native/lib/commonlibf4/include/RE/T/TESCamera.h)

### `RE::TESCamera`

- [ ] `SetCameraRoot` — `virtual void (NiNode *)`
- [ ] `SetEnabled` — `virtual void (bool)`
- [ ] `Update` — `virtual void ()`

</details>

<details>
<summary><code>RE/T/TESCameraState.h</code></summary>

## [`RE/T/TESCameraState.h`](../native/lib/commonlibf4/include/RE/T/TESCameraState.h)

### `RE::TESCameraState`

- [ ] `Begin` — `virtual void ()`
- [ ] `End` — `virtual void ()`
- [ ] `GetRotation` — `virtual void (NiQuaternion &) const`
- [ ] `GetTranslation` — `virtual void (NiPoint3 &) const`
- [ ] `LoadGame` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `Revert` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `SaveGame` — `virtual void (BGSSaveFormBuffer *)`
- [ ] `Update` — `virtual void (BSTSmartPointer<TESCameraState> &)`

</details>

<details>
<summary><code>RE/T/TESCellAttachDetachEvent.h</code></summary>

## [`RE/T/TESCellAttachDetachEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellAttachDetachEvent.h)

### `RE::TESCellAttachDetachEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESCellAttachDetachEvent> *()`

</details>

<details>
<summary><code>RE/T/TESCellFullyLoadedEvent.h</code></summary>

## [`RE/T/TESCellFullyLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellFullyLoadedEvent.h)

### `RE::TESCellFullyLoadedEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESCellFullyLoadedEvent> *()`

</details>

<details>
<summary><code>RE/T/TESChildCell.h</code></summary>

## [`RE/T/TESChildCell.h`](../native/lib/commonlibf4/include/RE/T/TESChildCell.h)

### `RE::TESChildCell`

- [ ] `GetSaveParentCell` — `virtual TESObjectCELL *() const`

</details>

<details>
<summary><code>RE/T/TESCondition.h</code></summary>

## [`RE/T/TESCondition.h`](../native/lib/commonlibf4/include/RE/T/TESCondition.h)

### `RE::TESCondition`

- [ ] `ClearAllConditionItems` — `void () const`
- [ ] `IsTrue` — `bool (TESObjectREFR *, TESObjectREFR *) const`
- [ ] `IsTrueForAllButFunction` — `bool (ConditionCheckParams &, SCRIPT_OUTPUT) const`
- [ ] `operator bool` — `bool () const noexcept`
- [ ] `operator()` — `bool (TESObjectREFR *, TESObjectREFR *) const`

</details>

<details>
<summary><code>RE/T/TESConditionItem.h</code></summary>

## [`RE/T/TESConditionItem.h`](../native/lib/commonlibf4/include/RE/T/TESConditionItem.h)

### `RE::TESConditionItem`

- [ ] `GetComparisonValue` — `float ()`
- [ ] `IsTrue` — `bool (ConditionCheckParams &)`
- [ ] `IsTrue` — `bool (TESObjectREFR *, TESObjectREFR *)`

</details>

<details>
<summary><code>RE/T/TESContainer.h</code></summary>

## [`RE/T/TESContainer.h`](../native/lib/commonlibf4/include/RE/T/TESContainer.h)

### `RE::TESContainer`

- [ ] `AddObject` — `bool (TESBoundObject *, std::int32_t, TESForm *)`
- [ ] `AddObjectsToContainer` — `bool (std::map<TESBoundObject *, std::int32_t> &, TESForm *)`
- [ ] `CopyObjectList` — `void (const std::vector<ContainerObject *> &)`
- [ ] `ForEachContainerObject` — `void (std::function<bool (ContainerObject &)>) const`

</details>

<details>
<summary><code>RE/T/TESContainerChangedEvent.h</code></summary>

## [`RE/T/TESContainerChangedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESContainerChangedEvent.h)

### `RE::TESContainerChangedEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESContainerChangedEvent> *()`

</details>

<details>
<summary><code>RE/T/TESDataHandler.h</code></summary>

## [`RE/T/TESDataHandler.h`](../native/lib/commonlibf4/include/RE/T/TESDataHandler.h)

### `RE::TESDataHandler`

- [ ] `AddFormToDataHandler` — `bool (TESForm *)`
- [ ] `CheckModsLoaded` — `bool (bool)`
- [ ] `CreateReferenceAtLocation` — `ObjectRefHandle (NEW_REFR_DATA &)`
- [ ] `GetFormArray` — `template: BSTArray<T *> &() noexcept`
- [ ] `GetLoadedLightModIndex` — `std::optional<std::uint16_t> (std::string_view)`
- [ ] `GetLoadedModIndex` — `std::optional<std::uint8_t> (std::string_view)`
- [ ] `GetModIndex` — `std::optional<std::uint8_t> (std::string_view)`
- [ ] `GetSingleton` — `static TESDataHandler *()`
- [ ] `IsFormIDInuse` — `bool (TESFormID)`
- [ ] `LookupForm` — `TESForm *(TESFormID, std::string_view)`
- [ ] `LookupForm` — `template: T *(TESFormID, std::string_view)`
- [ ] `LookupFormID` — `TESFormID (TESFormID, std::string_view)`
- [ ] `LookupLoadedLightModByIndex` — `const TESFile *(std::uint16_t)`
- [ ] `LookupLoadedLightModByName` — `const TESFile *(std::string_view)`
- [ ] `LookupLoadedModByIndex` — `const TESFile *(std::uint8_t)`
- [ ] `LookupLoadedModByName` — `const TESFile *(std::string_view)`
- [ ] `LookupModByName` — `const TESFile *(std::string_view)`

</details>

<details>
<summary><code>RE/T/TESDeathEvent.h</code></summary>

## [`RE/T/TESDeathEvent.h`](../native/lib/commonlibf4/include/RE/T/TESDeathEvent.h)

### `RE::TESDeathEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESDeathEvent> *()`

</details>

<details>
<summary><code>RE/T/TESDescription.h</code></summary>

## [`RE/T/TESDescription.h`](../native/lib/commonlibf4/include/RE/T/TESDescription.h)

### `RE::TESDescription`

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `GetDescription` — `void (BSString &, const TESForm *)`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/T/TESEnchantableForm.h</code></summary>

## [`RE/T/TESEnchantableForm.h`](../native/lib/commonlibf4/include/RE/T/TESEnchantableForm.h)

### `RE::TESEnchantableForm`

- [ ] `GetBaseCharge` — `std::uint16_t () const noexcept`
- [ ] `GetBaseEnchanting` — `EnchantmentItem *() const noexcept`
- [ ] `GetCastingType` — `virtual MagicSystem::CastingType () const`
- [ ] `SetBaseCharge` — `void (std::uint16_t) noexcept`
- [ ] `SetBaseEnchanting` — `void (EnchantmentItem *) noexcept`

</details>

<details>
<summary><code>RE/T/TESEnterSneakingEvent.h</code></summary>

## [`RE/T/TESEnterSneakingEvent.h`](../native/lib/commonlibf4/include/RE/T/TESEnterSneakingEvent.h)

### `RE::TESEnterSneakingEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESEnterSneakingEvent> *()`

</details>

<details>
<summary><code>RE/T/TESFile.h</code></summary>

## [`RE/T/TESFile.h`](../native/lib/commonlibf4/include/RE/T/TESFile.h)

### `RE::TESFile`

- [ ] `CloseTES` — `bool (bool)`
- [ ] `GetChunkData` — `bool (char *)`
- [ ] `GetChunkData` — `bool (void *, std::uint32_t)`
- [ ] `GetCompileIndex` — `std::uint8_t () const noexcept`
- [ ] `GetFilename` — `std::string_view () const noexcept`
- [ ] `GetSmallFileCompileIndex` — `std::uint16_t () const noexcept`
- [ ] `GetTESChunk` — `std::uint32_t ()`
- [ ] `IsActive` — `bool () const noexcept`
- [ ] `IsFormInMod` — `bool (TESFormID) const`
- [ ] `IsLight` — `bool () const noexcept`
- [ ] `NextChunk` — `bool ()`
- [ ] `NextForm` — `bool (bool)`
- [ ] `NextGroup` — `bool ()`
- [ ] `OpenTES` — `bool (NiFile::OpenMode, bool)`
- [ ] `OpenTES` — `bool (char *, const char *, NiFile::OpenMode, bool)`

</details>

<details>
<summary><code>RE/T/TESForm.h</code></summary>

## [`RE/T/TESForm.h`](../native/lib/commonlibf4/include/RE/T/TESForm.h)

### `RE::TESForm`

- [ ] `Activate` — `virtual bool (TESObjectREFR *, TESObjectREFR *, TESBoundObject *, std::int32_t)`
- [ ] `AddChange` — `virtual bool (std::uint32_t)`
- [ ] `AddCompileIndex` — `static void (std::uint32_t &, TESFile *)`
- [ ] `As` — `template: T *() noexcept`
- [ ] `As` — `template: const T *() const noexcept`
- [ ] `BelongsInGroup` — `virtual bool (FORM *, bool, bool)`
- [ ] `CheckSaveGame` — `virtual bool (BGSSaveFormBuffer *) const`
- [ ] `ClearData` — `virtual void ()`
- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `Copy` — `virtual void (TESForm *)`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `CreateDuplicateForm` — `virtual TESForm *(bool, BSTHashMap<TESForm *, TESForm *> *)`
- [ ] `CreateGroupData` — `virtual void (FORM *, FORM_GROUP *)`
- [ ] `FindInFileFast` — `virtual bool (TESFile *)`
- [ ] `FinishLoadGame` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `GetAllForms` — `static auto () -> std::pair<BSTHashMap<std::uint32_t, TESForm *> *, std::reference_wrapper<BSReadWriteLock>>`
- [ ] `GetAllFormsByEditorID` — `static auto () -> std::pair<BSTHashMap<BSFixedString, TESForm *> *, std::reference_wrapper<BSReadWriteLock>>`
- [ ] `GetDangerous` — `virtual bool () const`
- [ ] `GetDelete` — `bool ()`
- [ ] `GetDescriptionOwnerFile` — `virtual TESFile *() const`
- [ ] `GetDesirability` — `virtual float (TBO_InstanceData *, const TESForm *) const`
- [ ] `GetFile` — `TESFile *(std::int32_t) const`
- [ ] `GetFilledSlots` — `virtual std::uint32_t () const`
- [ ] `GetFilledSlotsImpl` — `virtual std::uint32_t () const`
- [ ] `GetFormByEditorID` — `static TESForm *(const BSFixedString &)`
- [ ] `GetFormByEditorID` — `template: T *(const BSFixedString &)`
- [ ] `GetFormByID` — `static TESForm *(TESFormID)`
- [ ] `GetFormByID` — `template: T *(TESFormID)`
- [ ] `GetFormByNumericID` — `static TESForm *(std::uint32_t)`
- [ ] `GetFormCode` — `static std::uint32_t (ENUM_FORM_ID)`
- [ ] `GetFormCode` — `std::uint32_t () const`
- [ ] `GetFormDetailedString` — `virtual void (char *, std::uint32_t) const`
- [ ] `GetFormEditorID` — `virtual const char *() const`
- [ ] `GetFormEditorIDLength` — `virtual std::uint32_t () const`
- [ ] `GetFormEnumString` — `static std::span<FORM_ENUM_STRING, 159> ()`
- [ ] `GetFormFlags` — `std::uint32_t () const noexcept`
- [ ] `GetFormID` — `TESFormID () const noexcept`
- [ ] `GetFormType` — `ENUM_FORM_ID () const noexcept`
- [ ] `GetFormTypeFromString` — `static ENUM_FORM_ID (const char *)`
- [ ] `GetFormTypeString` — `const char *() const`
- [ ] `GetFormTypeString` — `static const char *(ENUM_FORM_ID)`
- [ ] `GetIgnoredBySandbox` — `virtual bool () const`
- [ ] `GetKnown` — `virtual bool () const`
- [ ] `GetLocalFormID` — `TESFormID ()`
- [ ] `GetMustUpdate` — `virtual bool () const`
- [ ] `GetObjectTemplate` — `virtual BGSMod::Template::Items *()`
- [ ] `GetObjectTypeName` — `virtual const char *() const`
- [ ] `GetObstacle` — `virtual bool () const`
- [ ] `GetOnLocalMap` — `virtual bool () const`
- [ ] `GetPlayable` — `virtual bool (const TBO_InstanceData *) const`
- [ ] `GetPreviewTransform` — `virtual BGSPreviewTransform *()`
- [ ] `GetRandomAnim` — `virtual bool () const`
- [ ] `GetRefCount` — `virtual std::uint32_t () const`
- [ ] `GetRevertFile` — `virtual TESFile *() const`
- [ ] `GetSavedFormType` — `virtual ENUM_FORM_ID () const`
- [ ] `GetSoundTagComponent` — `virtual BGSSoundTagComponent *()`
- [ ] `GetTextForParsedSubTag` — `virtual const char *(const BSFixedString &) const`
- [ ] `InitItemImpl` — `virtual void ()`
- [ ] `InitLoadGame` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `InitializeData` — `virtual void ()`
- [ ] `InitializeDataComponent` — `virtual void ()`
- [ ] `Is` — `bool (ENUM_FORM_ID) const noexcept`
- [ ] `Is` — `template: bool () const noexcept`
- [ ] `Is` — `template: bool (Args...) const noexcept`
- [ ] `IsActor` — `bool () const noexcept`
- [ ] `IsAlchemyItem` — `bool () const noexcept`
- [ ] `IsBoundObject` — `virtual bool () const`
- [ ] `IsCreated` — `bool () const noexcept`
- [ ] `IsDeleted` — `bool () noexcept`
- [ ] `IsDisabled` — `bool () noexcept`
- [ ] `IsFormTypeChild` — `virtual bool (std::uint8_t)`
- [ ] `IsHeadingMarker` — `virtual bool () const`
- [ ] `IsHeadtrackMarker` — `virtual bool () const`
- [ ] `IsInitialized` — `bool () const noexcept`
- [ ] `IsMagicItem` — `virtual bool () const`
- [ ] `IsNot` — `bool (ENUM_FORM_ID) const noexcept`
- [ ] `IsNot` — `template: bool (Args...) const noexcept`
- [ ] `IsObject` — `virtual bool () const`
- [ ] `IsParentForm` — `virtual bool ()`
- [ ] `IsParentFormTree` — `virtual bool ()`
- [ ] `IsPlayer` — `bool () const noexcept`
- [ ] `IsPlayerRef` — `bool () const noexcept`
- [ ] `IsReference` — `virtual TESObjectREFR *()`
- [ ] `IsReference` — `virtual const TESObjectREFR *() const`
- [ ] `IsWater` — `virtual bool () const`
- [ ] `IsWeapon` — `bool () const noexcept`
- [ ] `Load` — `virtual bool (TESFile *)`
- [ ] `LoadEdit` — `virtual bool (TESFile *)`
- [ ] `LoadGame` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `LoadObjectBound` — `virtual void (TESFile *)`
- [ ] `LoadPartial` — `virtual bool (TESFile *)`
- [ ] `LoadPreviewTransform` — `virtual void (TESFile *)`
- [ ] `LoopingActivate` — `virtual bool (TESObjectREFR *, TESObjectREFR *)`
- [ ] `QAvailableInGame` — `virtual bool () const`
- [ ] `QHasCurrents` — `virtual bool () const`
- [ ] `QIsLODLandObject` — `virtual bool () const`
- [ ] `RemoveChange` — `virtual void (std::uint32_t)`
- [ ] `Revert` — `virtual void (BGSLoadFormBuffer *)`
- [ ] `SaveGame` — `virtual void (BGSSaveFormBuffer *)`
- [ ] `SaveObjectBound` — `virtual void ()`
- [ ] `SavePreviewTransform` — `virtual void (CHUNK_ID)`
- [ ] `SetAltered` — `virtual void (bool)`
- [ ] `SetDelete` — `virtual void (bool)`
- [ ] `SetFormEditorID` — `virtual bool (const char *)`
- [ ] `SetFormID` — `virtual void (TESFormID, bool)`
- [ ] `SetInGameFormFlags` — `void (std::uint16_t, bool)`
- [ ] `SetOnLocalMap` — `virtual void (bool)`
- [ ] `SetTemporary` — `void ()`

### `RE::TESForm::FormSortFunc`

- [ ] `operator()` — `std::int32_t (const TESForm *, const TESForm *)`

### `std`

- [ ] `to_string` — `std::string (RE::ENUM_FORM_ID)`

### `std::formatter<RE::ENUM_FORM_ID, CharT>`

- [ ] `format` — `template: auto (RE::ENUM_FORM_ID, FormatContext &)`

</details>

<details>
<summary><code>RE/T/TESFormDeleteEvent.h</code></summary>

## [`RE/T/TESFormDeleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFormDeleteEvent.h)

### `RE::TESFormDeleteEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESFormDeleteEvent> *()`

</details>

<details>
<summary><code>RE/T/TESFullName.h</code></summary>

## [`RE/T/TESFullName.h`](../native/lib/commonlibf4/include/RE/T/TESFullName.h)

### `RE::TESFullName`

- [ ] `GetFullName` — `static std::string_view (const TESForm &, bool)`
- [ ] `GetFullName` — `virtual const char *() const`
- [ ] `GetFullNameLength` — `virtual std::uint32_t () const`
- [ ] `GetSparseFullNameMap` — `static auto () -> BSTHashMap<const TESForm *, BGSLocalizedString> &`
- [ ] `SetFullName` — `static void (TESForm &, std::string_view)`

</details>

<details>
<summary><code>RE/T/TESFurniture.h</code></summary>

## [`RE/T/TESFurniture.h`](../native/lib/commonlibf4/include/RE/T/TESFurniture.h)

### `RE::TESFurniture`

- [ ] `GetContainer` — `TESContainer *()`

</details>

<details>
<summary><code>RE/T/TESFurnitureEvent.h</code></summary>

## [`RE/T/TESFurnitureEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFurnitureEvent.h)

### `RE::TESFurnitureEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESFurnitureEvent> *()`
- [ ] `IsEnter` — `bool () const noexcept`
- [ ] `IsExit` — `bool () const noexcept`

</details>

<details>
<summary><code>RE/T/TESGlobal.h</code></summary>

## [`RE/T/TESGlobal.h`](../native/lib/commonlibf4/include/RE/T/TESGlobal.h)

### `RE::TESGlobal`

- [ ] `GetValue` — `float () const noexcept`

</details>

<details>
<summary><code>RE/T/TESGrass.h</code></summary>

## [`RE/T/TESGrass.h`](../native/lib/commonlibf4/include/RE/T/TESGrass.h)

### `RE::TESGrass`

- [ ] `GetColorRange` — `virtual float () const`
- [ ] `GetDensity` — `virtual std::int8_t () const`
- [ ] `GetDistanceFromWaterLevel` — `virtual std::uint16_t () const`
- [ ] `GetFitToSlope` — `virtual bool () const`
- [ ] `GetHeightRange` — `virtual float () const`
- [ ] `GetMaxSlope` — `virtual float () const`
- [ ] `GetMaxSlopeDegrees` — `virtual std::int8_t () const`
- [ ] `GetMinSlope` — `virtual float () const`
- [ ] `GetMinSlopeDegrees` — `virtual std::int8_t () const`
- [ ] `GetPositionRange` — `virtual float () const`
- [ ] `GetUnderwaterState` — `virtual GRASS_WATER_STATE () const`
- [ ] `GetUniformScaling` — `virtual bool () const`
- [ ] `GetVertexLighting` — `virtual bool () const`
- [ ] `GetWavePeriod` — `virtual float () const`
- [ ] `SetColorRange` — `virtual bool (float)`
- [ ] `SetDensity` — `virtual bool (std::int8_t)`
- [ ] `SetDistanceFromWaterLevel` — `virtual void (const std::uint16_t)`
- [ ] `SetFitToSlope` — `virtual void (bool) const`
- [ ] `SetHeightRange` — `virtual bool (float)`
- [ ] `SetMaxSlopeDegrees` — `virtual bool (std::int8_t)`
- [ ] `SetMinSlopeDegrees` — `virtual bool (std::int8_t)`
- [ ] `SetPositionRange` — `virtual bool (float)`
- [ ] `SetUnderwaterState` — `virtual void (const GRASS_WATER_STATE)`
- [ ] `SetUniformScaling` — `virtual void (bool)`
- [ ] `SetVertexLighting` — `virtual void (bool)`
- [ ] `SetWavePeriod` — `virtual bool (float)`

</details>

<details>
<summary><code>RE/T/TESHarvestEvent.h</code></summary>

## [`RE/T/TESHarvestEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHarvestEvent.h)

### `RE::TESHarvestEvent::ItemHarvested`

- [ ] `GetEventSource` — `static BSTEventSource<ItemHarvested> *()`

</details>

<details>
<summary><code>RE/T/TESHealthForm.h</code></summary>

## [`RE/T/TESHealthForm.h`](../native/lib/commonlibf4/include/RE/T/TESHealthForm.h)

### `RE::TESHealthForm`

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `GetFormHealth` — `static std::uint32_t (const TESForm *, const TBO_InstanceData *)`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/T/TESHitEvent.h</code></summary>

## [`RE/T/TESHitEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHitEvent.h)

### `RE::TESHitEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESHitEvent> *()`

</details>

<details>
<summary><code>RE/T/TESIdleForm.h</code></summary>

## [`RE/T/TESIdleForm.h`](../native/lib/commonlibf4/include/RE/T/TESIdleForm.h)

### `RE::TESIdleForm`

- [ ] `CheckConditions` — `bool (TESObjectREFR *, TESObjectREFR *, bool)`

</details>

<details>
<summary><code>RE/T/TESInitScriptEvent.h</code></summary>

## [`RE/T/TESInitScriptEvent.h`](../native/lib/commonlibf4/include/RE/T/TESInitScriptEvent.h)

### `RE::TESInitScriptEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESInitScriptEvent> *()`

</details>

<details>
<summary><code>RE/T/TESLeveledList.h</code></summary>

## [`RE/T/TESLeveledList.h`](../native/lib/commonlibf4/include/RE/T/TESLeveledList.h)

### `RE::TESLeveledList`

- [ ] `AddLeveledObject` — `LEVELED_OBJECT *(std::uint16_t, std::uint16_t, std::int8_t, TESForm *, ContainerItemExtra *)`
- [ ] `CalculateCurrentFormList` — `void (std::uint16_t, std::uint16_t, BSScrapArray<CALCED_OBJECT> &, LeveledListAllBelowForce, bool, INSTANCE_FILTER *, const char *)`
- [ ] `CalculateCurrentFormListForRef` — `void (TESObjectREFR *, BSScrapArray<CALCED_OBJECT> &, bool)`
- [ ] `GetCanContainFormsOfType` — `virtual bool (ENUM_FORM_ID) const`
- [ ] `GetChanceNone` — `virtual std::int8_t ()`
- [ ] `GetMaxLevelDifference` — `virtual std::int32_t ()`
- [ ] `GetMultCalc` — `virtual bool ()`
- [ ] `GetOverrideName` — `virtual const char *()`
- [ ] `GetUseAll` — `bool ()`

</details>

<details>
<summary><code>RE/T/TESLoadGameEvent.h</code></summary>

## [`RE/T/TESLoadGameEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLoadGameEvent.h)

### `RE::TESLoadGameEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESLoadGameEvent> *()`

</details>

<details>
<summary><code>RE/T/TESLocationClearedEvent.h</code></summary>

## [`RE/T/TESLocationClearedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLocationClearedEvent.h)

### `RE::TESLocationClearedEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESLocationClearedEvent> *()`

</details>

<details>
<summary><code>RE/T/TESMagicEffectApplyEvent.h</code></summary>

## [`RE/T/TESMagicEffectApplyEvent.h`](../native/lib/commonlibf4/include/RE/T/TESMagicEffectApplyEvent.h)

### `RE::TESMagicEffectApplyEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESMagicEffectApplyEvent> *()`

</details>

<details>
<summary><code>RE/T/TESModel.h</code></summary>

## [`RE/T/TESModel.h`](../native/lib/commonlibf4/include/RE/T/TESModel.h)

### `RE::TESModel`

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `GetAsModelMaterialSwap` — `virtual BGSModelMaterialSwap *()`
- [ ] `GetModel` — `virtual const char *() const`
- [ ] `InitializeDataComponent` — `virtual void ()`
- [ ] `SetModel` — `virtual void (const char *)`

</details>

<details>
<summary><code>RE/T/TESNPC.h</code></summary>

## [`RE/T/TESNPC.h`](../native/lib/commonlibf4/include/RE/T/TESNPC.h)

### `RE::TESNPC`

- [ ] `AddPerk` — `bool (BGSPerk *, std::int8_t)`
- [ ] `AddPerks` — `bool (const std::vector<BGSPerk *> &, std::int8_t)`
- [ ] `ContainsKeyword` — `bool (std::string_view) const`
- [ ] `CopyPerkRankArray` — `void (const std::vector<PerkRankData> &)`
- [ ] `GetAlternateHeadPartListMap` — `static BSTHashMap<const TESNPC *, BSTArray<BGSHeadPart *>> &()`
- [ ] `GetFacialBoneMorphIntensity` — `float ()`
- [ ] `GetHeadParts` — `std::span<BGSHeadPart *> (bool) const`
- [ ] `GetPerkIndex` — `std::optional<std::uint32_t> (BGSPerk *) const`
- [ ] `GetRootFaceNPC` — `TESNPC *() noexcept`
- [ ] `GetRootFaceNPC` — `const TESNPC *() const noexcept`
- [ ] `GetSex` — `SEX () noexcept`
- [ ] `GetShortName` — `const char *() noexcept`
- [ ] `GetSpellList` — `TESSpellList::SpellData *()`
- [ ] `HasApplicableKeywordString` — `bool (std::string_view) const`
- [ ] `IsInFaction` — `bool (const TESFaction *)`
- [ ] `RemovePerks` — `bool (const std::vector<BGSPerk *> &)`
- [ ] `SetHairColor` — `void (BGSColorForm *)`
- [ ] `UsingAlternateHeadPartList` — `bool () const`

</details>

<details>
<summary><code>RE/T/TESObject.h</code></summary>

## [`RE/T/TESObject.h`](../native/lib/commonlibf4/include/RE/T/TESObject.h)

### `RE::TESObject`

- [ ] `Clone3D` — `virtual void (TESObjectREFR *, NiPointer<NiAVObject> &, bool)`
- [ ] `DecRef` — `virtual std::uint32_t ()`
- [ ] `GetWaterType` — `virtual TESWaterForm *() const`
- [ ] `IncRef` — `virtual std::uint32_t ()`
- [ ] `IsAutoCalc` — `virtual bool () const`
- [ ] `IsBoundAnimObject` — `virtual bool ()`
- [ ] `IsMarker` — `virtual bool ()`
- [ ] `IsOcclusionMarker` — `virtual bool ()`
- [ ] `LoadGraphics` — `virtual NiAVObject *(TESObjectREFR *)`
- [ ] `ReplaceModel` — `virtual bool ()`
- [ ] `SetAutoCalc` — `virtual void (bool)`
- [ ] `UnClone3D` — `virtual void (TESObjectREFR *)`

</details>

<details>
<summary><code>RE/T/TESObjectARMO.h</code></summary>

## [`RE/T/TESObjectARMO.h`](../native/lib/commonlibf4/include/RE/T/TESObjectARMO.h)

### `RE::TESObjectARMO`

- [ ] `Protects` — `bool (const ActorValueInfo *, bool)`

</details>

<details>
<summary><code>RE/T/TESObjectCELL.h</code></summary>

## [`RE/T/TESObjectCELL.h`](../native/lib/commonlibf4/include/RE/T/TESObjectCELL.h)

### `RE::TESObjectCELL`

- [ ] `AttatchReference3D` — `void (TESObjectREFR *, bool, bool)`
- [ ] `ForEachReference` — `void (std::function<BSContainer::ForEachResult (TESObjectREFR *)>)`
- [ ] `ForEachReferenceInRange` — `void (const NiPoint3 &, float, std::function<BSContainer::ForEachResult (TESObjectREFR *)>)`
- [ ] `GetCantWaitHere` — `bool ()`
- [ ] `GetCoordinates` — `EXTERIOR_DATA *() const`
- [ ] `GetDataX` — `std::int32_t ()`
- [ ] `GetDataY` — `std::int32_t ()`
- [ ] `GetEncounterZone` — `BGSEncounterZone *() const`
- [ ] `GetLocation` — `BGSLocation *() const`
- [ ] `GetOwner` — `TESForm *()`
- [ ] `GetRegionList` — `TESRegionList *(bool)`
- [ ] `GetWaterType` — `TESWaterForm *() const noexcept`
- [ ] `GetbhkWorld` — `bhkWorldM *() const`
- [ ] `HasWater` — `bool () const noexcept`
- [ ] `IsAttached` — `bool () const noexcept`
- [ ] `IsExterior` — `bool () const noexcept`
- [ ] `IsInterior` — `bool () const noexcept`
- [ ] `Pick` — `NiAVObject *(bhkPickData &)`
- [ ] `RemoveReference` — `void (TESObjectREFR *)`
- [ ] `SetCullCellMarkers` — `void (bool)`
- [ ] `UpdateAllDecals` — `void ()`
- [ ] `UpdateAllRefsLoaded` — `void ()`

</details>

<details>
<summary><code>RE/T/TESObjectLoadedEvent.h</code></summary>

## [`RE/T/TESObjectLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESObjectLoadedEvent.h)

### `RE::TESObjectLoadedEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESObjectLoadedEvent> *()`

</details>

<details>
<summary><code>RE/T/TESObjectMISC.h</code></summary>

## [`RE/T/TESObjectMISC.h`](../native/lib/commonlibf4/include/RE/T/TESObjectMISC.h)

### `RE::TESObjectMISC`

- [ ] `IsLooseMod` — `bool () const noexcept`
- [ ] `LoadImpl` — `virtual void (TESFile *, CHUNK_ID)`
- [ ] `SaveImpl` — `virtual void ()`

</details>

<details>
<summary><code>RE/T/TESObjectREFR.h</code></summary>

## [`RE/T/TESObjectREFR.h`](../native/lib/commonlibf4/include/RE/T/TESObjectREFR.h)

### `RE::TESObjectREFR`

- [ ] `ActivateRef` — `bool (TESObjectREFR *, TESBoundObject *, std::int32_t, bool, bool, bool)`
- [ ] `AddDynamicIdleCRC` — `virtual void (std::uint32_t)`
- [ ] `AddInventoryItem` — `void (TESBoundObject *, BSTSmartPointer<ExtraDataList>, std::uint32_t, TESObjectREFR *, const INSTANCE_FILTER *, TESObjectREFR *)`
- [ ] `AddKeyword` — `void (BGSKeyword *)`
- [ ] `AddLockChange` — `void ()`
- [x] `AddObjectToContainer` — `virtual void (TESBoundObject *, BSTSmartPointer<ExtraDataList>, std::int32_t, TESObjectREFR *, ITEM_REMOVE_REASON)`
- [ ] `AddWornItem` — `virtual bool (TESBoundObject *, BSTSmartPointer<ExtraDataList>, std::int32_t, bool, BGSEquipIndex)`
- [ ] `AddWornOutfitImpl` — `virtual void (BGSOutfit *, bool)`
- [ ] `AdjustItemWeight` — `virtual float (TESBoundObject &, const BGSInventoryItem::Stack &, float, bool *)`
- [ ] `ApplyArtObject` — `ModelReferenceEffect *(BGSArtObject *, float, TESObjectREFR *, bool, bool, NiAVObject *, bool)`
- [ ] `ApplyCurrent` — `virtual bool (float, const hkVector4f &, const hkVector4f &)`
- [ ] `ApplyEffectShader` — `ShaderReferenceEffect *(TESEffectShader *, float, TESObjectREFR *, bool, bool, NiAVObject *, bool)`
- [ ] `ApplyMovementDelta` — `virtual void (float, const NiPoint3A &, const NiPoint3 &)`
- [ ] `AttachWeapon` — `virtual void (const BGSObjectInstanceT<TESObjectWEAP> &, BGSEquipIndex)`
- [ ] `CanBeMoved` — `bool ()`
- [ ] `CheckAndFixSkinAndBoneOrder` — `virtual bool (NiNode &)`
- [ ] `CheckForCurrentAliasPackage` — `virtual TESPackage *()`
- [ ] `ClampToGround` — `virtual bool ()`
- [ ] `ClearAll3DUpdateFlags` — `virtual void ()`
- [ ] `CollectPickNodes` — `virtual void ()`
- [ ] `CreateInventoryList` — `virtual void (const TESContainer *)`
- [ ] `DestroyInventoryList` — `virtual void ()`
- [ ] `DetachHavok` — `virtual bool (NiAVObject *)`
- [ ] `Disable` — `virtual void ()`
- [ ] `DoMoveToHigh` — `virtual void ()`
- [ ] `DoTrap` — `virtual void (TrapData &)`
- [ ] `DoTrap` — `virtual void (TrapEntry *, TargetEntry *)`
- [ ] `DoesFloat` — `virtual bool () const`
- [ ] `Enable` — `void (bool)`
- [ ] `FadeCurrentDialogue` — `virtual void ()`
- [ ] `FindAndWriteStackDataForInventoryItem` — `void (TESBoundObject *, BGSInventoryItem::StackDataCompareFunctor &, BGSInventoryItem::StackDataWriteFunctor &, bool (*)(TESBoundObject *, TESBoundObject *), bool)`
- [ ] `FindReferenceFor3D` — `static TESObjectREFR *(const NiAVObject *)`
- [ ] `ForceEditorLocation` — `virtual void (BGSLocation *)`
- [ ] `Get3D` — `virtual NiAVObject *() const`
- [ ] `Get3D` — `virtual NiAVObject *(bool) const`
- [ ] `GetActorCause` — `virtual ActorCause *() const`
- [ ] `GetActorHeightOrRefBound` — `virtual float () const`
- [ ] `GetActorWidthOrRefDiameter` — `virtual float () const`
- [ ] `GetAllowPromoteToPersistent` — `virtual bool () const`
- [ ] `GetBehaviorRootData` — `virtual bool (bool, BSScrapArray<BGSBehaviorRootData> &) const`
- [ ] `GetBehaviorRootNameOverrides` — `virtual bool (BSScrapArray<BSFixedString> &) const`
- [ ] `GetBehaviorRootNameReplacement` — `virtual bool (BSFixedString &) const`
- [ ] `GetBiped` — `virtual const BSTSmartPointer<BipedAnim> &() const`
- [ ] `GetBiped` — `virtual const BSTSmartPointer<BipedAnim> &(bool) const`
- [ ] `GetBoundMax` — `virtual NiPoint3 () const`
- [ ] `GetBoundMin` — `virtual NiPoint3 () const`
- [ ] `GetCurrent3D` — `virtual NiAVObject *() const`
- [ ] `GetCurrentBiped` — `virtual const BSTSmartPointer<BipedAnim> &() const`
- [ ] `GetCurrentLocation` — `BGSLocation *() const`
- [ ] `GetCurrentScene` — `virtual BGSScene *() const`
- [ ] `GetDecalGroup` — `virtual BGSDecalGroup *() const`
- [ ] `GetDisplayFullName` — `const char *()`
- [ ] `GetDistanceFromPoint` — `float (const NiPoint3 &) const`
- [ ] `GetDistanceFromReference` — `float (const TESObjectREFR *, bool, bool) const`
- [ ] `GetDistanceSqFromPoint` — `float (const NiPoint3 &) const`
- [ ] `GetDistanceSqFromReference` — `float (const TESObjectREFR *, bool, bool, bool) const`
- [ ] `GetEditorDead` — `bool () const`
- [ ] `GetEditorLocation` — `virtual BGSLocation *() const`
- [ ] `GetEditorLocation` — `virtual bool (NiPoint3 &, NiPoint3 &, TESForm *&, TESForm *)`
- [ ] `GetExclusiveBranch` — `virtual BGSDialogueBranch *() const`
- [ ] `GetFaceNode` — `virtual BSFaceGenNiNode *()`
- [ ] `GetFaceNodeSkinned` — `virtual BSFaceGenNiNode *()`
- [ ] `GetFullLODRef` — `virtual bool () const`
- [ ] `GetFullyLoaded3D` — `virtual NiAVObject *() const`
- [ ] `GetGoldAmount` — `std::int64_t ()`
- [ ] `GetHandle` — `ObjectRefHandle ()`
- [ ] `GetHasOwner` — `bool ()`
- [ ] `GetInventoryObjectCount` — `std::uint32_t (const TESBoundObject *)`
- [x] `GetItemCount` — `bool (uint32_t &, TESForm *, bool)`
- [ ] `GetLinearVelocity` — `virtual void (NiPoint3 &) const`
- [ ] `GetLinkedRef` — `TESObjectREFR *(BGSKeyword *)`
- [ ] `GetLock` — `REFR_LOCK *()`
- [ ] `GetLookingAtLocation` — `virtual NiPoint3 () const`
- [ ] `GetMagicCaster` — `virtual MagicCaster *(MagicSystem::CastingSource)`
- [ ] `GetMagicTarget` — `virtual MagicTarget *()`
- [ ] `GetMapMarkerData` — `MapMarkerData *()`
- [ ] `GetObjectCenter` — `void (NiPoint3 &)`
- [ ] `GetObjectReference` — `TESBoundObject *() const noexcept`
- [ ] `GetOwner` — `TESForm *()`
- [ ] `GetParentCell` — `TESObjectCELL *() const noexcept`
- [ ] `GetPhysicsTransform` — `virtual void (NiTransform &) const`
- [ ] `GetPosition` — `NiPoint3 () const noexcept`
- [ ] `GetPositionX` — `float () const noexcept`
- [ ] `GetPositionY` — `float () const noexcept`
- [ ] `GetPositionZ` — `float () const noexcept`
- [ ] `GetPreviousDynamicIdleCRCS` — `virtual void (std::uint32_t *, std::uint32_t) const`
- [ ] `GetRelevantWaterHeight` — `float ()`
- [ ] `GetSaveParentCell` — `virtual TESObjectCELL *() const`
- [ ] `GetSequencer` — `virtual BGSAnimationSequencer *() const`
- [ ] `GetStartingAngle` — `virtual NiPoint3 ()`
- [ ] `GetStartingLocation` — `virtual NiPoint3 ()`
- [ ] `GetTESModel` — `virtual TESModel *() const`
- [ ] `GetTemplateActorBase` — `virtual TESActorBase *()`
- [ ] `GetVisualsRace` — `virtual TESRace *() const`
- [ ] `GetWeightInContainer` — `float ()`
- [ ] `HasContainer` — `BaseFormComponent *()`
- [ ] `HasKeywordHelper` — `virtual bool (const BGSKeyword *, const TBO_InstanceData *) const`
- [ ] `InitDefaultWornImpl` — `virtual void (bool, bool)`
- [ ] `InitHavok` — `virtual void ()`
- [ ] `InitNonNPCAnimation` — `virtual bool (NiNode &)`
- [ ] `Is3rdPersonVisible` — `virtual bool () const`
- [ ] `IsAnOwner` — `bool (Actor *, bool, bool)`
- [ ] `IsChild` — `virtual bool () const`
- [ ] `IsCrimeToActivate` — `bool ()`
- [ ] `IsDead` — `virtual bool (bool) const`
- [ ] `IsDecalRef` — `bool ()`
- [ ] `IsExplosion` — `virtual Explosion *()`
- [ ] `IsExplosion` — `virtual const Explosion *() const`
- [ ] `IsInWater` — `bool ()`
- [ ] `IsLeveledCreature` — `bool ()`
- [ ] `IsMarker` — `bool ()`
- [ ] `IsProjectile` — `virtual Projectile *()`
- [ ] `IsProjectile` — `virtual const Projectile *() const`
- [ ] `IsReadyForAttach` — `virtual bool (const IO_TASK_PRIORITY &) const`
- [ ] `IsTalking` — `virtual bool () const`
- [ ] `Load3D` — `virtual NiAVObject *(bool)`
- [ ] `MarkAsDeleted` — `void ()`
- [ ] `ModifyAnimationUpdateData` — `virtual void (BSAnimationUpdateData &)`
- [ ] `MoveHavok` — `virtual void (bool)`
- [ ] `MoveRefToNewSpace` — `void (TESObjectCELL *, TESWorldSpace *)`
- [ ] `OnAddCellPerformQueueReference` — `virtual bool (TESObjectCELL &) const`
- [ ] `OnHeadInitialized` — `virtual void ()`
- [ ] `PauseCurrentDialogue` — `virtual void ()`
- [ ] `PopulateGraphProjectsToLoad` — `virtual bool (const NiAVObject *, BSScrapArray<BSStaticStringT<260>> &) const`
- [ ] `PostRemoveWornObject` — `virtual void (const BGSObjectInstance &, const BGSEquipSlot *)`
- [ ] `PreModelLoaderQueueing` — `virtual void ()`
- [ ] `Predestroy` — `virtual void ()`
- [ ] `ProcessInWater` — `virtual bool (hknpBodyId, float, float)`
- [ ] `QCanUpdateSync` — `virtual bool () const`
- [ ] `RebuildBendableSpline` — `void (bool, NiAVObject *)`
- [ ] `Release3DRelatedData` — `virtual void ()`
- [ ] `RemoveAllObjectsWorn` — `virtual void ()`
- [ ] `RemoveItem` — `virtual ObjectRefHandle (RemoveItemData &)`
- [ ] `RemoveKeyword` — `void (BGSKeyword *)`
- [ ] `RemoveWeapon` — `virtual void (const BGSObjectInstanceT<TESObjectWEAP> &, BGSEquipIndex, bool)`
- [ ] `ResetInventory` — `virtual void (bool)`
- [ ] `ResumeCurrentDialogue` — `virtual void ()`
- [ ] `SaveGameTest` — `virtual void ()`
- [ ] `SendContainerChangedEvent` — `virtual void (const TESObjectREFR *, const TESObjectREFR *, const TESBoundObject *, std::int32_t, std::uint32_t, std::uint16_t) const`
- [ ] `Set3D` — `virtual void (NiAVObject *, bool)`
- [ ] `Set3DUpdateFlag` — `virtual void (RESET_3D_FLAGS)`
- [ ] `SetActionComplete` — `virtual void (bool)`
- [ ] `SetActorCause` — `virtual void (ActorCause *)`
- [ ] `SetAngleOnReference` — `void (const NiPoint3 &)`
- [ ] `SetBiped` — `virtual void (const BSTSmartPointer<BipedAnim> &)`
- [ ] `SetCurrentScene` — `virtual void (BGSScene *)`
- [ ] `SetDialoguewithPlayer` — `virtual bool (bool, bool, TESTopicInfo *)`
- [ ] `SetDisplayGeometry` — `virtual void (bool)`
- [ ] `SetEquipStateLocked` — `virtual void (TESBoundObject *, bool)`
- [ ] `SetExclusiveBranch` — `virtual void (BGSDialogueBranch *)`
- [ ] `SetFullLODRef` — `virtual void (bool)`
- [ ] `SetLinkedRef` — `void (TESObjectREFR *, BGSKeyword *)`
- [ ] `SetLocationOnReference` — `void (const NiPoint3 &)`
- [ ] `SetMovementComplete` — `virtual void (bool)`
- [ ] `SetObjectReference` — `virtual void (TESBoundObject *)`
- [ ] `SetParentCell` — `virtual void (TESObjectCELL *)`
- [ ] `SetRunsInLow` — `virtual void (bool)`
- [ ] `SetScale` — `void (float)`
- [ ] `SetStartingPosition` — `virtual void (const NiPoint3 &)`
- [ ] `SetTemplateActorBase` — `virtual void (TESActorBase *)`
- [ ] `SetWantsDelete` — `void (bool)`
- [ ] `ShouldBackgroundClone` — `virtual bool () const`
- [ ] `ShouldPerformRevert` — `virtual bool () const`
- [ ] `ShouldSaveAnimationOnSaving` — `virtual bool () const`
- [ ] `ShouldSaveAnimationOnUnloading` — `virtual bool () const`
- [ ] `StopCurrentDialogue` — `virtual void (bool)`
- [ ] `TryChangeSkyCellActorsProcessLevel` — `virtual bool ()`
- [ ] `TryMoveToMiddleLow` — `virtual void ()`
- [ ] `TryUpdateActorLastSeenTime` — `virtual void ()`
- [ ] `UnequipArmorFromSlot` — `virtual void (BIPED_OBJECT, bool)`
- [ ] `Update3DPosition` — `virtual void (bool)`
- [ ] `UpdateAnimation` — `virtual void (float)`
- [ ] `UpdateDynamicNavmesh` — `void (bool)`
- [ ] `UpdateInDialogue` — `virtual bool (DialogueResponse *, bool)`
- [ ] `UpdateRefLight` — `virtual void (float)`
- [ ] `UpdateReference3D` — `void ()`
- [ ] `UpdateSoundCallBack` — `virtual void (bool)`

</details>

<details>
<summary><code>RE/T/TESObjectWEAP.h</code></summary>

## [`RE/T/TESObjectWEAP.h`](../native/lib/commonlibf4/include/RE/T/TESObjectWEAP.h)

### `RE::TESObjectWEAP`

- [ ] `GetMeleeAttackSpeed` — `MELEE_ATTACK_SPEED ()`
- [ ] `GetMeleeAttackSpeedLabel` — `static const char *(MELEE_ATTACK_SPEED)`
- [ ] `IsBoundWeapon` — `bool () const`
- [ ] `IsEmbeddedWeapon` — `bool () const`
- [ ] `IsGunWeapon` — `bool () const`
- [ ] `IsMeleeWeapon` — `bool () const`
- [ ] `IsOneHandedWeapon` — `bool () const`
- [ ] `IsRangedWeapon` — `bool () const`
- [ ] `IsThrownWeapon` — `bool () const`
- [ ] `IsTwoHandedWeapon` — `bool () const`

</details>

<details>
<summary><code>RE/T/TESPackage.h</code></summary>

## [`RE/T/TESPackage.h`](../native/lib/commonlibf4/include/RE/T/TESPackage.h)

### `RE::TESPackage`

- [ ] `IsActorAtLocation` — `virtual bool (Actor *, bool, float, bool)`
- [ ] `IsActorAtRefTarget` — `virtual bool (Actor *, std::int32_t)`
- [ ] `IsActorAtSecondLocation` — `virtual bool (Actor *, Actor *, bool, float, bool)`
- [ ] `IsPackageOwner` — `virtual bool (Actor *)`
- [ ] `IsTargetAtLocation` — `virtual bool (Actor *, std::int32_t)`

</details>

<details>
<summary><code>RE/T/TESQuest.h</code></summary>

## [`RE/T/TESQuest.h`](../native/lib/commonlibf4/include/RE/T/TESQuest.h)

### `RE::TESQuest`

- [ ] `GetAliasedRef` — `ObjectRefHandle *(ObjectRefHandle *, std::uint32_t)`
- [ ] `SetStage` — `bool (std::uint16_t)`

</details>

<details>
<summary><code>RE/T/TESRaceForm.h</code></summary>

## [`RE/T/TESRaceForm.h`](../native/lib/commonlibf4/include/RE/T/TESRaceForm.h)

### `RE::TESRaceForm`

- [ ] `GetFormRace` — `TESRace *() const noexcept`
- [ ] `SetFormRace` — `void (TESRace *) noexcept`
- [ ] `SwitchRace` — `virtual bool (TESRace *)`

</details>

<details>
<summary><code>RE/T/TESRegion.h</code></summary>

## [`RE/T/TESRegion.h`](../native/lib/commonlibf4/include/RE/T/TESRegion.h)

### `RE::TESRegion`

- [ ] `Validate` — `virtual bool ()`

</details>

<details>
<summary><code>RE/T/TESRegionData.h</code></summary>

## [`RE/T/TESRegionData.h`](../native/lib/commonlibf4/include/RE/T/TESRegionData.h)

### `RE::TESRegionData`

- [ ] `Blend` — `virtual TESRegionData *()`
- [ ] `BlendInto` — `virtual void (const TESRegionData *, std::uint32_t)`
- [ ] `Copy` — `virtual TESRegionData *()`
- [ ] `GetID` — `virtual REGION_DATA_ID ()`
- [ ] `Initialize` — `virtual void (TESRegion *)`
- [ ] `LoadRegionData` — `virtual bool (REGION_DATA_BASE *)`
- [ ] `Validate` — `virtual bool ()`

</details>

<details>
<summary><code>RE/T/TESResponse.h</code></summary>

## [`RE/T/TESResponse.h`](../native/lib/commonlibf4/include/RE/T/TESResponse.h)

### `RE::TESResponse`

- [ ] `GetResponseText` — `const char *()`
- [ ] `GetSpeakerIdle` — `TESIdleForm *()`

</details>

<details>
<summary><code>RE/T/TESSpellList.h</code></summary>

## [`RE/T/TESSpellList.h`](../native/lib/commonlibf4/include/RE/T/TESSpellList.h)

### `RE::TESSpellList`

- [ ] `AddSpell` — `bool (TESForm *)`

### `RE::TESSpellList::SpellData`

- [ ] `AddLevSpells` — `bool (const std::vector<TESLevSpell *> &)`
- [ ] `AddSpells` — `bool (const std::vector<SpellItem *> &)`
- [ ] `CopySpellList` — `void (const std::vector<SpellItem *> &)`
- [ ] `CopySpellList` — `void (const std::vector<TESLevSpell *> &)`
- [ ] `GetIndex` — `std::optional<std::uint32_t> (const SpellItem *) const`
- [ ] `GetIndex` — `std::optional<std::uint32_t> (const TESLevSpell *) const`
- [ ] `RemoveLevSpells` — `bool (const std::vector<TESLevSpell *> &)`
- [ ] `RemoveSpells` — `bool (const std::vector<SpellItem *> &)`

</details>

<details>
<summary><code>RE/T/TESSwitchRaceCompleteEvent.h</code></summary>

## [`RE/T/TESSwitchRaceCompleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESSwitchRaceCompleteEvent.h)

### `RE::TESSwitchRaceCompleteEvent`

- [ ] `GetEventSource` — `static BSTEventSource<TESSwitchRaceCompleteEvent> *()`

</details>

<details>
<summary><code>RE/T/TESTexture.h</code></summary>

## [`RE/T/TESTexture.h`](../native/lib/commonlibf4/include/RE/T/TESTexture.h)

### `RE::TESTexture`

- [ ] `ClearDataComponent` — `virtual void ()`
- [ ] `CopyComponent` — `virtual void (BaseFormComponent *)`
- [ ] `GetAsNormalFile` — `virtual const char *(BSString &) const`
- [ ] `GetDefaultPath` — `virtual const char *() const`
- [ ] `GetMaxAllowedSize` — `virtual std::uint32_t ()`
- [ ] `InitializeDataComponent` — `virtual void ()`

</details>

<details>
<summary><code>RE/T/TESTexture1024.h</code></summary>

## [`RE/T/TESTexture1024.h`](../native/lib/commonlibf4/include/RE/T/TESTexture1024.h)

### `RE::TESTexture1024`

- [ ] `GetMaxAllowedSize` — `virtual std::uint32_t ()`

</details>

<details>
<summary><code>RE/T/TESTopic.h</code></summary>

## [`RE/T/TESTopic.h`](../native/lib/commonlibf4/include/RE/T/TESTopic.h)

### `RE::TESTopic`

- [ ] `InitDialogueItem` — `bool (DialogueItem &, TESObjectREFR *, TESObjectREFR *, TESTopicInfo *, TESTopic *, BSSimpleList<DialogueItem *> *)`

</details>

<details>
<summary><code>RE/T/TESTopicInfo.h</code></summary>

## [`RE/T/TESTopicInfo.h`](../native/lib/commonlibf4/include/RE/T/TESTopicInfo.h)

### `RE::TESTopicInfo`

- [ ] `GetChallengeLevel` — `CHARISMA_CHALLENGE_DIFFICULTY ()`
- [ ] `GetParentInfoGroup` — `TESTopicInfo *()`
- [ ] `GetScene` — `BGSScene *()`
- [ ] `GetSpeaker` — `TESActorBase *()`
- [ ] `GetSuccessLevel` — `CHARISMA_CHALLENGE_SUCCESS ()`
- [ ] `IsEndRunningScene` — `bool () const noexcept`
- [ ] `IsForceGreet` — `bool () const noexcept`
- [ ] `IsRandom` — `bool () const noexcept`
- [ ] `IsRandomEnd` — `bool () const noexcept`
- [ ] `IsSayOnce` — `bool () const noexcept`
- [ ] `IsStartSceneOnEnd` — `bool () const noexcept`
- [ ] `StartScene` — `void (TESObjectREFR *)`
- [ ] `StartSceneOnEnd` — `BGSScene *(BSPointerHandle<TESObjectREFR, BSUntypedPointerHandle<21, 5>>)`

</details>

<details>
<summary><code>RE/T/TESValueForm.h</code></summary>

## [`RE/T/TESValueForm.h`](../native/lib/commonlibf4/include/RE/T/TESValueForm.h)

### `RE::TESValueForm`

- [ ] `GetFormValue` — `static std::uint32_t (const TESForm *, const TBO_InstanceData *)`
- [ ] `GetFormValue` — `std::int32_t () const noexcept`
- [ ] `SetFormValue` — `static void (TESForm &, std::int32_t)`

</details>

<details>
<summary><code>RE/T/TESWeightForm.h</code></summary>

## [`RE/T/TESWeightForm.h`](../native/lib/commonlibf4/include/RE/T/TESWeightForm.h)

### `RE::TESWeightForm`

- [ ] `GetFormWeight` — `float () const noexcept`
- [ ] `GetFormWeight` — `static float (const TESForm *, const TBO_InstanceData *)`
- [ ] `SetFormWeight` — `void (float) noexcept`

</details>

<details>
<summary><code>RE/T/TESWorldSpace.h</code></summary>

## [`RE/T/TESWorldSpace.h`](../native/lib/commonlibf4/include/RE/T/TESWorldSpace.h)

### `RE::TESWorldSpace`

- [ ] `AdjustMapMarkerCoord` — `void (NiPoint3 *, bool)`
- [ ] `GetParentWorld` — `TESWorldSpace *(PARENT_USE_FLAG) const noexcept`
- [ ] `GetSkyCell` — `TESObjectCELL *() const`
- [ ] `GetWaterType` — `TESWaterForm *() const noexcept`

</details>

<details>
<summary><code>RE/T/TLS.h</code></summary>

## [`RE/T/TLS.h`](../native/lib/commonlibf4/include/RE/T/TLS.h)

### `RE::TLS`

- [ ] `GetSingleton` — `static TLS *()`

</details>

<details>
<summary><code>RE/T/TaskQueueInterface.h</code></summary>

## [`RE/T/TaskQueueInterface.h`](../native/lib/commonlibf4/include/RE/T/TaskQueueInterface.h)

### `RE::TaskQueueInterface`

- [ ] `GetSingleton` — `static TaskQueueInterface *()`
- [ ] `QueueClosePipboy` — `void ()`
- [ ] `QueueRebuildBendableSpline` — `void (TESObjectREFR &, bool, NiAVObject *)`
- [ ] `QueueShow1stPerson` — `void (bool)`
- [ ] `QueueShowPipboy` — `void (DEFAULT_OBJECT)`
- [ ] `QueueUpdate3D` — `void (TESObjectREFR *, std::uint32_t)`
- [ ] `QueueWeaponFire` — `void (TESObjectWEAP *, TESObjectREFR *, BGSEquipIndex, TESAmmo *)`
- [ ] `TaskUnpackFunc` — `void (const BSPackedTask *)`

</details>

<details>
<summary><code>RE/T/TerminalHacked.h</code></summary>

## [`RE/T/TerminalHacked.h`](../native/lib/commonlibf4/include/RE/T/TerminalHacked.h)

### `RE::TerminalHacked`

- [ ] `GetEventSource` — `static BSTEventSource<TerminalHacked::Event> *()`

</details>

<details>
<summary><code>RE/T/TerminalHolotapeMenu.h</code></summary>

## [`RE/T/TerminalHolotapeMenu.h`](../native/lib/commonlibf4/include/RE/T/TerminalHolotapeMenu.h)

### `RE::TerminalHolotapeMenu`

- [ ] `ProcessCancel` — `virtual void ()`
- [ ] `ProcessChatterImpl` — `virtual void (const Params &)`

</details>

<details>
<summary><code>RE/T/TerminalMenu.h</code></summary>

## [`RE/T/TerminalMenu.h`](../native/lib/commonlibf4/include/RE/T/TerminalMenu.h)

### `RE::TerminalMenu`

- [ ] `AdvanceMovie` — `virtual void (float, std::uint64_t)`
- [ ] `Call` — `virtual void (const Params &)`
- [ ] `CanHandleWhenDisabled` — `virtual bool (const ButtonEvent *)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnButtonEventRelease` — `virtual bool (const BSFixedString &)`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`

</details>

<details>
<summary><code>RE/T/TerminalMenuButtons.h</code></summary>

## [`RE/T/TerminalMenuButtons.h`](../native/lib/commonlibf4/include/RE/T/TerminalMenuButtons.h)

### `RE::TerminalMenuButtons`

- [ ] `Call` — `virtual void (const Params &)`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `ProcessMessage` — `virtual UI_MESSAGE_RESULTS (UIMessage &)`

</details>

<details>
<summary><code>RE/T/TextureUpdateDone.h</code></summary>

## [`RE/T/TextureUpdateDone.h`](../native/lib/commonlibf4/include/RE/T/TextureUpdateDone.h)

### `RE::TextureUpdateDone`

- [ ] `Update` — `virtual bool ()`

</details>

<details>
<summary><code>RE/T/TextureUpdateStage.h</code></summary>

## [`RE/T/TextureUpdateStage.h`](../native/lib/commonlibf4/include/RE/T/TextureUpdateStage.h)

### `RE::TextureUpdateStage`

- [ ] `Update` — `virtual bool ()`

</details>

<details>
<summary><code>RE/T/TextureUpdateStart.h</code></summary>

## [`RE/T/TextureUpdateStart.h`](../native/lib/commonlibf4/include/RE/T/TextureUpdateStart.h)

### `RE::TextureUpdateStart`

- [ ] `Update` — `virtual bool ()`

</details>

<details>
<summary><code>RE/T/ThirdPersonState.h</code></summary>

## [`RE/T/ThirdPersonState.h`](../native/lib/commonlibf4/include/RE/T/ThirdPersonState.h)

### `RE::ThirdPersonState`

- [ ] `GetFreeRotationMode` — `virtual bool () const`
- [ ] `HandleLookInput` — `virtual void (const NiPoint2 &)`
- [ ] `ProcessWeaponDrawnChange` — `virtual void (bool)`
- [ ] `SetFreeRotationMode` — `virtual void (bool, bool)`
- [ ] `UpdateRotation` — `virtual void ()`

</details>

<details>
<summary><code>RE/U/UI.h</code></summary>

## [`RE/U/UI.h`](../native/lib/commonlibf4/include/RE/U/UI.h)

### `RE::UI`

- [ ] `CustomRendererHasQuads` — `bool (const BSFixedString &)`
- [ ] `GetEventSource` — `template: BSTEventSource<T> *()`
- [ ] `GetMenu` — `Scaleform::Ptr<IMenu> (const BSFixedString &) const`
- [ ] `GetMenu` — `template: Scaleform::Ptr<T> () const`
- [ ] `GetMenuMapRWLock` — `static BSReadWriteLock &()`
- [ ] `GetMenuOpen` — `bool (const BSFixedString &) const`
- [ ] `GetMenuOpen` — `template: bool () const`
- [ ] `GetSingleton` — `static UI *()`
- [ ] `RefreshCursor` — `void ()`
- [ ] `RegisterMenu` — `void (const char *, Create_t *, StaticUpdate_t *)`
- [ ] `RegisterSink` — `template: void (BSTEventSink<T> *)`
- [ ] `UnregisterSink` — `template: void (BSTEventSink<T> *)`
- [ ] `UpdateControllerType` — `void ()`

</details>

<details>
<summary><code>RE/U/UIAdvanceMenusFunctionCompleteEvent.h</code></summary>

## [`RE/U/UIAdvanceMenusFunctionCompleteEvent.h`](../native/lib/commonlibf4/include/RE/U/UIAdvanceMenusFunctionCompleteEvent.h)

### `RE::UIAdvanceMenusFunctionCompleteEvent`

- [ ] `GetEventSource` — `static EventSource_t *()`

</details>

<details>
<summary><code>RE/U/UIMessage.h</code></summary>

## [`RE/U/UIMessage.h`](../native/lib/commonlibf4/include/RE/U/UIMessage.h)

### `RE::UIMessage`

- [ ] `QData` — `virtual IUIMessageData *()`
- [ ] `QData` — `virtual const IUIMessageData *() const`

</details>

<details>
<summary><code>RE/U/UIMessageQueue.h</code></summary>

## [`RE/U/UIMessageQueue.h`](../native/lib/commonlibf4/include/RE/U/UIMessageQueue.h)

### `RE::UIMessageQueue`

- [ ] `AddMessage` — `void (const BSFixedString &, UI_MESSAGE_TYPE)`
- [ ] `GetSingleton` — `static UIMessageQueue *()`

</details>

<details>
<summary><code>RE/U/UIUtils.h</code></summary>

## [`RE/U/UIUtils.h`](../native/lib/commonlibf4/include/RE/U/UIUtils.h)

### `RE::UIUtils`

- [ ] `GetComparisonItems` — `void (const TESBoundObject *, ComparisonItems &)`
- [ ] `HasRequiredInventoryForCraftingMenu` — `bool (TESObjectREFR *)`
- [ ] `PlayMenuSound` — `void (const char *)`
- [ ] `PlayPipboySound` — `void (const char *)`
- [ ] `ShowCraftingMenu` — `void (TESObjectREFR *)`
- [ ] `UpdateGamepadDependentButtonCodes` — `void (bool)`

</details>

<details>
<summary><code>RE/V/VATS.h</code></summary>

## [`RE/V/VATS.h`](../native/lib/commonlibf4/include/RE/V/VATS.h)

### `RE::VATS`

- [ ] `GetSingleton` — `static VATS *()`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const ProjectileBeginUpdateEvent &, BSTEventSource<ProjectileBeginUpdateEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESDeathEvent &, BSTEventSource<TESDeathEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const TESHitEvent &, BSTEventSource<TESHitEvent> *)`
- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const WeaponFiredEvent &, BSTEventSource<WeaponFiredEvent> *)`

</details>

<details>
<summary><code>RE/W/WeaponAnimationGraphManagerHolder.h</code></summary>

## [`RE/W/WeaponAnimationGraphManagerHolder.h`](../native/lib/commonlibf4/include/RE/W/WeaponAnimationGraphManagerHolder.h)

### `RE::WeaponAnimationGraphManagerHolder`

- [ ] `ProcessEvent` — `virtual BSEventNotifyControl (const BSAnimationGraphEvent &, BSTEventSource<BSAnimationGraphEvent> *)`

</details>

<details>
<summary><code>RE/W/WorkbenchMenuBase.h</code></summary>

## [`RE/W/WorkbenchMenuBase.h`](../native/lib/commonlibf4/include/RE/W/WorkbenchMenuBase.h)

### `RE::WorkbenchMenuBase`

- [ ] `BuildCanceled` — `virtual void ()`
- [ ] `BuildConfirmed` — `virtual void (bool)`
- [ ] `Call` — `virtual void (const Params &)`
- [ ] `GetWorkbenchHasInventory` — `virtual bool ()`
- [ ] `MapCodeObjectFunctions` — `virtual void ()`
- [ ] `OnButtonEvent` — `virtual void (const ButtonEvent *)`
- [ ] `OnCursorMoveEvent` — `virtual void (const CursorMoveEvent *)`
- [ ] `OnHideMenu` — `virtual void ()`
- [ ] `OnMenuStackChanged` — `virtual void (const BSFixedString &, bool)`
- [ ] `OnThumbstickEvent` — `virtual void (const ThumbstickEvent *)`
- [ ] `PreDisplay` — `virtual void ()`
- [ ] `QCurrentModChoiceData` — `virtual const ModChoiceData *()`
- [ ] `ShouldHandleEvent` — `virtual bool (const InputEvent *)`
- [ ] `ShowBuildFailureMessage` — `virtual void ()`
- [ ] `TryCreate` — `virtual bool ()`
- [ ] `UpdateMenu` — `virtual void ()`
- [ ] `UpdateOptimizedAutoBuildInv` — `void ()`

</details>

<details>
<summary><code>RE/W/Workshop.h</code></summary>

## [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)

### `RE::Workshop`

- [ ] `FindNearestValidWorkshop` — `TESObjectREFR *(const TESObjectREFR &)`
- [ ] `FreeBuild` — `bool ()`
- [ ] `GetCurrentPlacementItemData` — `PlacementItemData *()`
- [ ] `GetCurrentRow` — `std::uint16_t *()`
- [ ] `GetPlacementItem` — `ObjectRefHandle *()`
- [ ] `GetSelectedWorkshopMenuNode` — `WorkshopMenuNode *(std::uint32_t, std::uint32_t &)`
- [ ] `InitializePlacementReference` — `void (const ContextData &, TESBoundObject &)`
- [ ] `IsLocationWithinBuildableArea` — `bool (const TESObjectREFR &, const NiPoint3 &)`
- [ ] `PlaceCurrentReference` — `bool (const ContextData &)`
- [ ] `RegisterForItemDestroyed` — `void (BSTEventSink<ItemDestroyedEvent> *)`
- [ ] `RegisterForItemMoved` — `void (BSTEventSink<ItemMovedEvent> *)`
- [ ] `RegisterForItemPlaced` — `void (BSTEventSink<ItemPlacedEvent> *)`
- [ ] `RegisterForWorkshopModeEvent` — `void (BSTEventSink<WorkshopModeEvent> *)`
- [ ] `RequestExitWorkshop` — `void (bool)`
- [ ] `ScrapReference` — `void (const ContextData &, BSPointerHandleSmartPointer<BSPointerHandleManagerInterface<TESObjectREFR, HandleManager>> &, BSTArray<BSTTuple<TESBoundObject *, std::uint32_t>> *)`
- [ ] `SetSelectedEditItem` — `void (ObjectRefHandle)`
- [ ] `StartWorkshop` — `void (TESObjectREFR *)`
- [ ] `ToggleEditMode` — `void (const ContextData &)`
- [ ] `UnregisterForItemDestroyed` — `void (BSTEventSink<ItemDestroyedEvent> *)`
- [ ] `UnregisterForItemMoved` — `void (BSTEventSink<ItemMovedEvent> *)`
- [ ] `UnregisterForItemPlaced` — `void (BSTEventSink<ItemPlacedEvent> *)`
- [ ] `UnregisterForWorkshopModeEvent` — `void (BSTEventSink<WorkshopModeEvent> *)`
- [ ] `UpdateActiveEdit` — `void (const ContextData &, bool)`
- [ ] `WorkshopCanShowRecipe` — `bool (BGSConstructibleObject *, BGSKeyword *)`

### `RE::Workshop::PlacementItemData`

- [ ] `Set` — `void (TESObjectREFR &)`

### `RE::Workshop::WorkshopMenuNode`

- [ ] `Clear` — `void ()`
- [ ] `FindAndSetSelectedNode` — `bool (std::uint16_t, std::uint32_t, std::uint16_t &)`

</details>

<details>
<summary><code>RE/W/WorkshopMenu.h</code></summary>

## [`RE/W/WorkshopMenu.h`](../native/lib/commonlibf4/include/RE/W/WorkshopMenu.h)

### `RE::WorkshopMenu`

- [ ] `CheckAndSetItemForPlacement` — `void ()`
- [ ] `UpdateButtonText` — `void ()`

</details>

## CommonLibF4 event candidates

Payload types discovered through `BSTEventSource<T>`, `BSTGlobalEvent::EventSource<T>`, `BSTValueEventSource<T>`,
or `BSTEventSink<T>` base classes visible through `RE/Fallout.h`. Payload headers may contain only a forward declaration.
Source declarations are listed where found; a declaration does not guarantee that a source can be subscribed to at runtime.
Check an event when it is implemented. Regeneration preserves marks by qualified payload name.

<details>
<summary>Candidates (172)</summary>

- [ ] `RE::ActorCPMEvent` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
  - Source: `RE::Actor (base)` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [ ] `RE::ActorEquipManagerEvent::Event` — [`RE/A/ActorEquipManagerEvent.h`](../native/lib/commonlibf4/include/RE/A/ActorEquipManagerEvent.h)
  - Source: `RE::ActorEquipManager (base)` — [`RE/A/ActorEquipManager.h`](../native/lib/commonlibf4/include/RE/A/ActorEquipManager.h)
- [ ] `RE::ActorInventoryEvent` — [`RE/M/MiddleHighProcessData.h`](../native/lib/commonlibf4/include/RE/M/MiddleHighProcessData.h)
  - Source: `RE::MiddleHighProcessData::inventoryEventSource` — [`RE/M/MiddleHighProcessData.h`](../native/lib/commonlibf4/include/RE/M/MiddleHighProcessData.h)
- [ ] `RE::ActorItemEquipped::Event` — [`RE/A/ActorItemEquipped.h`](../native/lib/commonlibf4/include/RE/A/ActorItemEquipped.h)
- [ ] `RE::ActorValueEvents::ActorValueChangedEvent` — [`RE/A/ActorValueEvents.h`](../native/lib/commonlibf4/include/RE/A/ActorValueEvents.h)
  - Source: `RE::TESObjectREFR (base)` — [`RE/T/TESObjectREFR.h`](../native/lib/commonlibf4/include/RE/T/TESObjectREFR.h)
- [ ] `RE::AnimationDataCleanupEvent` — [`RE/B/BGSSynchronizedAnimationManager.h`](../native/lib/commonlibf4/include/RE/B/BGSSynchronizedAnimationManager.h)
- [ ] `RE::AnimationDataSetupEvent` — [`RE/B/BGSSynchronizedAnimationManager.h`](../native/lib/commonlibf4/include/RE/B/BGSSynchronizedAnimationManager.h)
- [ ] `RE::ApplyColorUpdateEvent` — [`RE/A/ApplyColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/A/ApplyColorUpdateEvent.h)
  - Source: `RE::ApplyColorUpdateEvent::GetEventSource` — [`RE/A/ApplyColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/A/ApplyColorUpdateEvent.h)
- [ ] `RE::BGSActorCellEvent` — [`RE/B/BGSActorCellEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSActorCellEvent.h)
  - Source: `RE::PlayerCharacter (base)` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::BGSActorDeathEvent` — [`RE/B/BGSActorDeathEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSActorDeathEvent.h)
  - Source: `RE::PlayerCharacter (base)` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::BGSHotloadCompletedEvent` — [`RE/T/TESDataHandler.h`](../native/lib/commonlibf4/include/RE/T/TESDataHandler.h)
  - Source: `RE::TESDataHandler (base)` — [`RE/T/TESDataHandler.h`](../native/lib/commonlibf4/include/RE/T/TESDataHandler.h)
- [ ] `RE::BGSInventoryItemEvent::Event` — [`RE/B/BGSInventoryItemEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryItemEvent.h)
- [ ] `RE::BGSInventoryListEvent::Event` — [`RE/B/BGSInventoryListEvent.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryListEvent.h)
  - Source: `RE::BGSInventoryList (base)` — [`RE/B/BGSInventoryList.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryList.h)
- [ ] `RE::BGSLocationLoadedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerCompanionDismiss` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerCreateRobotEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerEnterVertibirdEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerFallLongDistances` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerFireWeaponEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerHealTeammateEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerModArmorWeaponEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerModRobotEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerSwimmingEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnPlayerUseWorkBenchEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSOnSpeechChallengeAvailable` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BGSRadiationDamageEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::BSActiveGraphIfInactiveEvent` — [`RE/T/TESObjectREFR.h`](../native/lib/commonlibf4/include/RE/T/TESObjectREFR.h)
- [ ] `RE::BSAnimationGraphEvent` — [`RE/B/BSAnimationGraphEvent.h`](../native/lib/commonlibf4/include/RE/B/BSAnimationGraphEvent.h)
- [ ] `RE::BSMovementDataChangedEvent` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [ ] `RE::BSProceduralGeomEvent` — [`RE/B/BeamProjectile.h`](../native/lib/commonlibf4/include/RE/B/BeamProjectile.h)
- [ ] `RE::BSResource::Archive2::ClearRegistryEvent` — [`RE/B/BSResource_Archive2_ClearRegistryEvent.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_ClearRegistryEvent.h)
- [ ] `RE::BSResource::Archive2::RegisteredEvent` — [`RE/B/BSResource_Archive2_RegisteredEvent.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_RegisteredEvent.h)
- [ ] `RE::BSResource::Archive2::StreamOpenedEvent` — [`RE/B/BSResource_Archive2_StreamOpenedEvent.h`](../native/lib/commonlibf4/include/RE/B/BSResource_Archive2_StreamOpenedEvent.h)
- [ ] `RE::BSScript::LogEvent` — [`RE/B/BSScript_LogEvent.h`](../native/lib/commonlibf4/include/RE/B/BSScript_LogEvent.h)
  - Source: `RE::BSScript::ErrorLogger (base)` — [`RE/B/BSScript_ErrorLogger.h`](../native/lib/commonlibf4/include/RE/B/BSScript_ErrorLogger.h)
- [ ] `RE::BSScript::StatsEvent` — [`RE/B/BSScript_StatsEvent.h`](../native/lib/commonlibf4/include/RE/B/BSScript_StatsEvent.h)
  - Source: `RE::BSScript::Internal::VirtualMachine (base)` — [`RE/B/BSScript_Internal_VirtualMachine.h`](../native/lib/commonlibf4/include/RE/B/BSScript_Internal_VirtualMachine.h)
- [ ] `RE::BSSubGraphActivationUpdate` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [ ] `RE::BSTGlobalEvent::KillSDMEvent` — [`RE/B/BSTEvent.h`](../native/lib/commonlibf4/include/RE/B/BSTEvent.h)
  - Source: `RE::BSTGlobalEvent::KillSDMEventSource (base)` — [`RE/B/BSTEvent.h`](../native/lib/commonlibf4/include/RE/B/BSTEvent.h)
- [ ] `RE::BSTransformDeltaEvent` — [`RE/B/BSTransformDeltaEvent.h`](../native/lib/commonlibf4/include/RE/B/BSTransformDeltaEvent.h)
- [ ] `RE::BeamProjectileImpactEvent` — [`RE/B/BeamProjectile.h`](../native/lib/commonlibf4/include/RE/B/BeamProjectile.h)
  - Source: `RE::BeamProjectile (base)` — [`RE/B/BeamProjectile.h`](../native/lib/commonlibf4/include/RE/B/BeamProjectile.h)
- [ ] `RE::CanDisplayNextHUDMessage` — [`RE/C/CanDisplayNextHUDMessage.h`](../native/lib/commonlibf4/include/RE/C/CanDisplayNextHUDMessage.h)
  - Source: `RE::CanDisplayNextHUDMessage::GetEventSource` — [`RE/C/CanDisplayNextHUDMessage.h`](../native/lib/commonlibf4/include/RE/C/CanDisplayNextHUDMessage.h)
- [ ] `RE::CellAttachDetachEvent` — [`RE/C/CellAttachDetachEvent.h`](../native/lib/commonlibf4/include/RE/C/CellAttachDetachEvent.h)
  - Source: `RE::CellAttachDetachEventSource::CellAttachDetachEventSourceSingleton::source` — [`RE/C/CellAttachDetachEventSource.h`](../native/lib/commonlibf4/include/RE/C/CellAttachDetachEventSource.h)
- [ ] `RE::CharGenCharacterUpdateEvent` — [`RE/B/BGSChargenUtils.h`](../native/lib/commonlibf4/include/RE/B/BGSChargenUtils.h)
  - Source: `RE::BGSChargenUtils (base)` — [`RE/B/BGSChargenUtils.h`](../native/lib/commonlibf4/include/RE/B/BGSChargenUtils.h)
- [ ] `RE::ChargenCharacterUpdateEvent` — [`RE/L/LooksMenu.h`](../native/lib/commonlibf4/include/RE/L/LooksMenu.h)
- [ ] `RE::ColorUpdateEvent` — [`RE/C/ColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/C/ColorUpdateEvent.h)
  - Source: `RE::ColorUpdateEvent::GetEventSource` — [`RE/C/ColorUpdateEvent.h`](../native/lib/commonlibf4/include/RE/C/ColorUpdateEvent.h)
- [ ] `RE::ConditionBoyEvent` — [`RE/P/PipboyStatsData.h`](../native/lib/commonlibf4/include/RE/P/PipboyStatsData.h)
- [ ] `RE::CurrentRadiationSourceCount` — [`RE/C/CurrentRadiationSourceCount.h`](../native/lib/commonlibf4/include/RE/C/CurrentRadiationSourceCount.h)
  - Source: `RE::CurrentRadiationSourceCount::GetEventSource` — [`RE/C/CurrentRadiationSourceCount.h`](../native/lib/commonlibf4/include/RE/C/CurrentRadiationSourceCount.h)
- [ ] `RE::CustomMarkerUpdate::Event` — [`RE/C/CustomMarkerUpdate.h`](../native/lib/commonlibf4/include/RE/C/CustomMarkerUpdate.h)
- [ ] `RE::DoBeforeNewOrLoadCompletedEvent` — [`RE/D/DoBeforeNewOrLoadCompletedEvent.h`](../native/lib/commonlibf4/include/RE/D/DoBeforeNewOrLoadCompletedEvent.h)
  - Source: `RE::DoBeforeNewOrLoadCompletedEvent::GetEventSource` — [`RE/D/DoBeforeNewOrLoadCompletedEvent.h`](../native/lib/commonlibf4/include/RE/D/DoBeforeNewOrLoadCompletedEvent.h)
- [ ] `RE::ExitPowerArmor::Event` — [`RE/P/PowerArmorGeometry.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorGeometry.h)
- [ ] `RE::FavoriteMgr_Events::ComponentFavoriteEvent` — [`RE/F/FavoriteMgr_Events.h`](../native/lib/commonlibf4/include/RE/F/FavoriteMgr_Events.h)
  - Source: `RE::FavoritesManager (base)` — [`RE/F/FavoritesManager.h`](../native/lib/commonlibf4/include/RE/F/FavoritesManager.h)
- [ ] `RE::GameScript::StatsEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
  - Source: `RE::GameVM (base)` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::HUDModeEvent` — [`RE/H/HUDModeEvent.h`](../native/lib/commonlibf4/include/RE/H/HUDModeEvent.h)
  - Source: `RE::HUDModeEvent::GetEventSource` — [`RE/H/HUDModeEvent.h`](../native/lib/commonlibf4/include/RE/H/HUDModeEvent.h)
- [ ] `RE::HUDSubtitleDisplayEvent` — [`RE/H/HUDSubtitleDisplayEvent.h`](../native/lib/commonlibf4/include/RE/H/HUDSubtitleDisplayEvent.h)
  - Source: `RE::SubtitleManager::subtitleDisplayData` — [`RE/S/SubtitleManager.h`](../native/lib/commonlibf4/include/RE/S/SubtitleManager.h)
- [ ] `RE::HolotapeStateChanged::Event` — [`RE/H/HolotapeStateChanged.h`](../native/lib/commonlibf4/include/RE/H/HolotapeStateChanged.h)
- [ ] `RE::HourPassed::Event` — [`RE/H/HourPassed.h`](../native/lib/commonlibf4/include/RE/H/HourPassed.h)
- [ ] `RE::IdleInputEvent` — [`RE/I/IdleInputEvent.h`](../native/lib/commonlibf4/include/RE/I/IdleInputEvent.h)
  - Source: `RE::BSIdleInputWatcher (base)` — [`RE/B/BSIdleInputWatcher.h`](../native/lib/commonlibf4/include/RE/B/BSIdleInputWatcher.h)
- [ ] `RE::InputEnableLayerDestroyedEvent` — [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)
  - Source: `RE::BSInputEnableManager (base)` — [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)
- [ ] `RE::InvInterfaceStateChangeEvent` — [`RE/I/InventoryUserUIInterface.h`](../native/lib/commonlibf4/include/RE/I/InventoryUserUIInterface.h)
  - Source: `RE::InventoryUserUIInterface (base)` — [`RE/I/InventoryUserUIInterface.h`](../native/lib/commonlibf4/include/RE/I/InventoryUserUIInterface.h)
- [ ] `RE::InventoryInterface::CountChangedEvent` — [`RE/I/InventoryInterface.h`](../native/lib/commonlibf4/include/RE/I/InventoryInterface.h)
  - Source: `RE::BGSInventoryInterface (base)` — [`RE/B/BGSInventoryInterface.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryInterface.h)
- [ ] `RE::InventoryInterface::FavoriteChangedEvent` — [`RE/I/InventoryInterface.h`](../native/lib/commonlibf4/include/RE/I/InventoryInterface.h)
  - Source: `RE::BGSInventoryInterface (base)` — [`RE/B/BGSInventoryInterface.h`](../native/lib/commonlibf4/include/RE/B/BGSInventoryInterface.h)
- [ ] `RE::IsPipboyActiveEvent` — [`RE/I/IsPipboyActiveEvent.h`](../native/lib/commonlibf4/include/RE/I/IsPipboyActiveEvent.h)
  - Source: `RE::PipboyManager::pipboyActive` — [`RE/P/PipboyManager.h`](../native/lib/commonlibf4/include/RE/P/PipboyManager.h)
- [ ] `RE::LevelIncrease::Event` — [`RE/L/LevelIncrease.h`](../native/lib/commonlibf4/include/RE/L/LevelIncrease.h)
  - Source: `RE::LevelIncrease::GetEventSource` — [`RE/L/LevelIncrease.h`](../native/lib/commonlibf4/include/RE/L/LevelIncrease.h)
- [ ] `RE::LoadingStatusChanged::Event` — [`RE/L/LoadingStatusChanged.h`](../native/lib/commonlibf4/include/RE/L/LoadingStatusChanged.h)
- [ ] `RE::LocalMapCameraUpdate::Event` — [`RE/L/LocalMapCameraUpdate.h`](../native/lib/commonlibf4/include/RE/L/LocalMapCameraUpdate.h)
- [ ] `RE::LocationMarkerArrayUpdate::Event` — [`RE/L/LocationMarkerArrayUpdate.h`](../native/lib/commonlibf4/include/RE/L/LocationMarkerArrayUpdate.h)
- [ ] `RE::LocksPicked::Event` — [`RE/L/LocksPicked.h`](../native/lib/commonlibf4/include/RE/L/LocksPicked.h)
  - Source: `RE::LocksPicked::GetEventSource` — [`RE/L/LocksPicked.h`](../native/lib/commonlibf4/include/RE/L/LocksPicked.h)
- [ ] `RE::MenuModeChangeEvent` — [`RE/M/MenuModeChangeEvent.h`](../native/lib/commonlibf4/include/RE/M/MenuModeChangeEvent.h)
  - Source: `RE::UI (base)` — [`RE/U/UI.h`](../native/lib/commonlibf4/include/RE/U/UI.h)
- [ ] `RE::MenuModeCounterChangedEvent` — [`RE/M/MenuModeCounterChangedEvent.h`](../native/lib/commonlibf4/include/RE/M/MenuModeCounterChangedEvent.h)
  - Source: `RE::UI (base)` — [`RE/U/UI.h`](../native/lib/commonlibf4/include/RE/U/UI.h)
- [ ] `RE::MenuOpenCloseEvent` — [`RE/M/MenuOpenCloseEvent.h`](../native/lib/commonlibf4/include/RE/M/MenuOpenCloseEvent.h)
  - Source: `RE::UI (base)` — [`RE/U/UI.h`](../native/lib/commonlibf4/include/RE/U/UI.h)
- [ ] `RE::MovementMessageUpdateRequestImmediate` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
  - Source: `RE::Actor (base)` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [ ] `RE::OtherEventEnabledEvent` — [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)
  - Source: `RE::BSInputEnableManager (base)` — [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)
- [ ] `RE::PerkPointIncreaseEvent` — [`RE/P/PerkPointIncreaseEvent.h`](../native/lib/commonlibf4/include/RE/P/PerkPointIncreaseEvent.h)
  - Source: `RE::PerkPointIncreaseEvent::GetEventSource` — [`RE/P/PerkPointIncreaseEvent.h`](../native/lib/commonlibf4/include/RE/P/PerkPointIncreaseEvent.h)
- [ ] `RE::PerkValueEvents::PerkEntryUpdatedEvent` — [`RE/P/PerkValueEvents.h`](../native/lib/commonlibf4/include/RE/P/PerkValueEvents.h)
  - Source: `RE::Actor (base)` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [ ] `RE::PerkValueEvents::PerkValueChangedEvent` — [`RE/P/PerkValueEvents.h`](../native/lib/commonlibf4/include/RE/P/PerkValueEvents.h)
  - Source: `RE::Actor (base)` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
- [ ] `RE::PickRefUpdateEvent` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
  - Source: `RE::PlayerCharacter (base)` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::PipboyLightEvent` — [`RE/P/PipboyLightEvent.h`](../native/lib/commonlibf4/include/RE/P/PipboyLightEvent.h)
  - Source: `RE::PipboyLightEvent::GetEventSource` — [`RE/P/PipboyLightEvent.h`](../native/lib/commonlibf4/include/RE/P/PipboyLightEvent.h)
- [ ] `RE::PipboyValueChangedEvent` — [`RE/P/PipboyDataGroup.h`](../native/lib/commonlibf4/include/RE/P/PipboyDataGroup.h)
  - Source: `RE::PipboyDataGroup (base)` — [`RE/P/PipboyDataGroup.h`](../native/lib/commonlibf4/include/RE/P/PipboyDataGroup.h)
- [ ] `RE::PlayerActiveEffectChanged::Event` — [`RE/P/PlayerActiveEffectChanged.h`](../native/lib/commonlibf4/include/RE/P/PlayerActiveEffectChanged.h)
- [ ] `RE::PlayerAutoAimActorEvent` — [`RE/P/PlayerAutoAimActorEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerAutoAimActorEvent.h)
  - Source: `RE::PlayerCharacter::autoAimActor` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::PlayerCharacterQuestEvent::Event` — [`RE/P/PlayerCharacterQuestEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacterQuestEvent.h)
- [ ] `RE::PlayerCommandTypeEvent` — [`RE/P/PlayerCommandTypeEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerCommandTypeEvent.h)
  - Source: `RE::PlayerCharacter::playerCurrentCommandType` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::PlayerCrosshairModeEvent` — [`RE/P/PlayerCrosshairModeEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerCrosshairModeEvent.h)
  - Source: `RE::PlayerCrosshairModeEvent::GetEventSource` — [`RE/P/PlayerCrosshairModeEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerCrosshairModeEvent.h)
- [ ] `RE::PlayerDifficultySettingChanged::Event` — [`RE/P/PlayerDifficultySettingChanged.h`](../native/lib/commonlibf4/include/RE/P/PlayerDifficultySettingChanged.h)
- [ ] `RE::PlayerInDialogueChanged::Event` — [`RE/P/PlayerInDialogueChanged.h`](../native/lib/commonlibf4/include/RE/P/PlayerInDialogueChanged.h)
- [ ] `RE::PlayerLifeStateChanged::Event` — [`RE/P/PlayerLifeStateChanged.h`](../native/lib/commonlibf4/include/RE/P/PlayerLifeStateChanged.h)
- [ ] `RE::PlayerUpdateEvent` — [`RE/P/PlayerUpdateEvent.h`](../native/lib/commonlibf4/include/RE/P/PlayerUpdateEvent.h)
- [ ] `RE::PositionPlayerEvent` — [`RE/P/PositionPlayerEvent.h`](../native/lib/commonlibf4/include/RE/P/PositionPlayerEvent.h)
  - Source: `RE::PlayerCharacter (base)` — [`RE/P/PlayerCharacter.h`](../native/lib/commonlibf4/include/RE/P/PlayerCharacter.h)
- [ ] `RE::PowerArmorLightData` — [`RE/P/PowerArmorLightData.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorLightData.h)
  - Source: `RE::PowerArmorLightData::GetEventSource` — [`RE/P/PowerArmorLightData.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorLightData.h)
- [ ] `RE::PreloadPowerArmor::Event` — [`RE/P/PowerArmorGeometry.h`](../native/lib/commonlibf4/include/RE/P/PowerArmorGeometry.h)
- [ ] `RE::ProjectileBeginUpdateEvent` — [`RE/V/VATS.h`](../native/lib/commonlibf4/include/RE/V/VATS.h)
- [ ] `RE::QueueSurvivalBumpDownMessage` — [`RE/G/GameUIModel.h`](../native/lib/commonlibf4/include/RE/G/GameUIModel.h)
- [ ] `RE::QuickContainerStateEvent` — [`RE/Q/QuickContainerStateEvent.h`](../native/lib/commonlibf4/include/RE/Q/QuickContainerStateEvent.h)
- [ ] `RE::RadioManager::PipboyFrequencyDetectionEvent` — [`RE/P/PipboyRadioData.h`](../native/lib/commonlibf4/include/RE/P/PipboyRadioData.h)
- [ ] `RE::RadioManager::PipboyRadioTuningEvent` — [`RE/P/PipboyRadioData.h`](../native/lib/commonlibf4/include/RE/P/PipboyRadioData.h)
- [ ] `RE::RadioManager::PipboyTransmitterDetectionEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::RequestHUDModesEvent` — [`RE/H/HUDMenu.h`](../native/lib/commonlibf4/include/RE/H/HUDMenu.h)
- [ ] `RE::RevertPlayerCharacterEvent` — [`RE/G/GameUIModel.h`](../native/lib/commonlibf4/include/RE/G/GameUIModel.h)
- [ ] `RE::SFRendererInitializedEvent` — [`RE/S/SFRendererInitializedEvent.h`](../native/lib/commonlibf4/include/RE/S/SFRendererInitializedEvent.h)
  - Source: `RE::BSScaleformRenderer (base)` — [`RE/B/BSScaleformRenderer.h`](../native/lib/commonlibf4/include/RE/B/BSScaleformRenderer.h)
- [ ] `RE::SPECIALMenuEvent::NameChangedEvent` — [`RE/S/SPECIALMenuEvent.h`](../native/lib/commonlibf4/include/RE/S/SPECIALMenuEvent.h)
- [ ] `RE::SaveLoadMessageTypeEvent` — [`RE/G/GameUIModel.h`](../native/lib/commonlibf4/include/RE/G/GameUIModel.h)
- [ ] `RE::ShowingDialogueSpeechChallengeAnim` — [`RE/S/ShowingDialogueSpeechChallengeAnim.h`](../native/lib/commonlibf4/include/RE/S/ShowingDialogueSpeechChallengeAnim.h)
  - Source: `RE::DialogueMenu::showingSpeechChallenge` — [`RE/D/DialogueMenu.h`](../native/lib/commonlibf4/include/RE/D/DialogueMenu.h)
- [ ] `RE::TESActivateEvent` — [`RE/T/TESActivateEvent.h`](../native/lib/commonlibf4/include/RE/T/TESActivateEvent.h)
  - Source: `RE::TESActivateEvent::GetEventSource` — [`RE/T/TESActivateEvent.h`](../native/lib/commonlibf4/include/RE/T/TESActivateEvent.h)
- [ ] `RE::TESActiveEffectApplyRemoveEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESActorLocationChangeEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESBookReadEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESCellAttachDetachEvent` — [`RE/T/TESCellAttachDetachEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellAttachDetachEvent.h)
  - Source: `RE::TESCellAttachDetachEvent::GetEventSource` — [`RE/T/TESCellAttachDetachEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellAttachDetachEvent.h)
- [ ] `RE::TESCellFullyLoadedEvent` — [`RE/T/TESCellFullyLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellFullyLoadedEvent.h)
  - Source: `RE::TESCellFullyLoadedEvent::GetEventSource` — [`RE/T/TESCellFullyLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESCellFullyLoadedEvent.h)
- [ ] `RE::TESCombatEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESCommandModeCompleteCommandEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESCommandModeEnterEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESCommandModeExitEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESCommandModeGiveCommandEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESConsciousnessEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESContainerChangedEvent` — [`RE/T/TESContainerChangedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESContainerChangedEvent.h)
  - Source: `RE::TESContainerChangedEvent::GetEventSource` — [`RE/T/TESContainerChangedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESContainerChangedEvent.h)
- [ ] `RE::TESDeathEvent` — [`RE/T/TESDeathEvent.h`](../native/lib/commonlibf4/include/RE/T/TESDeathEvent.h)
  - Source: `RE::TESDeathEvent::GetEventSource` — [`RE/T/TESDeathEvent.h`](../native/lib/commonlibf4/include/RE/T/TESDeathEvent.h)
- [ ] `RE::TESDeferredKillEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESDestructionStageChangedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESEnterBleedoutEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESEnterSneakingEvent` — [`RE/T/TESEnterSneakingEvent.h`](../native/lib/commonlibf4/include/RE/T/TESEnterSneakingEvent.h)
  - Source: `RE::TESEnterSneakingEvent::GetEventSource` — [`RE/T/TESEnterSneakingEvent.h`](../native/lib/commonlibf4/include/RE/T/TESEnterSneakingEvent.h)
- [ ] `RE::TESEscortWaitStartEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESEscortWaitStopEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESExitFurnitureEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESFormDeleteEvent` — [`RE/T/TESFormDeleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFormDeleteEvent.h)
  - Source: `RE::TESFormDeleteEvent::GetEventSource` — [`RE/T/TESFormDeleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFormDeleteEvent.h)
- [ ] `RE::TESFormIDRemapEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESFurnitureEvent` — [`RE/T/TESFurnitureEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFurnitureEvent.h)
  - Source: `RE::TESFurnitureEvent::GetEventSource` — [`RE/T/TESFurnitureEvent.h`](../native/lib/commonlibf4/include/RE/T/TESFurnitureEvent.h)
- [ ] `RE::TESGrabReleaseEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESHarvestEvent::ItemHarvested` — [`RE/T/TESHarvestEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHarvestEvent.h)
  - Source: `RE::TESHarvestEvent::ItemHarvested::GetEventSource` — [`RE/T/TESHarvestEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHarvestEvent.h)
- [ ] `RE::TESHitEvent` — [`RE/T/TESHitEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHitEvent.h)
  - Source: `RE::TESHitEvent::GetEventSource` — [`RE/T/TESHitEvent.h`](../native/lib/commonlibf4/include/RE/T/TESHitEvent.h)
- [ ] `RE::TESInitScriptEvent` — [`RE/T/TESInitScriptEvent.h`](../native/lib/commonlibf4/include/RE/T/TESInitScriptEvent.h)
  - Source: `RE::TESInitScriptEvent::GetEventSource` — [`RE/T/TESInitScriptEvent.h`](../native/lib/commonlibf4/include/RE/T/TESInitScriptEvent.h)
- [ ] `RE::TESLimbCrippleEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESLoadGameEvent` — [`RE/T/TESLoadGameEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLoadGameEvent.h)
  - Source: `RE::TESLoadGameEvent::GetEventSource` — [`RE/T/TESLoadGameEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLoadGameEvent.h)
- [ ] `RE::TESLocationClearedEvent` — [`RE/T/TESLocationClearedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLocationClearedEvent.h)
  - Source: `RE::TESLocationClearedEvent::GetEventSource` — [`RE/T/TESLocationClearedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESLocationClearedEvent.h)
- [ ] `RE::TESLockChangedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESMagicEffectApplyEvent` — [`RE/T/TESMagicEffectApplyEvent.h`](../native/lib/commonlibf4/include/RE/T/TESMagicEffectApplyEvent.h)
  - Source: `RE::TESMagicEffectApplyEvent::GetEventSource` — [`RE/T/TESMagicEffectApplyEvent.h`](../native/lib/commonlibf4/include/RE/T/TESMagicEffectApplyEvent.h)
- [ ] `RE::TESObjectLoadedEvent` — [`RE/T/TESObjectLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESObjectLoadedEvent.h)
  - Source: `RE::TESObjectLoadedEvent::GetEventSource` — [`RE/T/TESObjectLoadedEvent.h`](../native/lib/commonlibf4/include/RE/T/TESObjectLoadedEvent.h)
- [ ] `RE::TESObjectREFRTranslationEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESOnPCDialogueTargetEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESOpenCloseEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESPickpocketFailedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESQuestEvent::Event` — [`RE/T/TESQuestEvent.h`](../native/lib/commonlibf4/include/RE/T/TESQuestEvent.h)
- [ ] `RE::TESQuestInitEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESResetEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESResolveNPCTemplatesEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESSellEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESSpellCastEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESSwitchRaceCompleteEvent` — [`RE/T/TESSwitchRaceCompleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESSwitchRaceCompleteEvent.h)
  - Source: `RE::TESSwitchRaceCompleteEvent::GetEventSource` — [`RE/T/TESSwitchRaceCompleteEvent.h`](../native/lib/commonlibf4/include/RE/T/TESSwitchRaceCompleteEvent.h)
- [ ] `RE::TESTrackedStatsEvent` — [`RE/T/TESTrackedStatsEvent.h`](../native/lib/commonlibf4/include/RE/T/TESTrackedStatsEvent.h)
- [ ] `RE::TESTrapHitEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESTriggerEnterEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESTriggerLeaveEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TESUniqueIDChangeEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::TerminalHacked::Event` — [`RE/T/TerminalHacked.h`](../native/lib/commonlibf4/include/RE/T/TerminalHacked.h)
  - Source: `RE::TerminalHacked::GetEventSource` — [`RE/T/TerminalHacked.h`](../native/lib/commonlibf4/include/RE/T/TerminalHacked.h)
- [ ] `RE::TravelMarkerStateChange::Event` — [`RE/T/TravelMarkerStateChange.h`](../native/lib/commonlibf4/include/RE/T/TravelMarkerStateChange.h)
- [ ] `RE::TutorialEvent` — [`RE/T/TutorialEvent.h`](../native/lib/commonlibf4/include/RE/T/TutorialEvent.h)
  - Source: `RE::UI (base)` — [`RE/U/UI.h`](../native/lib/commonlibf4/include/RE/U/UI.h)
- [ ] `RE::UIAdvanceMenusFunctionCompleteEvent` — [`RE/U/UIAdvanceMenusFunctionCompleteEvent.h`](../native/lib/commonlibf4/include/RE/U/UIAdvanceMenusFunctionCompleteEvent.h)
  - Source: `RE::UIAdvanceMenusFunctionCompleteEvent::GetEventSource` — [`RE/U/UIAdvanceMenusFunctionCompleteEvent.h`](../native/lib/commonlibf4/include/RE/U/UIAdvanceMenusFunctionCompleteEvent.h)
- [ ] `RE::UserEventEnabledEvent` — [`RE/U/UserEventEnabledEvent.h`](../native/lib/commonlibf4/include/RE/U/UserEventEnabledEvent.h)
  - Source: `RE::BSInputEnableManager (base)` — [`RE/B/BSInputEnableManager.h`](../native/lib/commonlibf4/include/RE/B/BSInputEnableManager.h)
- [ ] `RE::VATSEvents::ModeChange` — [`RE/V/VATSEvents.h`](../native/lib/commonlibf4/include/RE/V/VATSEvents.h)
- [ ] `RE::WeaponFiredEvent` — [`RE/V/VATS.h`](../native/lib/commonlibf4/include/RE/V/VATS.h)
- [ ] `RE::Workshop::BuildableAreaEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::Workshop::ItemDestroyedEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::Workshop::ItemGrabbedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::Workshop::ItemMovedEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::Workshop::ItemPlacedEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::Workshop::ItemRepairedEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::Workshop::PlacementStatusEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::Workshop::PowerOffEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::Workshop::PowerOnEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::Workshop::WorkshopModeEvent` — [`RE/W/Workshop.h`](../native/lib/commonlibf4/include/RE/W/Workshop.h)
- [ ] `RE::WorkshopNPCTransferEvent` — [`RE/G/GameScript.h`](../native/lib/commonlibf4/include/RE/G/GameScript.h)
- [ ] `RE::bhkCharacterMoveFinishEvent` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
  - Source: `RE::bhkCharacterController (base)` — [`RE/B/bhkCharacterController.h`](../native/lib/commonlibf4/include/RE/B/bhkCharacterController.h)
- [ ] `RE::bhkCharacterStateChangeEvent` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
  - Source: `RE::bhkCharacterController (base)` — [`RE/B/bhkCharacterController.h`](../native/lib/commonlibf4/include/RE/B/bhkCharacterController.h)
- [ ] `RE::bhkNonSupportContactEvent` — [`RE/A/Actor.h`](../native/lib/commonlibf4/include/RE/A/Actor.h)
  - Source: `RE::bhkCharacterController (base)` — [`RE/B/bhkCharacterController.h`](../native/lib/commonlibf4/include/RE/B/bhkCharacterController.h)

</details>

## SDK events

Public `IGameEvent` contracts in `F4Forge.Net`, sorted by channel name. Native payloads are listed only for explicit associations.

<details>
<summary>Event contracts (14)</summary>

| Channel name | C# type | Native payload |
| --- | --- | --- |
| `game.actor.died` | `F4Forge.Net.Actors.Events.ActorDiedEvent` | `RE::TESDeathEvent` |
| `game.data.ready` | `F4Forge.Net.Game.Events.GameDataReadyEvent` | — |
| `game.input.key.down` | `F4Forge.Net.Input.Events.KeyDownEvent` | — |
| `game.input.key.press` | `F4Forge.Net.Input.Events.KeyPressEvent` | — |
| `game.input.key.up` | `F4Forge.Net.Input.Events.KeyUpEvent` | — |
| `game.menu.changed` | `F4Forge.Net.UI.Events.MenuChangedEvent` | `RE::MenuOpenCloseEvent` |
| `game.new` | `F4Forge.Net.Game.Events.NewGameEvent` | — |
| `game.player.cell.changed` | `F4Forge.Net.Player.Events.PlayerCellChangedEvent` | `RE::BGSActorCellEvent` |
| `game.player.location.changed` | `F4Forge.Net.Player.Events.PlayerLocationChangedEvent` | `RE::TESActorLocationChangeEvent` |
| `game.runtime.loaded` | `F4Forge.Net.Game.Events.RuntimeLoadedEvent` | — |
| `game.save.loaded` | `F4Forge.Net.Saves.Events.SaveLoadedEvent` | — |
| `game.save.loading` | `F4Forge.Net.Saves.Events.SaveLoadingEvent` | — |
| `game.save.saved` | `F4Forge.Net.Saves.Events.SaveSavedEvent` | — |
| `game.save.saving` | `F4Forge.Net.Saves.Events.SaveSavingEvent` | — |

</details>
