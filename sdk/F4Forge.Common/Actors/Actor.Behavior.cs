namespace F4Forge.Actors;

using F4Forge.Bridge;

public sealed partial record Actor
{
    /// <inheritdoc cref="Bindings.Actor.CheckValidTarget"/>
    /// <remarks>Native arguments: reference — RE::TESObjectREFR&amp;. Addresses are borrowed for the call.</remarks>
    public bool CheckValidTarget(nint reference) =>
        Bindings.Actor.CheckValidTarget(Handle, reference);

    /// <inheritdoc cref="Bindings.Actor.ComputeMotionFeedbackSpeedAndDirection"/>
    /// <remarks>Native arguments: data — const RE::ActorMotionFeedbackData&amp;; retData — RE::ActorMotionFeedbackOutput&amp;. Addresses are borrowed for the call.</remarks>
    public bool ComputeMotionFeedbackSpeedAndDirection(nint data, float delta, nint retData) =>
        Bindings.Actor.ComputeMotionFeedbackSpeedAndDirection(Handle, data, delta, retData);

    /// <inheritdoc cref="Bindings.Actor.EndDialogue"/>
    public void EndDialogue() =>
        Bindings.Actor.EndDialogue(Handle);

    /// <inheritdoc cref="Bindings.Actor.EndInterruptPackage"/>
    public void EndInterruptPackage(bool notRunOnceDialogue) =>
        Bindings.Actor.EndInterruptPackage(Handle, notRunOnceDialogue);

    /// <inheritdoc cref="Bindings.Actor.GetCannibal"/>
    public bool IsCannibal =>
        Bindings.Actor.GetCannibal(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetSpeakingAnimArchType"/>
    public nint SpeakingAnimationArchetypeAddress =>
        Bindings.Actor.GetSpeakingAnimArchType(Handle);

    /// <inheritdoc cref="Bindings.Actor.GetVampireFeed"/>
    public bool VampireFeed =>
        Bindings.Actor.GetVampireFeed(Handle);

    /// <inheritdoc cref="Bindings.Actor.InitiateCannibalPackage"/>
    public void InitiateCannibalPackage(Actor? target) =>
        Bindings.Actor.InitiateCannibalPackage(Handle, target?.Handle ?? 0);

    /// <inheritdoc cref="Bindings.Actor.InitiateDialogue"/>
    /// <remarks>Native arguments: packLoc — RE::PackageLocation*; packSecondLoc — RE::PackageLocation*. Addresses are borrowed for the call.</remarks>
    public bool InitiateDialogue(Actor? target, nint packLoc, nint packSecondLoc) =>
        Bindings.Actor.InitiateDialogue(Handle, target?.Handle ?? 0, packLoc, packSecondLoc);

    /// <inheritdoc cref="Bindings.Actor.InitiateDoNothingPackage"/>
    public void InitiateDoNothingPackage() =>
        Bindings.Actor.InitiateDoNothingPackage(Handle);

    /// <inheritdoc cref="Bindings.Actor.InitiateGetUpPackage"/>
    public void InitiateGetUpPackage() =>
        Bindings.Actor.InitiateGetUpPackage(Handle);

    /// <inheritdoc cref="Bindings.Actor.InitiateVampireFeedPackage"/>
    /// <remarks>Native arguments: furniture — RE::TESObjectREFR*. Addresses are borrowed for the call.</remarks>
    public void InitiateVampireFeedPackage(Actor? target, nint furniture) =>
        Bindings.Actor.InitiateVampireFeedPackage(Handle, target?.Handle ?? 0, furniture);

    /// <inheritdoc cref="Bindings.Actor.IsFollowing"/>
    public bool IsFollowing =>
        Bindings.Actor.IsFollowing(Handle);

    /// <inheritdoc cref="Bindings.Actor.PerformAction"/>
    /// <remarks>Native arguments: action — RE::BGSAction*; target — RE::TESObjectREFR*. Addresses are borrowed for the call.</remarks>
    public bool PerformAction(nint action, nint target) =>
        Bindings.Actor.PerformAction(Handle, action, target);

    /// <inheritdoc cref="Bindings.Actor.ProcessTracking"/>
    /// <remarks>Native arguments: ob3D — RE::NiAVObject*. Addresses are borrowed for the call.</remarks>
    public void ProcessTracking(float delta, nint ob3D) =>
        Bindings.Actor.ProcessTracking(Handle, delta, ob3D);

    /// <inheritdoc cref="Bindings.Actor.PutCreatedPackage"/>
    /// <remarks>Native arguments: pack — RE::TESPackage*. Addresses are borrowed for the call.</remarks>
    public void PutCreatedPackage(nint pack, bool tempPack, bool isACreatedPackage, bool allowFromFurniture) =>
        Bindings.Actor.PutCreatedPackage(Handle, pack, tempPack, isACreatedPackage, allowFromFurniture);

    /// <inheritdoc cref="Bindings.Actor.QSpeakingDone"/>
    public bool IsSpeakingDone =>
        Bindings.Actor.QSpeakingDone(Handle);

    /// <inheritdoc cref="Bindings.Actor.SetCannibal"/>
    public void SetCannibal(bool enabled) =>
        Bindings.Actor.SetCannibal(Handle, enabled);

    /// <inheritdoc cref="Bindings.Actor.SetInDialoguewithPlayer"/>
    public void SetInDialoguewithPlayer(bool flag) =>
        Bindings.Actor.SetInDialoguewithPlayer(Handle, flag);

    /// <inheritdoc cref="Bindings.Actor.SetSpeakingDone"/>
    public void SetSpeakingDone(bool done) =>
        Bindings.Actor.SetSpeakingDone(Handle, done);

    /// <inheritdoc cref="Bindings.Actor.SetVampireFeed"/>
    public void SetVampireFeed(bool enabled) =>
        Bindings.Actor.SetVampireFeed(Handle, enabled);

    /// <inheritdoc cref="Bindings.Actor.StopInteractingQuick"/>
    public void StopInteractingQuick(bool instance, bool moveActor, bool update3D) =>
        Bindings.Actor.StopInteractingQuick(Handle, instance, moveActor, update3D);

    /// <inheritdoc cref="Bindings.Actor.UpdateFeedbackGraphSpeedAndDirection"/>
    /// <remarks>Native arguments: data — const RE::ActorMotionFeedbackOutput&amp;. Addresses are borrowed for the call.</remarks>
    public bool UpdateFeedbackGraphSpeedAndDirection(nint data) =>
        Bindings.Actor.UpdateFeedbackGraphSpeedAndDirection(Handle, data);

    /// <inheritdoc cref="Bindings.Actor.UpdateVoiceTimer"/>
    public void UpdateVoiceTimer(bool force) =>
        Bindings.Actor.UpdateVoiceTimer(Handle, force);
}
