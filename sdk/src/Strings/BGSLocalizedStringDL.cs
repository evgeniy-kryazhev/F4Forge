namespace F4Forge.Strings;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSLocalizedStringDL</c>.</summary>
public sealed class BGSLocalizedStringDL : CommonLibObject
{
    internal BGSLocalizedStringDL(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSLocalizedStringDL? FromHandle(nint address) => address == 0 ? null : new BGSLocalizedStringDL(address);

    /// <summary><c>RE::BGSLocalizedStringDL::GetText(RE::TESFile&amp;) const</c></summary>
    public OwnedValue<BGSLocalizedStringsScrapStringBuffer> GetText(TESFile file)
    {
        ArgumentNullException.ThrowIfNull(file);

        var result = Bindings.BGSLocalizedStringDL.GetText(Handle, file.Handle);
        return OwnedValue<BGSLocalizedStringsScrapStringBuffer>.Create(result, static address => new BGSLocalizedStringsScrapStringBuffer(address));
    }
}
