namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;</c>.</summary>
public sealed class BSCRC32OfREDetailBSFixedStringOfCharAndFalse : CommonLibObject
{
    internal BSCRC32OfREDetailBSFixedStringOfCharAndFalse(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfREDetailBSFixedStringOfCharAndFalse? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfREDetailBSFixedStringOfCharAndFalse(address);

    /// <summary><c>RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;::operator()(const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public uint OperatorCall(DetailBSFixedStringOfCharAndFalse key)
    {
        ArgumentNullException.ThrowIfNull(key);

        return Bindings.BSCRC32OfREDetailBSFixedStringOfCharAndFalse.OperatorCall(Handle, key.Handle);
    }
}
