namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSCRC32&lt;RE::BGSLocalizedString&gt;</c>.</summary>
public sealed class BSCRC32OfREBGSLocalizedString : CommonLibObject
{
    internal BSCRC32OfREBGSLocalizedString(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfREBGSLocalizedString? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfREBGSLocalizedString(address);

    /// <summary><c>RE::BSCRC32&lt;RE::BGSLocalizedString&gt;::operator()(const RE::BGSLocalizedString&amp;) const</c></summary>
    public uint OperatorCall(BGSLocalizedString key)
    {
        ArgumentNullException.ThrowIfNull(key);

        return Bindings.BSCRC32OfREBGSLocalizedString.OperatorCall(Handle, key.Handle);
    }
}
