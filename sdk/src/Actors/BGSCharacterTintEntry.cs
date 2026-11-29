namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSCharacterTint::Entry</c>.</summary>
public sealed class BGSCharacterTintEntry : CommonLibObject
{
    internal BGSCharacterTintEntry(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSCharacterTintEntry? FromHandle(nint address) => address == 0 ? null : new BGSCharacterTintEntry(address);

    /// <summary><c>RE::BGSCharacterTint::Entry::CopyData(const RE::BGSCharacterTint::Entry)</c></summary>
    public bool CopyData(BGSCharacterTintEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        return Bindings.BGSCharacterTintEntry.CopyData(Handle, entry.Handle);
    }

    /// <summary><c>RE::BGSCharacterTint::Entry::GetIsIdentical(const RE::BGSCharacterTint::Entry *)</c></summary>
    public bool GetIsIdentical(BGSCharacterTintEntry? entry) =>
        Bindings.BGSCharacterTintEntry.GetIsIdentical(Handle, entry?.Handle ?? 0);

    /// <summary><c>RE::BGSCharacterTint::Entry::GetMatchesTemplateDefault(const RE::BGSCharacterTint::Template::Entry *)</c></summary>
    public bool GetMatchesTemplateDefault(BGSCharacterTintTemplateEntry? entry) =>
        Bindings.BGSCharacterTintEntry.GetMatchesTemplateDefault(Handle, entry?.Handle ?? 0);

    /// <summary><c>RE::BGSCharacterTint::Entry::GetType()</c></summary>
    public uint GetNativeType() =>
        Bindings.BGSCharacterTintEntry.GetType(Handle);

    /// <summary><c>RE::BGSCharacterTint::Entry::SetFromTemplateDefault(const RE::BGSCharacterTint::Template::Entry *)</c></summary>
    public bool SetFromTemplateDefault(BGSCharacterTintTemplateEntry? entry) =>
        Bindings.BGSCharacterTintEntry.SetFromTemplateDefault(Handle, entry?.Handle ?? 0);
}
