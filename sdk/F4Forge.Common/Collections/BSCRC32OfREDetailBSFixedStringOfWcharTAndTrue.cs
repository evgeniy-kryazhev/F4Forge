namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSCRC32&lt;RE::detail::BSFixedString&lt;wchar_t, true&gt;&gt;</c>.</summary>
public sealed class BSCRC32OfREDetailBSFixedStringOfWcharTAndTrue : CommonLibObject
{
    internal BSCRC32OfREDetailBSFixedStringOfWcharTAndTrue(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfREDetailBSFixedStringOfWcharTAndTrue? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfREDetailBSFixedStringOfWcharTAndTrue(address);

    /// <summary><c>RE::BSCRC32&lt;RE::detail::BSFixedString&lt;wchar_t, true&gt;&gt;::operator()(const RE::detail::BSFixedString&lt;wchar_t, true&gt; &amp;) const</c></summary>
    public uint OperatorCall(DetailBSFixedStringOfWcharTAndTrue key)
    {
        ArgumentNullException.ThrowIfNull(key);

        return Bindings.BSCRC32OfREDetailBSFixedStringOfWcharTAndTrue.OperatorCall(Handle, key.Handle);
    }
}
