namespace F4Forge.Collections;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, true&gt;&gt;</c>.</summary>
public sealed class BSCRC32OfREDetailBSFixedStringOfCharAndTrue : CommonLibObject
{
    internal BSCRC32OfREDetailBSFixedStringOfCharAndTrue(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSCRC32OfREDetailBSFixedStringOfCharAndTrue? FromHandle(nint address) => address == 0 ? null : new BSCRC32OfREDetailBSFixedStringOfCharAndTrue(address);

    /// <summary><c>RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, true&gt;&gt;::operator()(const RE::detail::BSFixedString&lt;char, true&gt; &amp;) const</c></summary>
    public uint OperatorCall(DetailBSFixedStringOfCharAndTrue key)
    {
        ArgumentNullException.ThrowIfNull(key);

        return Bindings.BSCRC32OfREDetailBSFixedStringOfCharAndTrue.OperatorCall(Handle, key.Handle);
    }
}
