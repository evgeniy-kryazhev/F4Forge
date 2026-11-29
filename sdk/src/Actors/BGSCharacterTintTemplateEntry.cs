namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSCharacterTint::Template::Entry</c>.</summary>
public sealed class BGSCharacterTintTemplateEntry : CommonLibObject
{
    internal BGSCharacterTintTemplateEntry(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSCharacterTintTemplateEntry? FromHandle(nint address) => address == 0 ? null : new BGSCharacterTintTemplateEntry(address);

    /// <summary><c>RE::BGSCharacterTint::Template::Entry::CopyData(RE::BGSCharacterTint::Template::Entry *)</c></summary>
    public void CopyData(BGSCharacterTintTemplateEntry? copy) =>
        Bindings.BGSCharacterTintTemplateEntry.CopyData(Handle, copy?.Handle ?? 0);

    /// <summary><c>RE::BGSCharacterTint::Template::Entry::GetDefaultValue()</c></summary>
    public float GetDefaultValue() =>
        Bindings.BGSCharacterTintTemplateEntry.GetDefaultValue(Handle);

    /// <summary><c>RE::BGSCharacterTint::Template::Entry::InitItem(RE::TESForm*)</c></summary>
    public void InitItem(TESForm? owner) =>
        Bindings.BGSCharacterTintTemplateEntry.InitItem(Handle, owner?.Handle ?? 0);

    /// <summary><c>RE::BGSCharacterTint::Template::Entry::LoadImpl(RE::TESFile*)</c></summary>
    public void LoadImpl(TESFile? file) =>
        Bindings.BGSCharacterTintTemplateEntry.LoadImpl(Handle, file?.Handle ?? 0);
}
