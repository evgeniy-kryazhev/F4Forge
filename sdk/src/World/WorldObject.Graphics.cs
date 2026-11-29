namespace F4Forge.World;

using F4Forge.Actors;
using F4Forge.Bridge;

public sealed partial class WorldObject
{
    /// <summary>Copies previous dynamic idle CRCs into caller-provided storage.</summary>
    public unsafe void GetPreviousDynamicIdleCrcs(Span<uint> destination)
    {
        if (destination.IsEmpty)
        {
            return;
        }
        fixed (uint* buffer = destination)
        {
            Bindings.TESObjectREFR.GetPreviousDynamicIdleCRCS(Handle, (nint)buffer, (uint)destination.Length);
        }
    }

    /// <inheritdoc cref="Bindings.TESObjectREFR.AddDynamicIdleCRC"/>
    public void AddDynamicIdleCRC(uint crc) =>
        Bindings.TESObjectREFR.AddDynamicIdleCRC(Handle, crc);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ApplyArtObject"/>
    /// <remarks>Native arguments are art (<c>RE::BGSArtObject*</c>), object3D (<c>RE::NiAVObject*</c>).</remarks>
    /// <returns>Borrowed native result (<c>RE::ModelReferenceEffect*</c>).</returns>
    public nint ApplyArtObject(nint art, float time, WorldObject? facingRef, bool attachToCamera, bool inheritRotation, nint object3D, bool interfaceEffect) =>
        Bindings.TESObjectREFR.ApplyArtObject(Handle, art, time, facingRef?.Handle ?? 0, attachToCamera, inheritRotation, object3D, interfaceEffect);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ApplyEffectShader"/>
    /// <remarks>Native arguments are art (<c>RE::TESEffectShader*</c>), object3D (<c>RE::NiAVObject*</c>).</remarks>
    /// <returns>Borrowed native result (<c>RE::ShaderReferenceEffect*</c>).</returns>
    public nint ApplyEffectShader(nint art, float time, WorldObject? facingRef, bool attachToCamera, bool inheritRotation, nint object3D, bool interfaceEffect) =>
        Bindings.TESObjectREFR.ApplyEffectShader(Handle, art, time, facingRef?.Handle ?? 0, attachToCamera, inheritRotation, object3D, interfaceEffect);

