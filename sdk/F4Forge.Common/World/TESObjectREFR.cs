namespace F4Forge.World;

using F4Forge.AI;
using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.Combat;
using F4Forge.CommonLib;
using F4Forge.Dialogue;
using F4Forge.Forms;
using F4Forge.Geometry;
using F4Forge.Handles;
using F4Forge.Inventory;
using F4Forge.Magic;
using F4Forge.Physics;
using F4Forge.Rendering;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::TESObjectREFR</c>.</summary>
public sealed class TESObjectREFR : CommonLibObject, IGameForm<TESObjectREFR>
{
    internal TESObjectREFR(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESObjectREFR? FromHandle(nint address) => address == 0 ? null : new TESObjectREFR(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x40;

    /// <summary>Accepts all placed references, including actors.</summary>
    public static TESObjectREFR? FromForm(GameForm form)
    {
        ArgumentNullException.ThrowIfNull(form);
        return FromHandle(Bindings.TESForm.IsReferenceOverloade1a2c6c37faec067(form.Handle));
    }

    /// <summary><c>RE::TESObjectREFR::ActivateRef(RE::TESObjectREFR*, RE::TESBoundObject*, int, bool, bool, bool)</c></summary>
    public bool ActivateRef(
        TESObjectREFR? actionRef,
        TESBoundObject? objectToGet,
        int count,
        bool defaultProcessingOnly,
        bool fromScript,
        bool looping) =>
        Bindings.TESObjectREFR.ActivateRef(
            Handle,
            actionRef?.Handle ?? 0,
            objectToGet?.Handle ?? 0,
            count,
            defaultProcessingOnly,
            fromScript,
            looping);

    /// <summary><c>RE::TESObjectREFR::AddDynamicIdleCRC(unsigned int)</c></summary>
    public void AddDynamicIdleCRC(uint crc) =>
        Bindings.TESObjectREFR.AddDynamicIdleCRC(Handle, crc);

    /// <summary><c>RE::TESObjectREFR::AddInventoryItem(RE::TESBoundObject*, RE::BSTSmartPointer&lt;RE::ExtraDataList, RE::BSTSmartPointerIntrusiveRefCount&gt;, unsigned int, RE::TESObjectREFR*, const RE::INSTANCE_FILTER*, RE::TESObjectREFR*)</c></summary>
    public void AddInventoryItem(
        TESBoundObject? @object,
        nint extra,
        uint count,
        TESObjectREFR? oldContainer,
        nint filter,
        TESObjectREFR? overrideRef) =>
        Bindings.TESObjectREFR.AddInventoryItem(
            Handle,
            @object?.Handle ?? 0,
            extra,
            count,
            oldContainer?.Handle ?? 0,
            filter,
            overrideRef?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::AddKeyword(RE::BGSKeyword*)</c></summary>
    public void AddKeyword(BGSKeyword? kwd) =>
        Bindings.TESObjectREFR.AddKeyword(Handle, kwd?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::AddLockChange()</c></summary>
    public void AddLockChange() =>
        Bindings.TESObjectREFR.AddLockChange(Handle);

    /// <summary><c>RE::TESObjectREFR::AddObjectToContainer(RE::TESBoundObject*, RE::BSTSmartPointer&lt;RE::ExtraDataList, RE::BSTSmartPointerIntrusiveRefCount&gt;, int, RE::TESObjectREFR*, RE::ITEM_REMOVE_REASON)</c></summary>
    public void AddObjectToContainer(TESBoundObject? obj, nint extra, int count, TESObjectREFR? oldContainer, int reason) =>
        Bindings.TESObjectREFR.AddObjectToContainer(Handle, obj?.Handle ?? 0, extra, count, oldContainer?.Handle ?? 0, reason);

    /// <summary><c>RE::TESObjectREFR::AddWornItem(RE::TESBoundObject*, RE::BSTSmartPointer&lt;RE::ExtraDataList, RE::BSTSmartPointerIntrusiveRefCount&gt;, int, bool, RE::BGSEquipIndex)</c></summary>
    public bool AddWornItem(TESBoundObject? @object, nint extra, int number, bool forceEquip, nint equipIndex) =>
        Bindings.TESObjectREFR.AddWornItem(Handle, @object?.Handle ?? 0, extra, number, forceEquip, equipIndex);

    /// <summary><c>RE::TESObjectREFR::AddWornOutfitImpl(RE::BGSOutfit*, bool)</c></summary>
    public void AddWornOutfitImpl(BGSOutfit? outfit, bool queueItem) =>
        Bindings.TESObjectREFR.AddWornOutfitImpl(Handle, outfit?.Handle ?? 0, queueItem);

    /// <summary><c>RE::TESObjectREFR::AdjustItemWeight(RE::TESBoundObject&amp;, const RE::BGSInventoryItem::Stack &amp;, float, bool *)</c></summary>
    public float AdjustItemWeight(
        TESBoundObject @object,
        BGSInventoryItemStack stack,
        float weight,
        nint shouldModifyWholeStackOut)
    {
        ArgumentNullException.ThrowIfNull(@object);
        ArgumentNullException.ThrowIfNull(stack);

        return Bindings.TESObjectREFR.AdjustItemWeight(Handle, @object.Handle, stack.Handle, weight, shouldModifyWholeStackOut);
    }

    /// <summary><c>RE::TESObjectREFR::ApplyArtObject(RE::BGSArtObject*, float, RE::TESObjectREFR*, bool, bool, RE::NiAVObject*, bool)</c></summary>
    public nint ApplyArtObject(
        BGSArtObject? art,
        float time,
        TESObjectREFR? facingRef,
        bool attachToCamera,
        bool inheritRotation,
        NiAVObject? a3D,
        bool interfaceEffect) =>
        Bindings.TESObjectREFR.ApplyArtObject(
            Handle,
            art?.Handle ?? 0,
            time,
            facingRef?.Handle ?? 0,
            attachToCamera,
            inheritRotation,
            a3D?.Handle ?? 0,
            interfaceEffect);

    /// <summary><c>RE::TESObjectREFR::ApplyCurrent(float, const RE::hkVector4f&amp;, const RE::hkVector4f&amp;)</c></summary>
    public bool ApplyCurrent(float deltaTime, HkVector4f linVel, HkVector4f arg2)
    {
        ArgumentNullException.ThrowIfNull(linVel);
        ArgumentNullException.ThrowIfNull(arg2);

        return Bindings.TESObjectREFR.ApplyCurrent(Handle, deltaTime, linVel.Handle, arg2.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::ApplyEffectShader(RE::TESEffectShader*, float, RE::TESObjectREFR*, bool, bool, RE::NiAVObject*, bool)</c></summary>
    public nint ApplyEffectShader(
        TESEffectShader? art,
        float time,
        TESObjectREFR? facingRef,
        bool attachToCamera,
        bool inheritRotation,
        NiAVObject? a3D,
        bool interfaceEffect) =>
        Bindings.TESObjectREFR.ApplyEffectShader(
            Handle,
            art?.Handle ?? 0,
            time,
            facingRef?.Handle ?? 0,
            attachToCamera,
            inheritRotation,
            a3D?.Handle ?? 0,
            interfaceEffect);

    /// <summary><c>RE::TESObjectREFR::ApplyMovementDelta(float, const RE::NiPoint3A&amp;, const RE::NiPoint3&amp;)</c></summary>
    public void ApplyMovementDelta(float timeDelta, nint delta, NiPoint3 angleDelta)
    {
        ArgumentNullException.ThrowIfNull(angleDelta);

        Bindings.TESObjectREFR.ApplyMovementDelta(Handle, timeDelta, delta, angleDelta.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::AttachWeapon(const RE::BGSObjectInstanceT&lt;RE::TESObjectWEAP&gt; &amp;, RE::BGSEquipIndex)</c></summary>
    public void AttachWeapon(nint weapon, nint equipIndex) =>
        Bindings.TESObjectREFR.AttachWeapon(Handle, weapon, equipIndex);

    /// <summary><c>RE::TESObjectREFR::CanBeMoved()</c></summary>
    public bool CanBeMoved() =>
        Bindings.TESObjectREFR.CanBeMoved(Handle);

    /// <summary><c>RE::TESObjectREFR::CheckAndFixSkinAndBoneOrder(RE::NiNode&amp;)</c></summary>
    public bool CheckAndFixSkinAndBoneOrder(NiNode nodeToTest)
    {
        ArgumentNullException.ThrowIfNull(nodeToTest);

        return Bindings.TESObjectREFR.CheckAndFixSkinAndBoneOrder(Handle, nodeToTest.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::CheckForCurrentAliasPackage()</c></summary>
    public TESPackage? CheckForCurrentAliasPackage()
    {
        var result = Bindings.TESObjectREFR.CheckForCurrentAliasPackage(Handle);
        return ShareLifetime(TESPackage.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::ClampToGround()</c></summary>
    public bool ClampToGround() =>
        Bindings.TESObjectREFR.ClampToGround(Handle);

    /// <summary><c>RE::TESObjectREFR::ClearAll3DUpdateFlags()</c></summary>
    public void ClearAll3DUpdateFlags() =>
        Bindings.TESObjectREFR.ClearAll3DUpdateFlags(Handle);

    /// <summary><c>RE::TESObjectREFR::CollectPickNodes()</c></summary>
    public void CollectPickNodes() =>
        Bindings.TESObjectREFR.CollectPickNodes(Handle);

    /// <summary><c>RE::TESObjectREFR::CreateInventoryList(const RE::TESContainer*)</c></summary>
    public void CreateInventoryList(TESContainer? container) =>
        Bindings.TESObjectREFR.CreateInventoryList(Handle, container?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::DestroyInventoryList()</c></summary>
    public void DestroyInventoryList() =>
        Bindings.TESObjectREFR.DestroyInventoryList(Handle);

    /// <summary><c>RE::TESObjectREFR::DetachHavok(RE::NiAVObject*)</c></summary>
    public bool DetachHavok(NiAVObject? obj3D) =>
        Bindings.TESObjectREFR.DetachHavok(Handle, obj3D?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::Disable()</c></summary>
    public void Disable() =>
        Bindings.TESObjectREFR.Disable(Handle);

    /// <summary><c>RE::TESObjectREFR::DoMoveToHigh()</c></summary>
    public void DoMoveToHigh() =>
        Bindings.TESObjectREFR.DoMoveToHigh(Handle);

    /// <summary><c>RE::TESObjectREFR::DoTrap(RE::TrapData&amp;)</c></summary>
    public void DoTrap(nint trapData) =>
        Bindings.TESObjectREFR.DoTrapOverloadad0c9dbce00a2d37(Handle, trapData);

    /// <summary><c>RE::TESObjectREFR::DoTrap(RE::TrapEntry*, RE::TargetEntry*)</c></summary>
    public void DoTrap(nint trap, nint target) =>
        Bindings.TESObjectREFR.DoTrapOverload42a560ac4c7d75f1(Handle, trap, target);

    /// <summary><c>RE::TESObjectREFR::DoesFloat() const</c></summary>
    public bool DoesFloat() =>
        Bindings.TESObjectREFR.DoesFloat(Handle);

    /// <summary><c>RE::TESObjectREFR::Enable(bool)</c></summary>
    public void Enable(bool resetInventory) =>
        Bindings.TESObjectREFR.Enable(Handle, resetInventory);

    /// <summary><c>RE::TESObjectREFR::FadeCurrentDialogue()</c></summary>
    public void FadeCurrentDialogue() =>
        Bindings.TESObjectREFR.FadeCurrentDialogue(Handle);

    /// <summary><c>RE::TESObjectREFR::FindAndWriteStackDataForInventoryItem(RE::TESBoundObject*, RE::BGSInventoryItem::StackDataCompareFunctor &amp;, RE::BGSInventoryItem::StackDataWriteFunctor &amp;, bool (*)(RE::TESBoundObject *, RE::TESBoundObject *), bool)</c></summary>
    public void FindAndWriteStackDataForInventoryItem(
        TESBoundObject? @object,
        BGSInventoryItemStackDataCompareFunctor compareFunc,
        BGSInventoryItemStackDataWriteFunctor writeFunc,
        bool enableObjCompFn,
        bool alwaysContinue)
    {
        ArgumentNullException.ThrowIfNull(compareFunc);
        ArgumentNullException.ThrowIfNull(writeFunc);

        Bindings.TESObjectREFR.FindAndWriteStackDataForInventoryItem(
            Handle,
            @object?.Handle ?? 0,
            compareFunc.Handle,
            writeFunc.Handle,
            enableObjCompFn,
            alwaysContinue);
    }

    /// <summary><c>RE::TESObjectREFR::FindReferenceFor3D(const RE::NiAVObject*)</c></summary>
    public static TESObjectREFR? FindReferenceFor3D(NiAVObject? opbject3D)
    {
        var result = Bindings.TESObjectREFR.FindReferenceFor3D(opbject3D?.Handle ?? 0);
        return TESObjectREFR.FromHandle(result);
    }

    /// <summary><c>RE::TESObjectREFR::ForceEditorLocation(RE::BGSLocation*)</c></summary>
    public void ForceEditorLocation(BGSLocation? location) =>
        Bindings.TESObjectREFR.ForceEditorLocation(Handle, location?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::Get3D() const</c></summary>
    public NiAVObject? Get3D()
    {
        var result = Bindings.TESObjectREFR.Get3DOverloadf3d76af9cce1e075(Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::Get3D(bool) const</c></summary>
    public NiAVObject? Get3D(bool firstPerson)
    {
        var result = Bindings.TESObjectREFR.Get3DOverload41dfbd8809038ac1(Handle, firstPerson);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetActorCause() const</c></summary>
    public nint GetActorCause() =>
        Bindings.TESObjectREFR.GetActorCause(Handle);

    /// <summary><c>RE::TESObjectREFR::GetActorHeightOrRefBound() const</c></summary>
    public float GetActorHeightOrRefBound() =>
        Bindings.TESObjectREFR.GetActorHeightOrRefBound(Handle);

    /// <summary><c>RE::TESObjectREFR::GetActorWidthOrRefDiameter() const</c></summary>
    public float GetActorWidthOrRefDiameter() =>
        Bindings.TESObjectREFR.GetActorWidthOrRefDiameter(Handle);

    /// <summary><c>RE::TESObjectREFR::GetAllowPromoteToPersistent() const</c></summary>
    public bool GetAllowPromoteToPersistent() =>
        Bindings.TESObjectREFR.GetAllowPromoteToPersistent(Handle);

    /// <summary><c>RE::TESObjectREFR::GetBehaviorRootData(bool, RE::BSTArray&lt;RE::BGSBehaviorRootData, RE::BSScrapArrayAllocator&gt; &amp;) const</c></summary>
    public bool GetBehaviorRootData(bool onlyCollectActiveRoots, nint behaviorRoots) =>
        Bindings.TESObjectREFR.GetBehaviorRootData(Handle, onlyCollectActiveRoots, behaviorRoots);

    /// <summary><c>RE::TESObjectREFR::GetBehaviorRootNameOverrides(RE::BSTArray&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSScrapArrayAllocator&gt; &amp;) const</c></summary>
    public bool GetBehaviorRootNameOverrides(nint behaviorRoots) =>
        Bindings.TESObjectREFR.GetBehaviorRootNameOverrides(Handle, behaviorRoots);

    /// <summary><c>RE::TESObjectREFR::GetBehaviorRootNameReplacement(RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool GetBehaviorRootNameReplacement(DetailBSFixedStringOfCharAndFalse rootNameReplacement)
    {
        ArgumentNullException.ThrowIfNull(rootNameReplacement);

        return Bindings.TESObjectREFR.GetBehaviorRootNameReplacement(Handle, rootNameReplacement.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::GetBiped() const</c></summary>
    public nint GetBiped() =>
        Bindings.TESObjectREFR.GetBipedOverload5fb4a93426386e20(Handle);

    /// <summary><c>RE::TESObjectREFR::GetBiped(bool) const</c></summary>
    public nint GetBiped(bool firstPerson) =>
        Bindings.TESObjectREFR.GetBipedOverload3a3dd99b4aec5a80(Handle, firstPerson);

    /// <summary><c>RE::TESObjectREFR::GetBoundMax() const</c></summary>
    public OwnedValue<NiPoint3> GetBoundMax()
    {
        var result = Bindings.TESObjectREFR.GetBoundMax(Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::TESObjectREFR::GetBoundMin() const</c></summary>
    public OwnedValue<NiPoint3> GetBoundMin()
    {
        var result = Bindings.TESObjectREFR.GetBoundMin(Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::TESObjectREFR::GetCurrent3D() const</c></summary>
    public NiAVObject? GetCurrent3D()
    {
        var result = Bindings.TESObjectREFR.GetCurrent3D(Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetCurrentBiped() const</c></summary>
    public nint GetCurrentBiped() =>
        Bindings.TESObjectREFR.GetCurrentBiped(Handle);

    /// <summary><c>RE::TESObjectREFR::GetCurrentLocation() const</c></summary>
    public BGSLocation? GetCurrentLocation()
    {
        var result = Bindings.TESObjectREFR.GetCurrentLocation(Handle);
        return ShareLifetime(BGSLocation.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetCurrentScene() const</c></summary>
    public BGSScene? GetCurrentScene()
    {
        var result = Bindings.TESObjectREFR.GetCurrentScene(Handle);
        return ShareLifetime(BGSScene.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetDecalGroup() const</c></summary>
    public nint GetDecalGroup() =>
        Bindings.TESObjectREFR.GetDecalGroup(Handle);

    /// <summary><c>RE::TESObjectREFR::GetDisplayFullName()</c></summary>
    public nint GetDisplayFullName() =>
        Bindings.TESObjectREFR.GetDisplayFullName(Handle);

    /// <summary><c>RE::TESObjectREFR::GetDistanceFromPoint(const RE::NiPoint3&amp;) const</c></summary>
    public float GetDistanceFromPoint(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        return Bindings.TESObjectREFR.GetDistanceFromPoint(Handle, point.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::GetDistanceFromReference(const RE::TESObjectREFR*, bool, bool) const</c></summary>
    public float GetDistanceFromReference(TESObjectREFR? @ref, bool disabled, bool sameSpace) =>
        Bindings.TESObjectREFR.GetDistanceFromReference(Handle, @ref?.Handle ?? 0, disabled, sameSpace);

    /// <summary><c>RE::TESObjectREFR::GetDistanceSqFromPoint(const RE::NiPoint3&amp;) const</c></summary>
    public float GetDistanceSqFromPoint(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        return Bindings.TESObjectREFR.GetDistanceSqFromPoint(Handle, point.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::GetDistanceSqFromReference(const RE::TESObjectREFR*, bool, bool, bool) const</c></summary>
    public float GetDistanceSqFromReference(TESObjectREFR? @ref, bool disabled, bool sameSpace, bool diffZHeight) =>
        Bindings.TESObjectREFR.GetDistanceSqFromReference(Handle, @ref?.Handle ?? 0, disabled, sameSpace, diffZHeight);

    /// <summary><c>RE::TESObjectREFR::GetEditorDead() const</c></summary>
    public bool GetEditorDead() =>
        Bindings.TESObjectREFR.GetEditorDead(Handle);

    /// <summary><c>RE::TESObjectREFR::GetEditorLocation() const</c></summary>
    public BGSLocation? GetEditorLocation()
    {
        var result = Bindings.TESObjectREFR.GetEditorLocationOverload389edbde93286034(Handle);
        return ShareLifetime(BGSLocation.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetEditorLocation(RE::NiPoint3&amp;, RE::NiPoint3&amp;, RE::TESForm *&amp;, RE::TESForm*)</c></summary>
    public bool GetEditorLocation(
        NiPoint3 originalLocation,
        NiPoint3 originalAngle,
        nint locationFormOut,
        TESForm? locationForm)
    {
        ArgumentNullException.ThrowIfNull(originalLocation);
        ArgumentNullException.ThrowIfNull(originalAngle);

        return Bindings.TESObjectREFR.GetEditorLocationOverload3f9a937f8cf8fa49(
            Handle,
            originalLocation.Handle,
            originalAngle.Handle,
            locationFormOut,
            locationForm?.Handle ?? 0);
    }

    /// <summary><c>RE::TESObjectREFR::GetExclusiveBranch() const</c></summary>
    public BGSDialogueBranch? GetExclusiveBranch()
    {
        var result = Bindings.TESObjectREFR.GetExclusiveBranch(Handle);
        return ShareLifetime(BGSDialogueBranch.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetFaceNode()</c></summary>
    public nint GetFaceNode() =>
        Bindings.TESObjectREFR.GetFaceNode(Handle);

    /// <summary><c>RE::TESObjectREFR::GetFaceNodeSkinned()</c></summary>
    public nint GetFaceNodeSkinned() =>
        Bindings.TESObjectREFR.GetFaceNodeSkinned(Handle);

    /// <summary><c>RE::TESObjectREFR::GetFullLODRef() const</c></summary>
    public bool GetFullLODRef() =>
        Bindings.TESObjectREFR.GetFullLODRef(Handle);

    /// <summary><c>RE::TESObjectREFR::GetFullyLoaded3D() const</c></summary>
    public NiAVObject? GetFullyLoaded3D()
    {
        var result = Bindings.TESObjectREFR.GetFullyLoaded3D(Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetGoldAmount()</c></summary>
    public long GetGoldAmount() =>
        Bindings.TESObjectREFR.GetGoldAmount(Handle);

    /// <summary><c>RE::TESObjectREFR::GetHandle()</c></summary>
    public OwnedValue<WorldReferenceHandle> GetHandle()
    {
        var result = Bindings.TESObjectREFR.GetHandle(Handle);
        return OwnedValue<WorldReferenceHandle>.Create(result, static address => new WorldReferenceHandle(address));
    }

    /// <summary><c>RE::TESObjectREFR::GetHasOwner()</c></summary>
    public bool GetHasOwner() =>
        Bindings.TESObjectREFR.GetHasOwner(Handle);

    /// <summary><c>RE::TESObjectREFR::GetInventoryObjectCount(const RE::TESBoundObject*)</c></summary>
    public uint GetInventoryObjectCount(TESBoundObject? @object) =>
        Bindings.TESObjectREFR.GetInventoryObjectCount(Handle, @object?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::GetItemCount(unsigned int &amp;, RE::TESForm*, bool)</c></summary>
    public unsafe bool GetItemCount(ref uint count, TESForm? item, bool countComponent)
    {
        fixed (uint* countPointer = &count)
        {
            return Bindings.TESObjectREFR.GetItemCount(Handle, (nint)countPointer, item?.Handle ?? 0, countComponent);
        }
    }

    /// <summary><c>RE::TESObjectREFR::GetLinearVelocity(RE::NiPoint3&amp;) const</c></summary>
    public void GetLinearVelocity(NiPoint3 velocity)
    {
        ArgumentNullException.ThrowIfNull(velocity);

        Bindings.TESObjectREFR.GetLinearVelocity(Handle, velocity.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::GetLinkedRef(RE::BGSKeyword*)</c></summary>
    public TESObjectREFR? GetLinkedRef(BGSKeyword? keyword)
    {
        var result = Bindings.TESObjectREFR.GetLinkedRef(Handle, keyword?.Handle ?? 0);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetLock()</c></summary>
    public REFRLOCK? GetLock()
    {
        var result = Bindings.TESObjectREFR.GetLock(Handle);
        return ShareLifetime(REFRLOCK.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetLookingAtLocation() const</c></summary>
    public OwnedValue<NiPoint3> GetLookingAtLocation()
    {
        var result = Bindings.TESObjectREFR.GetLookingAtLocation(Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::TESObjectREFR::GetMagicCaster(RE::MagicSystem::CastingSource)</c></summary>
    public nint GetMagicCaster(int source) =>
        Bindings.TESObjectREFR.GetMagicCaster(Handle, source);

    /// <summary><c>RE::TESObjectREFR::GetMagicTarget()</c></summary>
    public MagicTarget? GetMagicTarget()
    {
        var result = Bindings.TESObjectREFR.GetMagicTarget(Handle);
        return ShareLifetime(MagicTarget.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetMapMarkerData()</c></summary>
    public nint GetMapMarkerData() =>
        Bindings.TESObjectREFR.GetMapMarkerData(Handle);

    /// <summary><c>RE::TESObjectREFR::GetObjectCenter(RE::NiPoint3&amp;)</c></summary>
    public void GetObjectCenter(NiPoint3 center)
    {
        ArgumentNullException.ThrowIfNull(center);

        Bindings.TESObjectREFR.GetObjectCenter(Handle, center.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::GetObjectReference() const</c></summary>
    public TESBoundObject? GetObjectReference()
    {
        var result = Bindings.TESObjectREFR.GetObjectReference(Handle);
        return ShareLifetime(TESBoundObject.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetOwner()</c></summary>
    public TESForm? GetOwner()
    {
        var result = Bindings.TESObjectREFR.GetOwner(Handle);
        return ShareLifetime(TESForm.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetParentCell() const</c></summary>
    public TESObjectCELL? GetParentCell()
    {
        var result = Bindings.TESObjectREFR.GetParentCell(Handle);
        return ShareLifetime(TESObjectCELL.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetPhysicsTransform(RE::NiTransform&amp;) const</c></summary>
    public void GetPhysicsTransform(NiTransform outTransform)
    {
        ArgumentNullException.ThrowIfNull(outTransform);

        Bindings.TESObjectREFR.GetPhysicsTransform(Handle, outTransform.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::GetPosition() const</c></summary>
    public OwnedValue<NiPoint3> GetPosition()
    {
        var result = Bindings.TESObjectREFR.GetPosition(Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::TESObjectREFR::GetPositionX() const</c></summary>
    public float GetPositionX() =>
        Bindings.TESObjectREFR.GetPositionX(Handle);

    /// <summary><c>RE::TESObjectREFR::GetPositionY() const</c></summary>
    public float GetPositionY() =>
        Bindings.TESObjectREFR.GetPositionY(Handle);

    /// <summary><c>RE::TESObjectREFR::GetPositionZ() const</c></summary>
    public float GetPositionZ() =>
        Bindings.TESObjectREFR.GetPositionZ(Handle);

    /// <summary><c>RE::TESObjectREFR::GetPreviousDynamicIdleCRCS(unsigned int *, unsigned int) const</c></summary>
    public void GetPreviousDynamicIdleCRCS(nint crcs, uint requestSize) =>
        Bindings.TESObjectREFR.GetPreviousDynamicIdleCRCS(Handle, crcs, requestSize);

    /// <summary><c>RE::TESObjectREFR::GetRelevantWaterHeight()</c></summary>
    public float GetRelevantWaterHeight() =>
        Bindings.TESObjectREFR.GetRelevantWaterHeight(Handle);

    /// <summary><c>RE::TESObjectREFR::GetSaveParentCell() const</c></summary>
    public TESObjectCELL? GetSaveParentCell()
    {
        var result = Bindings.TESObjectREFR.GetSaveParentCell(Handle);
        return ShareLifetime(TESObjectCELL.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetSequencer() const</c></summary>
    public nint GetSequencer() =>
        Bindings.TESObjectREFR.GetSequencer(Handle);

    /// <summary><c>RE::TESObjectREFR::GetStartingAngle()</c></summary>
    public OwnedValue<NiPoint3> GetStartingAngle()
    {
        var result = Bindings.TESObjectREFR.GetStartingAngle(Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::TESObjectREFR::GetStartingLocation()</c></summary>
    public OwnedValue<NiPoint3> GetStartingLocation()
    {
        var result = Bindings.TESObjectREFR.GetStartingLocation(Handle);
        return OwnedValue<NiPoint3>.Create(result, static address => new NiPoint3(address));
    }

    /// <summary><c>RE::TESObjectREFR::GetTESModel() const</c></summary>
    public TESModel? GetTESModel()
    {
        var result = Bindings.TESObjectREFR.GetTESModel(Handle);
        return ShareLifetime(TESModel.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetTemplateActorBase()</c></summary>
    public TESActorBase? GetTemplateActorBase()
    {
        var result = Bindings.TESObjectREFR.GetTemplateActorBase(Handle);
        return ShareLifetime(TESActorBase.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetVisualsRace() const</c></summary>
    public TESRace? GetVisualsRace()
    {
        var result = Bindings.TESObjectREFR.GetVisualsRace(Handle);
        return ShareLifetime(TESRace.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::GetWeightInContainer()</c></summary>
    public float GetWeightInContainer() =>
        Bindings.TESObjectREFR.GetWeightInContainer(Handle);

    /// <summary><c>RE::TESObjectREFR::HasContainer()</c></summary>
    public BaseFormComponent? HasContainer()
    {
        var result = Bindings.TESObjectREFR.HasContainer(Handle);
        return ShareLifetime(BaseFormComponent.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::HasKeywordHelper(const RE::BGSKeyword*, const RE::TBO_InstanceData*) const</c></summary>
    public bool HasKeywordHelper(BGSKeyword? keyword, TBOInstanceData? data) =>
        Bindings.TESObjectREFR.HasKeywordHelper(Handle, keyword?.Handle ?? 0, data?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::InitDefaultWornImpl(bool, bool)</c></summary>
    public void InitDefaultWornImpl(bool weapon, bool allowChanges) =>
        Bindings.TESObjectREFR.InitDefaultWornImpl(Handle, weapon, allowChanges);

    /// <summary><c>RE::TESObjectREFR::InitHavok()</c></summary>
    public void InitHavok() =>
        Bindings.TESObjectREFR.InitHavok(Handle);

    /// <summary><c>RE::TESObjectREFR::InitNonNPCAnimation(RE::NiNode&amp;)</c></summary>
    public bool InitNonNPCAnimation(NiNode nodeForAnim)
    {
        ArgumentNullException.ThrowIfNull(nodeForAnim);

        return Bindings.TESObjectREFR.InitNonNPCAnimation(Handle, nodeForAnim.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::Is3rdPersonVisible() const</c></summary>
    public bool Is3rdPersonVisible() =>
        Bindings.TESObjectREFR.Is3rdPersonVisible(Handle);

    /// <summary><c>RE::TESObjectREFR::IsAnOwner(RE::Actor*, bool, bool)</c></summary>
    public bool IsAnOwner(Actor? testOwner, bool useFaction, bool requiresOwner) =>
        Bindings.TESObjectREFR.IsAnOwner(Handle, testOwner?.Handle ?? 0, useFaction, requiresOwner);

    /// <summary><c>RE::TESObjectREFR::IsChild() const</c></summary>
    public bool IsChild() =>
        Bindings.TESObjectREFR.IsChild(Handle);

    /// <summary><c>RE::TESObjectREFR::IsCrimeToActivate()</c></summary>
    public bool IsCrimeToActivate() =>
        Bindings.TESObjectREFR.IsCrimeToActivate(Handle);

    /// <summary><c>RE::TESObjectREFR::IsDead(bool) const</c></summary>
    public bool IsDead(bool notEssential) =>
        Bindings.TESObjectREFR.IsDead(Handle, notEssential);

    /// <summary><c>RE::TESObjectREFR::IsDecalRef()</c></summary>
    public bool IsDecalRef() =>
        Bindings.TESObjectREFR.IsDecalRef(Handle);

    /// <summary><c>RE::TESObjectREFR::IsExplosion()</c></summary>
    public Explosion? IsExplosion()
    {
        var result = Bindings.TESObjectREFR.IsExplosionOverloadb1bf41c0b1a4b982(Handle);
        return ShareLifetime(Explosion.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::IsExplosion() const</c></summary>
    public Explosion? IsExplosionReadOnly()
    {
        var result = Bindings.TESObjectREFR.IsExplosionOverload8b371cded23b51ad(Handle);
        return ShareLifetime(Explosion.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::IsInWater()</c></summary>
    public bool IsInWater() =>
        Bindings.TESObjectREFR.IsInWater(Handle);

    /// <summary><c>RE::TESObjectREFR::IsLeveledCreature()</c></summary>
    public bool IsLeveledCreature() =>
        Bindings.TESObjectREFR.IsLeveledCreature(Handle);

    /// <summary><c>RE::TESObjectREFR::IsMarker()</c></summary>
    public bool IsMarker() =>
        Bindings.TESObjectREFR.IsMarker(Handle);

    /// <summary><c>RE::TESObjectREFR::IsProjectile()</c></summary>
    public Projectile? IsProjectile()
    {
        var result = Bindings.TESObjectREFR.IsProjectileOverload2a2ea691bec98546(Handle);
        return ShareLifetime(Projectile.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::IsProjectile() const</c></summary>
    public Projectile? IsProjectileReadOnly()
    {
        var result = Bindings.TESObjectREFR.IsProjectileOverload1f5aaceaf4e2d299(Handle);
        return ShareLifetime(Projectile.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::IsReadyForAttach(const RE::IO_TASK_PRIORITY &amp;) const</c></summary>
    public bool IsReadyForAttach(nint priority) =>
        Bindings.TESObjectREFR.IsReadyForAttach(Handle, priority);

    /// <summary><c>RE::TESObjectREFR::IsTalking() const</c></summary>
    public bool IsTalking() =>
        Bindings.TESObjectREFR.IsTalking(Handle);

    /// <summary><c>RE::TESObjectREFR::Load3D(bool)</c></summary>
    public NiAVObject? Load3D(bool backgroundLoading)
    {
        var result = Bindings.TESObjectREFR.Load3D(Handle, backgroundLoading);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::TESObjectREFR::MarkAsDeleted()</c></summary>
    public void MarkAsDeleted() =>
        Bindings.TESObjectREFR.MarkAsDeleted(Handle);

    /// <summary><c>RE::TESObjectREFR::ModifyAnimationUpdateData(RE::BSAnimationUpdateData&amp;)</c></summary>
    public void ModifyAnimationUpdateData(nint updateData) =>
        Bindings.TESObjectREFR.ModifyAnimationUpdateData(Handle, updateData);

    /// <summary><c>RE::TESObjectREFR::MoveHavok(bool)</c></summary>
    public void MoveHavok(bool forceRec) =>
        Bindings.TESObjectREFR.MoveHavok(Handle, forceRec);

    /// <summary><c>RE::TESObjectREFR::MoveRefToNewSpace(RE::TESObjectCELL*, RE::TESWorldSpace*)</c></summary>
    public void MoveRefToNewSpace(TESObjectCELL? interior, TESWorldSpace? world) =>
        Bindings.TESObjectREFR.MoveRefToNewSpace(Handle, interior?.Handle ?? 0, world?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::OnAddCellPerformQueueReference(RE::TESObjectCELL&amp;) const</c></summary>
    public bool OnAddCellPerformQueueReference(TESObjectCELL cell)
    {
        ArgumentNullException.ThrowIfNull(cell);

        return Bindings.TESObjectREFR.OnAddCellPerformQueueReference(Handle, cell.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::OnHeadInitialized()</c></summary>
    public void OnHeadInitialized() =>
        Bindings.TESObjectREFR.OnHeadInitialized(Handle);

    /// <summary><c>RE::TESObjectREFR::PauseCurrentDialogue()</c></summary>
    public void PauseCurrentDialogue() =>
        Bindings.TESObjectREFR.PauseCurrentDialogue(Handle);

    /// <summary><c>RE::TESObjectREFR::PopulateGraphProjectsToLoad(const RE::NiAVObject*, RE::BSTArray&lt;RE::BSStringT&lt;char, 260, RE::FixedLengthMemoryManagementPol&gt;, RE::BSScrapArrayAllocator&gt; &amp;) const</c></summary>
    public bool PopulateGraphProjectsToLoad(NiAVObject? obj3D, nint projectFilenames) =>
        Bindings.TESObjectREFR.PopulateGraphProjectsToLoad(Handle, obj3D?.Handle ?? 0, projectFilenames);

    /// <summary><c>RE::TESObjectREFR::PostRemoveWornObject(const RE::BGSObjectInstance&amp;, const RE::BGSEquipSlot*)</c></summary>
    public void PostRemoveWornObject(BGSObjectInstance @object, BGSEquipSlot? equipSlot)
    {
        ArgumentNullException.ThrowIfNull(@object);

        Bindings.TESObjectREFR.PostRemoveWornObject(Handle, @object.Handle, equipSlot?.Handle ?? 0);
    }

    /// <summary><c>RE::TESObjectREFR::PreModelLoaderQueueing()</c></summary>
    public void PreModelLoaderQueueing() =>
        Bindings.TESObjectREFR.PreModelLoaderQueueing(Handle);

    /// <summary><c>RE::TESObjectREFR::Predestroy()</c></summary>
    public void Predestroy() =>
        Bindings.TESObjectREFR.Predestroy(Handle);

    /// <summary><c>RE::TESObjectREFR::ProcessInWater(RE::hknpBodyId, float, float)</c></summary>
    public bool ProcessInWater(nint bodyID, float waterHeight, float deltaTime) =>
        Bindings.TESObjectREFR.ProcessInWater(Handle, bodyID, waterHeight, deltaTime);

    /// <summary><c>RE::TESObjectREFR::QCanUpdateSync() const</c></summary>
    public bool QCanUpdateSync() =>
        Bindings.TESObjectREFR.QCanUpdateSync(Handle);

    /// <summary><c>RE::TESObjectREFR::RebuildBendableSpline(bool, RE::NiAVObject*)</c></summary>
    public void RebuildBendableSpline(bool rebuildCollision, NiAVObject? target) =>
        Bindings.TESObjectREFR.RebuildBendableSpline(Handle, rebuildCollision, target?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::Release3DRelatedData()</c></summary>
    public void Release3DRelatedData() =>
        Bindings.TESObjectREFR.Release3DRelatedData(Handle);

    /// <summary><c>RE::TESObjectREFR::RemoveAllObjectsWorn()</c></summary>
    public void RemoveAllObjectsWorn() =>
        Bindings.TESObjectREFR.RemoveAllObjectsWorn(Handle);

    /// <summary><c>RE::TESObjectREFR::RemoveItem(RE::TESObjectREFR::RemoveItemData &amp;)</c></summary>
    public OwnedValue<WorldReferenceHandle> RemoveItem(TESObjectREFRRemoveItemData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        var result = Bindings.TESObjectREFR.RemoveItem(Handle, data.Handle);
        return OwnedValue<WorldReferenceHandle>.Create(result, static address => new WorldReferenceHandle(address));
    }

    /// <summary><c>RE::TESObjectREFR::RemoveKeyword(RE::BGSKeyword*)</c></summary>
    public void RemoveKeyword(BGSKeyword? keyworld) =>
        Bindings.TESObjectREFR.RemoveKeyword(Handle, keyworld?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::RemoveWeapon(const RE::BGSObjectInstanceT&lt;RE::TESObjectWEAP&gt; &amp;, RE::BGSEquipIndex, bool)</c></summary>
    public void RemoveWeapon(nint weapon, nint equipIndex, bool queue3DTasks) =>
        Bindings.TESObjectREFR.RemoveWeapon(Handle, weapon, equipIndex, queue3DTasks);

    /// <summary><c>RE::TESObjectREFR::ResetInventory(bool)</c></summary>
    public void ResetInventory(bool leveledOnly) =>
        Bindings.TESObjectREFR.ResetInventory(Handle, leveledOnly);

    /// <summary><c>RE::TESObjectREFR::ResumeCurrentDialogue()</c></summary>
    public void ResumeCurrentDialogue() =>
        Bindings.TESObjectREFR.ResumeCurrentDialogue(Handle);

    /// <summary><c>RE::TESObjectREFR::SaveGameTest()</c></summary>
    public void SaveGameTest() =>
        Bindings.TESObjectREFR.SaveGameTest(Handle);

    /// <summary><c>RE::TESObjectREFR::SendContainerChangedEvent(const RE::TESObjectREFR*, const RE::TESObjectREFR*, const RE::TESBoundObject*, int, unsigned int, unsigned short) const</c></summary>
    public void SendContainerChangedEvent(
        TESObjectREFR? oldContainer,
        TESObjectREFR? apNewContainer,
        TESBoundObject? baseObject,
        int count,
        uint referenceFormID,
        ushort uniqueID) =>
        Bindings.TESObjectREFR.SendContainerChangedEvent(
            Handle,
            oldContainer?.Handle ?? 0,
            apNewContainer?.Handle ?? 0,
            baseObject?.Handle ?? 0,
            count,
            referenceFormID,
            uniqueID);

    /// <summary><c>RE::TESObjectREFR::Set3D(RE::NiAVObject*, bool)</c></summary>
    public void Set3D(NiAVObject? @object, bool queue3DTasks) =>
        Bindings.TESObjectREFR.Set3D(Handle, @object?.Handle ?? 0, queue3DTasks);

    /// <summary><c>RE::TESObjectREFR::Set3DUpdateFlag(RE::RESET_3D_FLAGS)</c></summary>
    public void Set3DUpdateFlag(int flag) =>
        Bindings.TESObjectREFR.Set3DUpdateFlag(Handle, flag);

    /// <summary><c>RE::TESObjectREFR::SetActionComplete(bool)</c></summary>
    public void SetActionComplete(bool @value) =>
        Bindings.TESObjectREFR.SetActionComplete(Handle, @value);

    /// <summary><c>RE::TESObjectREFR::SetActorCause(RE::ActorCause*)</c></summary>
    public void SetActorCause(nint actorCause) =>
        Bindings.TESObjectREFR.SetActorCause(Handle, actorCause);

    /// <summary><c>RE::TESObjectREFR::SetAngleOnReference(const RE::NiPoint3&amp;)</c></summary>
    public void SetAngleOnReference(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        Bindings.TESObjectREFR.SetAngleOnReference(Handle, point.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::SetBiped(const RE::BSTSmartPointer&lt;RE::BipedAnim, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void SetBiped(nint biped) =>
        Bindings.TESObjectREFR.SetBiped(Handle, biped);

    /// <summary><c>RE::TESObjectREFR::SetCurrentScene(RE::BGSScene*)</c></summary>
    public void SetCurrentScene(BGSScene? scene) =>
        Bindings.TESObjectREFR.SetCurrentScene(Handle, scene?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::SetDialoguewithPlayer(bool, bool, RE::TESTopicInfo*)</c></summary>
    public bool SetDialoguewithPlayer(bool flag, bool forceGreet, TESTopicInfo? topicInfo) =>
        Bindings.TESObjectREFR.SetDialoguewithPlayer(Handle, flag, forceGreet, topicInfo?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::SetDisplayGeometry(bool)</c></summary>
    public void SetDisplayGeometry(bool arg0) =>
        Bindings.TESObjectREFR.SetDisplayGeometry(Handle, arg0);

    /// <summary><c>RE::TESObjectREFR::SetEquipStateLocked(RE::TESBoundObject*, bool)</c></summary>
    public void SetEquipStateLocked(TESBoundObject? @object, bool @lock) =>
        Bindings.TESObjectREFR.SetEquipStateLocked(Handle, @object?.Handle ?? 0, @lock);

    /// <summary><c>RE::TESObjectREFR::SetExclusiveBranch(RE::BGSDialogueBranch*)</c></summary>
    public void SetExclusiveBranch(BGSDialogueBranch? exclusiveBranch) =>
        Bindings.TESObjectREFR.SetExclusiveBranch(Handle, exclusiveBranch?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::SetFullLODRef(bool)</c></summary>
    public void SetFullLODRef(bool val) =>
        Bindings.TESObjectREFR.SetFullLODRef(Handle, val);

    /// <summary><c>RE::TESObjectREFR::SetLinkedRef(RE::TESObjectREFR*, RE::BGSKeyword*)</c></summary>
    public void SetLinkedRef(TESObjectREFR? @ref, BGSKeyword? keyword) =>
        Bindings.TESObjectREFR.SetLinkedRef(Handle, @ref?.Handle ?? 0, keyword?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::SetLocationOnReference(const RE::NiPoint3&amp;)</c></summary>
    public void SetLocationOnReference(NiPoint3 point)
    {
        ArgumentNullException.ThrowIfNull(point);

        Bindings.TESObjectREFR.SetLocationOnReference(Handle, point.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::SetMovementComplete(bool)</c></summary>
    public void SetMovementComplete(bool arg0) =>
        Bindings.TESObjectREFR.SetMovementComplete(Handle, arg0);

    /// <summary><c>RE::TESObjectREFR::SetObjectReference(RE::TESBoundObject*)</c></summary>
    public void SetObjectReference(TESBoundObject? @object) =>
        Bindings.TESObjectREFR.SetObjectReference(Handle, @object?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::SetParentCell(RE::TESObjectCELL*)</c></summary>
    public void SetParentCell(TESObjectCELL? cell) =>
        Bindings.TESObjectREFR.SetParentCell(Handle, cell?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::SetRunsInLow(bool)</c></summary>
    public void SetRunsInLow(bool arg0) =>
        Bindings.TESObjectREFR.SetRunsInLow(Handle, arg0);

    /// <summary><c>RE::TESObjectREFR::SetScale(float)</c></summary>
    public void SetScale(float scale) =>
        Bindings.TESObjectREFR.SetScale(Handle, scale);

    /// <summary><c>RE::TESObjectREFR::SetStartingPosition(const RE::NiPoint3&amp;)</c></summary>
    public void SetStartingPosition(NiPoint3 position)
    {
        ArgumentNullException.ThrowIfNull(position);

        Bindings.TESObjectREFR.SetStartingPosition(Handle, position.Handle);
    }

    /// <summary><c>RE::TESObjectREFR::SetTemplateActorBase(RE::TESActorBase*)</c></summary>
    public void SetTemplateActorBase(TESActorBase? arg0) =>
        Bindings.TESObjectREFR.SetTemplateActorBase(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::TESObjectREFR::SetWantsDelete(bool)</c></summary>
    public void SetWantsDelete(bool delete) =>
        Bindings.TESObjectREFR.SetWantsDelete(Handle, delete);

    /// <summary><c>RE::TESObjectREFR::ShouldBackgroundClone() const</c></summary>
    public bool ShouldBackgroundClone() =>
        Bindings.TESObjectREFR.ShouldBackgroundClone(Handle);

    /// <summary><c>RE::TESObjectREFR::ShouldPerformRevert() const</c></summary>
    public bool ShouldPerformRevert() =>
        Bindings.TESObjectREFR.ShouldPerformRevert(Handle);

    /// <summary><c>RE::TESObjectREFR::ShouldSaveAnimationOnSaving() const</c></summary>
    public bool ShouldSaveAnimationOnSaving() =>
        Bindings.TESObjectREFR.ShouldSaveAnimationOnSaving(Handle);

    /// <summary><c>RE::TESObjectREFR::ShouldSaveAnimationOnUnloading() const</c></summary>
    public bool ShouldSaveAnimationOnUnloading() =>
        Bindings.TESObjectREFR.ShouldSaveAnimationOnUnloading(Handle);

    /// <summary><c>RE::TESObjectREFR::StopCurrentDialogue(bool)</c></summary>
    public void StopCurrentDialogue(bool force) =>
        Bindings.TESObjectREFR.StopCurrentDialogue(Handle, force);

    /// <summary><c>RE::TESObjectREFR::TryChangeSkyCellActorsProcessLevel()</c></summary>
    public bool TryChangeSkyCellActorsProcessLevel() =>
        Bindings.TESObjectREFR.TryChangeSkyCellActorsProcessLevel(Handle);

    /// <summary><c>RE::TESObjectREFR::TryMoveToMiddleLow()</c></summary>
    public void TryMoveToMiddleLow() =>
        Bindings.TESObjectREFR.TryMoveToMiddleLow(Handle);

    /// <summary><c>RE::TESObjectREFR::TryUpdateActorLastSeenTime()</c></summary>
    public void TryUpdateActorLastSeenTime() =>
        Bindings.TESObjectREFR.TryUpdateActorLastSeenTime(Handle);

    /// <summary><c>RE::TESObjectREFR::UnequipArmorFromSlot(RE::BIPED_OBJECT, bool)</c></summary>
    public void UnequipArmorFromSlot(int bipedObject, bool markAsReequippable) =>
        Bindings.TESObjectREFR.UnequipArmorFromSlot(Handle, bipedObject, markAsReequippable);

    /// <summary><c>RE::TESObjectREFR::Update3DPosition(bool)</c></summary>
    public void Update3DPosition(bool warp) =>
        Bindings.TESObjectREFR.Update3DPosition(Handle, warp);

    /// <summary><c>RE::TESObjectREFR::UpdateAnimation(float)</c></summary>
    public void UpdateAnimation(float delta) =>
        Bindings.TESObjectREFR.UpdateAnimation(Handle, delta);

    /// <summary><c>RE::TESObjectREFR::UpdateDynamicNavmesh(bool)</c></summary>
    public void UpdateDynamicNavmesh(bool active) =>
        Bindings.TESObjectREFR.UpdateDynamicNavmesh(Handle, active);

    /// <summary><c>RE::TESObjectREFR::UpdateInDialogue(RE::DialogueResponse*, bool)</c></summary>
    public bool UpdateInDialogue(nint response, bool arg1) =>
        Bindings.TESObjectREFR.UpdateInDialogue(Handle, response, arg1);

    /// <summary><c>RE::TESObjectREFR::UpdateRefLight(float)</c></summary>
    public void UpdateRefLight(float delta) =>
        Bindings.TESObjectREFR.UpdateRefLight(Handle, delta);

    /// <summary><c>RE::TESObjectREFR::UpdateReference3D()</c></summary>
    public void UpdateReference3D() =>
        Bindings.TESObjectREFR.UpdateReference3D(Handle);

    /// <summary><c>RE::TESObjectREFR::UpdateSoundCallBack(bool)</c></summary>
    public void UpdateSoundCallBack(bool endSceneAction) =>
        Bindings.TESObjectREFR.UpdateSoundCallBack(Handle, endSceneAction);

    /// <summary><c>RE::TESObjectREFR::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.TESObjectREFR.OperatorDeleteOverloadf074d32120286f68(ptr);

    /// <summary><c>RE::TESObjectREFR::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadd6c10056b45a88b5(nint ptr, ulong arg1) =>
        Bindings.TESObjectREFR.OperatorDeleteOverload5bdcdc8fc7400497(ptr, arg1);

    /// <summary><c>RE::TESObjectREFR::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload41d7db388b07b12f(nint ptr, ulong arg1) =>
        Bindings.TESObjectREFR.OperatorDeleteOverloada3a3f46746556a71(ptr, arg1);

    /// <summary><c>RE::TESObjectREFR::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.TESObjectREFR.OperatorDeleteOverload5efd98b6fcb43f1e(ptr, arg1, arg2);

    /// <summary><c>RE::TESObjectREFR::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.TESObjectREFR.OperatorDeleteOverload60a00814643bda52(arg0, arg1);

    /// <summary><c>RE::TESObjectREFR::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.TESObjectREFR.OperatorDeleteArrayOverloada3a544b3b794c5a8(ptr);

    /// <summary><c>RE::TESObjectREFR::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload606e5cf2d2bc4775(nint ptr, ulong arg1) =>
        Bindings.TESObjectREFR.OperatorDeleteArrayOverload4241cf703171fed7(ptr, arg1);

    /// <summary><c>RE::TESObjectREFR::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload1e9cf72ba9345cef(nint ptr, ulong arg1) =>
        Bindings.TESObjectREFR.OperatorDeleteArrayOverloadb0e66e7f9a220bb1(ptr, arg1);

    /// <summary><c>RE::TESObjectREFR::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.TESObjectREFR.OperatorDeleteArrayOverloadbd5dcd9784f5835e(ptr, arg1, arg2);

    /// <summary><c>RE::TESObjectREFR::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.TESObjectREFR.OperatorDeleteArrayOverloada3be9a4011af7312(arg0, arg1);

    /// <summary><c>RE::TESObjectREFR::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.TESObjectREFR.OperatorNewOverload3392dc81ddb73646(count);

    /// <summary><c>RE::TESObjectREFR::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.TESObjectREFR.OperatorNewOverload9197a2f1b5847085(count, alignment);

    /// <summary><c>RE::TESObjectREFR::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.TESObjectREFR.OperatorNewOverload86f2bff65813b291(arg0, arg1, ptr);

    /// <summary><c>RE::TESObjectREFR::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.TESObjectREFR.OperatorNewOverload91d30bb4d3b32368(arg0, ptr);

    /// <summary><c>RE::TESObjectREFR::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.TESObjectREFR.OperatorNewArrayOverloadb22764e459e658e2(count);

    /// <summary><c>RE::TESObjectREFR::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.TESObjectREFR.OperatorNewArrayOverload5dba83ca188ac4b9(count, alignment);

    /// <summary><c>RE::TESObjectREFR::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.TESObjectREFR.OperatorNewArrayOverloadfd9c1d97565c113d(arg0, arg1, ptr);

    /// <summary><c>RE::TESObjectREFR::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.TESObjectREFR.OperatorNewArrayOverloadb9b3d60f9b6373fc(arg0, ptr);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveActorValueEventsActorValueChangedEvent() =>
        Events.ActorValueEventsActorValueChangedEvent.ObserveTESObjectREFR(Handle);
}
