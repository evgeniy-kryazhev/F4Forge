namespace F4Forge.Strings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSLocalizedStrings::ScrapStringBuffer</c>.</summary>
public sealed class BGSLocalizedStringsScrapStringBuffer : CommonLibObject
{
    internal BGSLocalizedStringsScrapStringBuffer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSLocalizedStringsScrapStringBuffer? FromHandle(nint address) => address == 0 ? null : new BGSLocalizedStringsScrapStringBuffer(address);

    /// <summary><c>RE::BGSLocalizedStrings::ScrapStringBuffer::GetString() const</c></summary>
    public nint GetString() =>
        Bindings.BGSLocalizedStringsScrapStringBuffer.GetString(Handle);
}
