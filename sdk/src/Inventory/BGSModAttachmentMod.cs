namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSMod::Attachment::Mod</c>.</summary>
public sealed class BGSModAttachmentMod : CommonLibObject
{
    internal BGSModAttachmentMod(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSModAttachmentMod? FromHandle(nint address) => address == 0 ? null : new BGSModAttachmentMod(address);

    /// <summary><c>RE::BGSMod::Attachment::Mod::FindModsForLooseMod(RE::TESObjectMISC*, RE::BSTArray&lt;RE::BGSMod::Attachment::Mod *, RE::BSScrapArrayAllocator&gt; &amp;)</c></summary>
    public static void FindModsForLooseMod(TESObjectMISC? looseMod, nint result) =>
        Bindings.BGSModAttachmentMod.FindModsForLooseMod(looseMod?.Handle ?? 0, result);

    /// <summary><c>RE::BGSMod::Attachment::Mod::GetData(RE::BGSMod::Attachment::Mod::Data &amp;) const</c></summary>
    public void GetData(nint data) =>
        Bindings.BGSModAttachmentMod.GetData(Handle, data);

    /// <summary><c>RE::BGSMod::Attachment::Mod::GetLooseMod()</c></summary>
    public TESObjectMISC? GetLooseMod()
    {
        var result = Bindings.BGSModAttachmentMod.GetLooseMod(Handle);
        return ShareLifetime(TESObjectMISC.FromHandle(result));
    }

    /// <summary><c>RE::BGSMod::Attachment::Mod::SetLooseMod(RE::TESObjectMISC*)</c></summary>
    public void SetLooseMod(TESObjectMISC? misc) =>
        Bindings.BGSModAttachmentMod.SetLooseMod(Handle, misc?.Handle ?? 0);
}
