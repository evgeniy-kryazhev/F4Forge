namespace F4Forge.Settings;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::detail::SettingCollectionMapCompare</c>.</summary>
public sealed class DetailSettingCollectionMapCompare : CommonLibObject
{
    internal DetailSettingCollectionMapCompare(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static DetailSettingCollectionMapCompare? FromHandle(nint address) => address == 0 ? null : new DetailSettingCollectionMapCompare(address);

    /// <summary><c>RE::detail::SettingCollectionMapCompare::operator()(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool OperatorCall(DetailBSFixedStringOfCharAndFalse lhs, DetailBSFixedStringOfCharAndFalse rhs)
    {
        ArgumentNullException.ThrowIfNull(lhs);
        ArgumentNullException.ThrowIfNull(rhs);

        return Bindings.DetailSettingCollectionMapCompare.OperatorCall(Handle, lhs.Handle, rhs.Handle);
    }
}