    /// <inheritdoc cref="Bindings.TESObjectREFR.CheckAndFixSkinAndBoneOrder"/>
    /// <remarks>Native arguments are nodeToTest (<c>RE::NiNode&amp;</c>).</remarks>
    public bool CheckAndFixSkinAndBoneOrder(nint nodeToTest) =>
        Bindings.TESObjectREFR.CheckAndFixSkinAndBoneOrder(Handle, nodeToTest);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ClearAll3DUpdateFlags"/>
    public void ClearAll3DUpdateFlags() =>
        Bindings.TESObjectREFR.ClearAll3DUpdateFlags(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.CollectPickNodes"/>
    public void CollectPickNodes() =>
        Bindings.TESObjectREFR.CollectPickNodes(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.FindReferenceFor3D"/>
    /// <remarks>Native arguments are object3D (<c>const RE::NiAVObject*</c>).</remarks>
    public static WorldObject? FindReferenceFor3D(nint object3D) =>
        FromHandle(Bindings.TESObjectREFR.FindReferenceFor3D(object3D));

    /// <inheritdoc cref="Bindings.TESObjectREFR.Get3DOverloadf3d76af9cce1e075"/>
    /// <returns>Borrowed native result (<c>RE::NiAVObject*</c>).</returns>
    public nint Get3D() =>
        Bindings.TESObjectREFR.Get3DOverloadf3d76af9cce1e075(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.Get3DOverload41dfbd8809038ac1"/>
    /// <returns>Borrowed native result (<c>RE::NiAVObject*</c>).</returns>
    public nint Get3D(bool firstPerson) =>
        Bindings.TESObjectREFR.Get3DOverload41dfbd8809038ac1(Handle, firstPerson);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetBehaviorRootData"/>
    /// <remarks>Native arguments are behaviorRoots (<c>RE::BSTArray&lt;RE::BGSBehaviorRootData, RE::BSScrapArrayAllocator&gt; &amp;</c>).</remarks>
    public bool GetBehaviorRootData(bool onlyCollectActiveRoots, nint behaviorRoots) =>
        Bindings.TESObjectREFR.GetBehaviorRootData(Handle, onlyCollectActiveRoots, behaviorRoots);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetBehaviorRootNameOverrides"/>
    /// <remarks>Native arguments are behaviorRoots (<c>RE::BSTArray&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSScrapArrayAllocator&gt; &amp;</c>).</remarks>
    public bool GetBehaviorRootNameOverrides(nint behaviorRoots) =>
        Bindings.TESObjectREFR.GetBehaviorRootNameOverrides(Handle, behaviorRoots);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetBehaviorRootNameReplacement"/>
    /// <remarks>Native arguments are rootNameReplacement (<c>RE::detail::BSFixedString&lt;char, false&gt; &amp;</c>).</remarks>
    public bool GetBehaviorRootNameReplacement(nint rootNameReplacement) =>
        Bindings.TESObjectREFR.GetBehaviorRootNameReplacement(Handle, rootNameReplacement);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetBipedOverload5fb4a93426386e20"/>
    /// <returns>Borrowed native result (<c>const RE::BSTSmartPointer&lt;RE::BipedAnim, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;</c>).</returns>
    public nint GetBiped() =>
        Bindings.TESObjectREFR.GetBipedOverload5fb4a93426386e20(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetBipedOverload3a3dd99b4aec5a80"/>
    /// <returns>Borrowed native result (<c>const RE::BSTSmartPointer&lt;RE::BipedAnim, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;</c>).</returns>
    public nint GetBiped(bool firstPerson) =>
        Bindings.TESObjectREFR.GetBipedOverload3a3dd99b4aec5a80(Handle, firstPerson);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetCurrent3D"/>
    /// <returns>Borrowed native result (<c>RE::NiAVObject*</c>).</returns>
    public nint Current3DAddress =>
        Bindings.TESObjectREFR.GetCurrent3D(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetCurrentBiped"/>
    /// <returns>Borrowed native result (<c>const RE::BSTSmartPointer&lt;RE::BipedAnim, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;</c>).</returns>
    public nint CurrentBipedAddress =>
        Bindings.TESObjectREFR.GetCurrentBiped(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetDecalGroup"/>
    /// <returns>Borrowed native result (<c>RE::BGSDecalGroup*</c>).</returns>
    public nint DecalGroupAddress =>
        Bindings.TESObjectREFR.GetDecalGroup(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetFaceNode"/>
    /// <returns>Borrowed native result (<c>RE::BSFaceGenNiNode*</c>).</returns>
    public nint FaceNodeAddress =>
        Bindings.TESObjectREFR.GetFaceNode(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetFaceNodeSkinned"/>
    /// <returns>Borrowed native result (<c>RE::BSFaceGenNiNode*</c>).</returns>
    public nint SkinnedFaceNodeAddress =>
        Bindings.TESObjectREFR.GetFaceNodeSkinned(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetFullLODRef"/>
    public bool FullLodReference =>
        Bindings.TESObjectREFR.GetFullLODRef(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetFullyLoaded3D"/>
    /// <returns>Borrowed native result (<c>RE::NiAVObject*</c>).</returns>
    public nint FullyLoaded3DAddress =>
        Bindings.TESObjectREFR.GetFullyLoaded3D(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetSequencer"/>
    /// <returns>Borrowed native result (<c>RE::BGSAnimationSequencer*</c>).</returns>
    public nint SequencerAddress =>
        Bindings.TESObjectREFR.GetSequencer(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.GetTESModel"/>
    /// <returns>Borrowed native result (<c>RE::TESModel*</c>).</returns>
    public nint ModelAddress =>
        Bindings.TESObjectREFR.GetTESModel(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.InitNonNPCAnimation"/>
    /// <remarks>Native arguments are nodeForAnim (<c>RE::NiNode&amp;</c>).</remarks>
    public bool InitNonNPCAnimation(nint nodeForAnim) =>
        Bindings.TESObjectREFR.InitNonNPCAnimation(Handle, nodeForAnim);

    /// <inheritdoc cref="Bindings.TESObjectREFR.Is3rdPersonVisible"/>
    public bool IsThirdPersonVisible =>
        Bindings.TESObjectREFR.Is3rdPersonVisible(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.IsDecalRef"/>
    public bool IsDecalRef =>
        Bindings.TESObjectREFR.IsDecalRef(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.Load3D"/>
    /// <returns>Borrowed native result (<c>RE::NiAVObject*</c>).</returns>
    public nint Load3D(bool backgroundLoading) =>
        Bindings.TESObjectREFR.Load3D(Handle, backgroundLoading);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ModifyAnimationUpdateData"/>
    /// <remarks>Native arguments are updateData (<c>RE::BSAnimationUpdateData&amp;</c>).</remarks>
    public void ModifyAnimationUpdateData(nint updateData) =>
        Bindings.TESObjectREFR.ModifyAnimationUpdateData(Handle, updateData);

    /// <inheritdoc cref="Bindings.TESObjectREFR.OnHeadInitialized"/>
    public void OnHeadInitialized() =>
        Bindings.TESObjectREFR.OnHeadInitialized(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.PopulateGraphProjectsToLoad"/>
    /// <remarks>Native arguments are obj3D (<c>const RE::NiAVObject*</c>), projectFilenames (<c>RE::BSTArray&lt;RE::BSStringT&lt;char, 260, RE::FixedLengthMemoryManagementPol&gt;, RE::BSScrapArrayAllocator&gt; &amp;</c>).</remarks>
    public bool PopulateGraphProjectsToLoad(nint obj3D, nint projectFilenames) =>
        Bindings.TESObjectREFR.PopulateGraphProjectsToLoad(Handle, obj3D, projectFilenames);

    /// <inheritdoc cref="Bindings.TESObjectREFR.PreModelLoaderQueueing"/>
    public void PreModelLoaderQueueing() =>
        Bindings.TESObjectREFR.PreModelLoaderQueueing(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.RebuildBendableSpline"/>
    /// <remarks>Native arguments are target (<c>RE::NiAVObject*</c>).</remarks>
    public void RebuildBendableSpline(bool rebuildCollision, nint target) =>
        Bindings.TESObjectREFR.RebuildBendableSpline(Handle, rebuildCollision, target);

    /// <inheritdoc cref="Bindings.TESObjectREFR.Release3DRelatedData"/>
    public void Release3DRelatedData() =>
        Bindings.TESObjectREFR.Release3DRelatedData(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.Set3D"/>
    /// <remarks>Native arguments are object3D (<c>RE::NiAVObject*</c>).</remarks>
    public void Set3D(nint object3D, bool queue3DTasks) =>
        Bindings.TESObjectREFR.Set3D(Handle, object3D, queue3DTasks);

    /// <inheritdoc cref="Bindings.TESObjectREFR.Set3DUpdateFlag"/>
    public void Set3DUpdateFlag(ActorModelFlags flag) =>
        Bindings.TESObjectREFR.Set3DUpdateFlag(Handle, (int)flag);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetBiped"/>
    /// <remarks>Native arguments are biped (<c>const RE::BSTSmartPointer&lt;RE::BipedAnim, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;</c>).</remarks>
    public void SetBiped(nint biped) =>
        Bindings.TESObjectREFR.SetBiped(Handle, biped);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetDisplayGeometry"/>
    public void SetDisplayGeometry(bool visible) =>
        Bindings.TESObjectREFR.SetDisplayGeometry(Handle, visible);

    /// <inheritdoc cref="Bindings.TESObjectREFR.SetFullLODRef"/>
    public void SetFullLODRef(bool val) =>
        Bindings.TESObjectREFR.SetFullLODRef(Handle, val);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ShouldBackgroundClone"/>
    public bool ShouldBackgroundClone() =>
        Bindings.TESObjectREFR.ShouldBackgroundClone(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ShouldSaveAnimationOnSaving"/>
    public bool ShouldSaveAnimationOnSaving() =>
        Bindings.TESObjectREFR.ShouldSaveAnimationOnSaving(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.ShouldSaveAnimationOnUnloading"/>
    public bool ShouldSaveAnimationOnUnloading() =>
        Bindings.TESObjectREFR.ShouldSaveAnimationOnUnloading(Handle);

    /// <inheritdoc cref="Bindings.TESObjectREFR.UpdateAnimation"/>
    public void UpdateAnimation(float delta) =>
        Bindings.TESObjectREFR.UpdateAnimation(Handle, delta);

    /// <inheritdoc cref="Bindings.TESObjectREFR.UpdateRefLight"/>
    public void UpdateRefLight(float delta) =>
        Bindings.TESObjectREFR.UpdateRefLight(Handle, delta);

    /// <inheritdoc cref="Bindings.TESObjectREFR.UpdateReference3D"/>
    public void UpdateReference3D() =>
        Bindings.TESObjectREFR.UpdateReference3D(Handle);
}
