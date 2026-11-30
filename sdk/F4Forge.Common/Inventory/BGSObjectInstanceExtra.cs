namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Typed view of <c>RE::BGSObjectInstanceExtra</c>.</summary>
public sealed class BGSObjectInstanceExtra : CommonLibObject
{
    internal BGSObjectInstanceExtra(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSObjectInstanceExtra? FromHandle(nint address) => address == 0 ? null : new BGSObjectInstanceExtra(address);

    /// <summary>Views the same native address as its primary BSExtraData base subobject.</summary>
    public BSExtraData AsBSExtraData() => ShareLifetime(new BSExtraData(Handle));

    /// <summary><c>RE::BGSObjectInstanceExtra::AddMod(const RE::BGSMod::Attachment::Mod &amp;, unsigned char, unsigned char, bool)</c></summary>
    public void AddMod(BGSModAttachmentMod newMod, byte attachIndex, byte rank, bool removeInvalidMods)
    {
        ArgumentNullException.ThrowIfNull(newMod);

        Bindings.BGSObjectInstanceExtra.AddMod(Handle, newMod.Handle, attachIndex, rank, removeInvalidMods);
    }

    /// <summary><c>RE::BGSObjectInstanceExtra::AttachModToReference(RE::TESObjectREFR&amp;, RE::BGSMod::Attachment::Mod &amp;, unsigned char, unsigned char)</c></summary>
    public static bool AttachModToReference(TESObjectREFR @ref, BGSModAttachmentMod mod, byte attachIndex, byte rank)
    {
        ArgumentNullException.ThrowIfNull(@ref);
        ArgumentNullException.ThrowIfNull(mod);

        return Bindings.BGSObjectInstanceExtra.AttachModToReference(@ref.Handle, mod.Handle, attachIndex, rank);
    }

    /// <summary><c>RE::BGSObjectInstanceExtra::BGSObjectInstanceExtra()</c></summary>
    public static OwnedValue<BGSObjectInstanceExtra> Create()
    {
        var result = Bindings.BGSObjectInstanceExtra.CreateOverload11e6bdf3cf00a87f();
        return OwnedValue<BGSObjectInstanceExtra>.Create(result, static address => new BGSObjectInstanceExtra(address));
    }

    /// <summary><c>RE::BGSObjectInstanceExtra::BGSObjectInstanceExtra(const RE::BGSMod::Template::Item *, RE::TESForm*, const RE::INSTANCE_FILTER*)</c></summary>
    public static OwnedValue<BGSObjectInstanceExtra> Create(nint item, TESForm? parentForm, nint filter)
    {
        var result = Bindings.BGSObjectInstanceExtra.CreateOverload6deeae876f95b75b(item, parentForm?.Handle ?? 0, filter);
        return OwnedValue<BGSObjectInstanceExtra>.Create(result, static address => new BGSObjectInstanceExtra(address));
    }

    /// <summary><c>RE::BGSObjectInstanceExtra::CreateBaseInstanceData(const RE::TESBoundObject&amp;, RE::BSTSmartPointer&lt;RE::TBO_InstanceData, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public void CreateBaseInstanceData(TESBoundObject @object, nint instanceData)
    {
        ArgumentNullException.ThrowIfNull(@object);

        Bindings.BGSObjectInstanceExtra.CreateBaseInstanceData(Handle, @object.Handle, instanceData);
    }

    /// <summary><c>RE::BGSObjectInstanceExtra::GetIndexData() const</c></summary>
    public NativeValue GetIndexData() =>
        Bindings.BGSObjectInstanceExtra.GetIndexData(Handle);

    /// <summary><c>RE::BGSObjectInstanceExtra::GetNumMods(bool)</c></summary>
    public uint GetNumMods(bool ignoreCollections) =>
        Bindings.BGSObjectInstanceExtra.GetNumMods(Handle, ignoreCollections);

    /// <summary><c>RE::BGSObjectInstanceExtra::HasMod(const RE::BGSMod::Attachment::Mod &amp;)</c></summary>
    public bool HasMod(BGSModAttachmentMod mod)
    {
        ArgumentNullException.ThrowIfNull(mod);

        return Bindings.BGSObjectInstanceExtra.HasMod(Handle, mod.Handle);
    }

    /// <summary><c>RE::BGSObjectInstanceExtra::RemoveInvalidMods(const RE::BGSAttachParentArray*)</c></summary>
    public uint RemoveInvalidMods(BGSAttachParentArray? baseObjectParents) =>
        Bindings.BGSObjectInstanceExtra.RemoveInvalidMods(Handle, baseObjectParents?.Handle ?? 0);

    /// <summary><c>RE::BGSObjectInstanceExtra::RemoveMod(const RE::BGSMod::Attachment::Mod *, unsigned char)</c></summary>
    public uint RemoveMod(BGSModAttachmentMod? mod, byte attachIndex) =>
        Bindings.BGSObjectInstanceExtra.RemoveMod(Handle, mod?.Handle ?? 0, attachIndex);
}
