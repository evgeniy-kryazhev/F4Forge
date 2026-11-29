namespace F4Forge.Forms;

using F4Forge.Actors;
using F4Forge.Audio;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Inventory;
using F4Forge.Rendering;
using F4Forge.Strings;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TESBoundObject</c>.</summary>
public sealed class TESBoundObject : CommonLibObject
{
    internal TESBoundObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESBoundObject? FromHandle(nint address) => address == 0 ? null : new TESBoundObject(address);

    /// <summary>Views the same native address as its primary TESObject base subobject.</summary>
    public TESObject AsTESObject() => ShareLifetime(new TESObject(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESBoundObject::ApplyMods(RE::BSTSmartPointer&lt;RE::TBO_InstanceData, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::BGSObjectInstanceExtra*) const</c></summary>
    public void ApplyMods(nint dest, BGSObjectInstanceExtra? extra) =>
        Bindings.TESBoundObject.ApplyMods(Handle, dest, extra?.Handle ?? 0);

    /// <summary><c>RE::TESBoundObject::CalculateDoFavor(RE::Actor*, bool, RE::TESObjectREFR*, float) const</c></summary>
    public int CalculateDoFavor(Actor? actor, bool owned, TESObjectREFR? arg2, float moralityMult) =>
        Bindings.TESBoundObject.CalculateDoFavor(Handle, actor?.Handle ?? 0, owned, arg2?.Handle ?? 0, moralityMult);

    /// <summary><c>RE::TESBoundObject::Clone3D(RE::TESObjectREFR*, RE::NiPointer&lt;RE::NiAVObject&gt; &amp;)</c></summary>
    public void Clone3D(TESObjectREFR? requester, nint obj3D) =>
        Bindings.TESBoundObject.Clone3D(Handle, requester?.Handle ?? 0, obj3D);

    /// <summary><c>RE::TESBoundObject::CreateInstanceData(const RE::TBO_InstanceData*) const</c></summary>
    public TBOInstanceData? CreateInstanceData(TBOInstanceData? arg0)
    {
        var result = Bindings.TESBoundObject.CreateInstanceData(Handle, arg0?.Handle ?? 0);
        return ShareLifetime(TBOInstanceData.FromHandle(result));
    }

    /// <summary><c>RE::TESBoundObject::GetActivateText(RE::TESObjectREFR*, RE::BSStringT&lt;char, 65535, RE::DynamicMemoryManagementPol&gt; &amp;)</c></summary>
    public bool GetActivateText(TESObjectREFR? itemActivated, nint resultString) =>
        Bindings.TESBoundObject.GetActivateText(Handle, itemActivated?.Handle ?? 0, resultString);

    /// <summary><c>RE::TESBoundObject::GetAttachedMarkersVisible(RE::NiAVObject*) const</c></summary>
    public bool GetAttachedMarkersVisible(NiAVObject? arg0) =>
        Bindings.TESBoundObject.GetAttachedMarkersVisible(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::TESBoundObject::GetBaseInstanceData() const</c></summary>
    public TBOInstanceData? GetBaseInstanceData()
    {
        var result = Bindings.TESBoundObject.GetBaseInstanceData(Handle);
        return ShareLifetime(TBOInstanceData.FromHandle(result));
    }

    /// <summary><c>RE::TESBoundObject::GetObjectVoiceType() const</c></summary>
    public BGSVoiceType? GetObjectVoiceType()
    {
        var result = Bindings.TESBoundObject.GetObjectVoiceType(Handle);
        return ShareLifetime(BGSVoiceType.FromHandle(result));
    }

    /// <summary><c>RE::TESBoundObject::GetSoundForTag(const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public BGSSoundDescriptorForm? GetSoundForTag(DetailBSFixedStringOfCharAndFalse tag)
    {
        ArgumentNullException.ThrowIfNull(tag);

        var result = Bindings.TESBoundObject.GetSoundForTag(Handle, tag.Handle);
        return ShareLifetime(BGSSoundDescriptorForm.FromHandle(result));
    }

    /// <summary><c>RE::TESBoundObject::HandleRemoveItemFromContainer(RE::TESObjectREFR*)</c></summary>
    public void HandleRemoveItemFromContainer(TESObjectREFR? arg0) =>
        Bindings.TESBoundObject.HandleRemoveItemFromContainer(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::TESBoundObject::OnCheckModels()</c></summary>
    public void OnCheckModels() =>
        Bindings.TESBoundObject.OnCheckModels(Handle);

    /// <summary><c>RE::TESBoundObject::OnCopyReference()</c></summary>
    public void OnCopyReference() =>
        Bindings.TESBoundObject.OnCopyReference(Handle);

    /// <summary><c>RE::TESBoundObject::OnFinishScale()</c></summary>
    public void OnFinishScale() =>
        Bindings.TESBoundObject.OnFinishScale(Handle);

    /// <summary><c>RE::TESBoundObject::OnRemove3D(RE::NiAVObject*)</c></summary>
    public void OnRemove3D(NiAVObject? arg0) =>
        Bindings.TESBoundObject.OnRemove3D(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::TESBoundObject::QSupportsCountPerInstance() const</c></summary>
    public bool QSupportsCountPerInstance() =>
        Bindings.TESBoundObject.QSupportsCountPerInstance(Handle);

    /// <summary><c>RE::TESBoundObject::ReplaceModel(const char *)</c></summary>
    public bool ReplaceModel(nint filename) =>
        Bindings.TESBoundObject.ReplaceModel(Handle, filename);

    /// <summary><c>RE::TESBoundObject::SetAttachedMarkersVisible(RE::NiAVObject*, bool) const</c></summary>
    public void SetAttachedMarkersVisible(NiAVObject? arg0, bool arg1) =>
        Bindings.TESBoundObject.SetAttachedMarkersVisible(Handle, arg0?.Handle ?? 0, arg1);

    /// <summary><c>RE::TESBoundObject::SetObjectVoiceType(RE::BGSVoiceType*)</c></summary>
    public void SetObjectVoiceType(BGSVoiceType? arg0) =>
        Bindings.TESBoundObject.SetObjectVoiceType(Handle, arg0?.Handle ?? 0);
}
