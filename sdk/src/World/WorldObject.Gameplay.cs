using System.Runtime.InteropServices;

namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.Forms;

public sealed partial class WorldObject
{
    /// <inheritdoc cref="Bindings.TESObjectREFR.AddKeyword"/>
    /// <remarks>Native arguments are keyword (<c>RE::BGSKeyword*</c>).</remarks>
    public void AddKeyword(nint keyword) =>
        Bindings.TESObjectREFR.AddKeyword(Handle, keyword);

    /// <inheritdoc cref="Bindings.TESObjectREFR.CheckForCurrentAliasPackage"/>
    public GameForm? CheckForCurrentAliasPackage() =>
        GameForm.FromHandle(Bindings.TESObjectREFR.CheckForCurrentAliasPackage(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.Disable"/>
    public void Disable() =>
        Bindings.TESObjectREFR.Disable(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.DoTrapOverloadad0c9dbce00a2d37"/>
    /// <remarks>Native arguments are trapData (<c>RE::TrapData&amp;</c>).</remarks>
    public void DoTrap(nint trapData) =>
        Bindings.TESObjectREFR.DoTrapOverloadad0c9dbce00a2d37(Handle, trapData);

    /// <inheritdoc cref="Bindings.TESObjectREFR.DoTrapOverload42a560ac4c7d75f1"/>
    /// <remarks>Native arguments are trap (<c>RE::TrapEntry*</c>), target (<c>RE::TargetEntry*</c>).</remarks>
    public void DoTrap(nint trap, nint target) =>
        Bindings.TESObjectREFR.DoTrapOverload42a560ac4c7d75f1(Handle, trap, target);

    /// <inheritdoc cref="Bindings.TESObjectREFR.Enable"/>
    public void Enable(bool resetInventory) =>
        Bindings.TESObjectREFR.Enable(Handle, resetInventory);

    /// <inheritdoc cref="Bindings.TESObjectREFR.FadeCurrentDialogue"/>
    public void FadeCurrentDialogue() =>
        Bindings.TESObjectREFR.FadeCurrentDialogue(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetActorCause"/>
    /// <returns>Borrowed native result (<c>RE::ActorCause*</c>).</returns>
    public nint ActorCauseAddress =>
        Bindings.TESObjectREFR.GetActorCause(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetAllowPromoteToPersistent"/>
    public bool AllowPromoteToPersistent =>
        Bindings.TESObjectREFR.GetAllowPromoteToPersistent(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetCurrentScene"/>
    public GameForm? CurrentScene =>
        GameForm.FromHandle(Bindings.TESObjectREFR.GetCurrentScene(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetDisplayFullName"/>
    public string? DisplayName =>
        Marshal.PtrToStringUTF8(Bindings.TESObjectREFR.GetDisplayFullName(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetEditorDead"/>
    public bool EditorDead =>
        Bindings.TESObjectREFR.GetEditorDead(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetExclusiveBranch"/>
    public GameForm? ExclusiveBranch =>
        GameForm.FromHandle(Bindings.TESObjectREFR.GetExclusiveBranch(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetLinkedRef"/>
    /// <remarks>Native arguments are keyword (<c>RE::BGSKeyword*</c>).</remarks>
    public WorldObject? GetLinkedReference(nint keyword = 0) =>
        FromHandle(Bindings.TESObjectREFR.GetLinkedRef(Handle, keyword));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetMagicCaster"/>
    /// <returns>Borrowed native result (<c>RE::MagicCaster*</c>).</returns>
    public nint GetMagicCaster(int source) =>
        Bindings.TESObjectREFR.GetMagicCaster(Handle, source);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetMagicTarget"/>
    /// <returns>Borrowed native result (<c>RE::MagicTarget*</c>).</returns>
    public nint MagicTargetAddress =>
        Bindings.TESObjectREFR.GetMagicTarget(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetObjectReference"/>
    public GameForm? BaseObject =>
        GameForm.FromHandle(Bindings.TESObjectREFR.GetObjectReference(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetTemplateActorBase"/>
    public GameForm? TemplateActorBase =>
        GameForm.FromHandle(Bindings.TESObjectREFR.GetTemplateActorBase(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetVisualsRace"/>
    public GameForm? VisualsRace =>
        GameForm.FromHandle(Bindings.TESObjectREFR.GetVisualsRace(Handle));

    /// <inheritdoc cref="Bindings.TESObjectREFR.HasKeywordHelper"/>
    /// <remarks>Native arguments are keyword (<c>const RE::BGSKeyword*</c>), data (<c>const RE::TBO_InstanceData*</c>).</remarks>
    public bool HasKeywordHelper(nint keyword, nint data) =>
        Bindings.TESObjectREFR.HasKeywordHelper(Handle, keyword, data);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsChild"/>
    public bool IsChild =>
        Bindings.TESObjectREFR.IsChild(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsDead"/>
    public bool IsDead(bool notEssential) =>
        Bindings.TESObjectREFR.IsDead(Handle, notEssential);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsExplosionOverloadb1bf41c0b1a4b982"/>
    /// <returns>Borrowed native result (<c>RE::Explosion*</c>).</returns>
    public nint ExplosionAddress =>
        Bindings.TESObjectREFR.IsExplosionOverloadb1bf41c0b1a4b982(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsExplosionOverload8b371cded23b51ad"/>
    /// <returns>Borrowed native result (<c>const RE::Explosion*</c>).</returns>
    public nint ReadOnlyExplosionAddress =>
        Bindings.TESObjectREFR.IsExplosionOverload8b371cded23b51ad(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsLeveledCreature"/>
    public bool IsLeveledCreature =>
        Bindings.TESObjectREFR.IsLeveledCreature(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsMarker"/>
    public bool IsMarker =>
        Bindings.TESObjectREFR.IsMarker(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsProjectileOverload2a2ea691bec98546"/>
    /// <returns>Borrowed native result (<c>RE::Projectile*</c>).</returns>
    public nint ProjectileAddress =>
        Bindings.TESObjectREFR.IsProjectileOverload2a2ea691bec98546(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsProjectileOverload1f5aaceaf4e2d299"/>
    /// <returns>Borrowed native result (<c>const RE::Projectile*</c>).</returns>
    public nint ReadOnlyProjectileAddress =>
        Bindings.TESObjectREFR.IsProjectileOverload1f5aaceaf4e2d299(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsTalking"/>
    public bool IsTalking =>
        Bindings.TESObjectREFR.IsTalking(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.MarkAsDeleted"/>
    /// <remarks>Marks the live reference for deletion by the engine.</remarks>
    public void MarkAsDeleted() =>
        Bindings.TESObjectREFR.MarkAsDeleted(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.PauseCurrentDialogue"/>
    public void PauseCurrentDialogue() =>
        Bindings.TESObjectREFR.PauseCurrentDialogue(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.Predestroy"/>
    /// <remarks>Engine lifecycle hook for references already undergoing destruction.</remarks>
    public void PrepareForDestruction() =>
        Bindings.TESObjectREFR.Predestroy(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.QCanUpdateSync"/>
    public bool CanUpdateSynchronously() =>
        Bindings.TESObjectREFR.QCanUpdateSync(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.RemoveKeyword"/>
    /// <remarks>Native arguments are keyword (<c>RE::BGSKeyword*</c>).</remarks>
    public void RemoveKeyword(nint keyword) =>
        Bindings.TESObjectREFR.RemoveKeyword(Handle, keyword);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ResumeCurrentDialogue"/>
    public void ResumeCurrentDialogue() =>
        Bindings.TESObjectREFR.ResumeCurrentDialogue(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SaveGameTest"/>
    public void SaveGameTest() =>
        Bindings.TESObjectREFR.SaveGameTest(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetActionComplete"/>
    public void SetActionComplete(bool value) =>
        Bindings.TESObjectREFR.SetActionComplete(Handle, value);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetActorCause"/>
    /// <remarks>Native arguments are actorCause (<c>RE::ActorCause*</c>).</remarks>
    public void SetActorCause(nint actorCause) =>
        Bindings.TESObjectREFR.SetActorCause(Handle, actorCause);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetCurrentScene"/>
    /// <remarks>Native arguments are scene (<c>RE::BGSScene*</c>).</remarks>
    public void SetCurrentScene(nint scene) =>
        Bindings.TESObjectREFR.SetCurrentScene(Handle, scene);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetDialoguewithPlayer"/>
    /// <remarks>Native arguments are topicInfo (<c>RE::TESTopicInfo*</c>).</remarks>
    public bool SetDialogueWithPlayer(bool flag, bool forceGreet, nint topicInfo) =>
        Bindings.TESObjectREFR.SetDialoguewithPlayer(Handle, flag, forceGreet, topicInfo);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetExclusiveBranch"/>
    /// <remarks>Native arguments are exclusiveBranch (<c>RE::BGSDialogueBranch*</c>).</remarks>
    public void SetExclusiveBranch(nint exclusiveBranch) =>
        Bindings.TESObjectREFR.SetExclusiveBranch(Handle, exclusiveBranch);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetLinkedRef"/>
    /// <remarks>Native arguments are keyword (<c>RE::BGSKeyword*</c>).</remarks>
    public void SetLinkedReference(WorldObject? reference, nint keyword = 0) =>
        Bindings.TESObjectREFR.SetLinkedRef(Handle, reference?.Handle ?? 0, keyword);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetObjectReference"/>
    /// <remarks>Native arguments are baseObject (<c>RE::TESBoundObject*</c>).</remarks>
    public void SetObjectReference(nint baseObject) =>
        Bindings.TESObjectREFR.SetObjectReference(Handle, baseObject);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetRunsInLow"/>
    public void SetRunsInLow(bool enabled) =>
        Bindings.TESObjectREFR.SetRunsInLow(Handle, enabled);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetTemplateActorBase"/>
    /// <remarks>Native arguments are actorBase (<c>RE::TESActorBase*</c>).</remarks>
    public void SetTemplateActorBase(nint actorBase) =>
        Bindings.TESObjectREFR.SetTemplateActorBase(Handle, actorBase);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetWantsDelete"/>
    public void SetWantsDelete(bool shouldDelete) =>
        Bindings.TESObjectREFR.SetWantsDelete(Handle, shouldDelete);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ShouldPerformRevert"/>
    public bool ShouldPerformRevert() =>
        Bindings.TESObjectREFR.ShouldPerformRevert(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.StopCurrentDialogue"/>
    public void StopCurrentDialogue(bool force) =>
        Bindings.TESObjectREFR.StopCurrentDialogue(Handle, force);

    /// <inheritdoc cref="Bindings.TESObjectREFR.TryChangeSkyCellActorsProcessLevel"/>
    public bool TryChangeSkyCellActorsProcessLevel() =>
        Bindings.TESObjectREFR.TryChangeSkyCellActorsProcessLevel(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.TryUpdateActorLastSeenTime"/>
    public void TryUpdateActorLastSeenTime() =>
        Bindings.TESObjectREFR.TryUpdateActorLastSeenTime(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.UpdateInDialogue"/>
    /// <remarks>Native arguments are response (<c>RE::DialogueResponse*</c>).</remarks>
    public bool UpdateInDialogue(nint response, bool flag) =>
        Bindings.TESObjectREFR.UpdateInDialogue(Handle, response, flag);

    /// <inheritdoc cref="Bindings.TESObjectREFR.UpdateSoundCallBack"/>
    public void UpdateSoundCallBack(bool endSceneAction) =>
        Bindings.TESObjectREFR.UpdateSoundCallBack(Handle, endSceneAction);
}
