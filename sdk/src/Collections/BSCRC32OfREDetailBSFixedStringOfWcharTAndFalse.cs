namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSCRC32&lt;RE::detail::BSFixedString&lt;wchar_t, false&gt;&gt;</c>.</summary>
public sealed class BSCRC32OfREDetailBSFixedStringOfWcharTAndFalse : CommonLibObject
{
    internal BSCRC32OfREDetailBSFixedStringOfWcharTAndFalse(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfREDetailBSFixedStringOfWcharTAndFalse? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfREDetailBSFixedStringOfWcharTAndFalse(address);

    /// <summary><c>RE::BSCRC32&lt;RE::detail::BSFixedString&lt;wchar_t, false&gt;&gt;::operator()(const RE::detail::BSFixedString&lt;wchar_t, false&gt; &amp;) const</c></summary>
    public uint OperatorCall(DetailBSFixedStringOfWcharTAndFalse key)
    {
        ArgumentNullException.ThrowIfNull(key);

        return Bindings.BSCRC32OfREDetailBSFixedStringOfWcharTAndFalse.OperatorCall(Handle, key.Handle);
    }
}
