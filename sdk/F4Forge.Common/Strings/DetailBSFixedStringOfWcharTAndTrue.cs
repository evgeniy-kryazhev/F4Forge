namespace F4Forge.Strings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::detail::BSFixedString&lt;wchar_t, true&gt;</c>.</summary>
public sealed class DetailBSFixedStringOfWcharTAndTrue : CommonLibObject
{
    internal DetailBSFixedStringOfWcharTAndTrue(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static DetailBSFixedStringOfWcharTAndTrue? FromHandle(nint address) => address == 0 ? null : new DetailBSFixedStringOfWcharTAndTrue(address);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, true&gt;::BSFixedString(const wchar_t *)</c></summary>
    public static OwnedValue<DetailBSFixedStringOfWcharTAndTrue> Create(nint @string)
    {
        var result = Bindings.DetailBSFixedStringOfWcharTAndTrue.CreateOverload1fbd676db0657113(@string);
        return OwnedValue<DetailBSFixedStringOfWcharTAndTrue>.Create(result, static address => new DetailBSFixedStringOfWcharTAndTrue(address));
    }

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, true&gt;::back() const</c></summary>
    public nint Back() =>
        Bindings.DetailBSFixedStringOfWcharTAndTrue.Back(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, true&gt;::c_str() const</c></summary>
    public nint CStr() =>
        Bindings.DetailBSFixedStringOfWcharTAndTrue.CStr(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, true&gt;::contains(std::basic_string_view&lt;wchar_t, std::char_traits&lt;wchar_t&gt;&gt;) const</c></summary>
    public bool Contains(nint rhs) =>
        Bindings.DetailBSFixedStringOfWcharTAndTrue.Contains(Handle, rhs);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, true&gt;::data() const</c></summary>
    public nint Data() =>
        Bindings.DetailBSFixedStringOfWcharTAndTrue.Data(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, true&gt;::empty() const</c></summary>
    public bool Empty() =>
        Bindings.DetailBSFixedStringOfWcharTAndTrue.Empty(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, true&gt;::front() const</c></summary>
    public nint Front() =>
        Bindings.DetailBSFixedStringOfWcharTAndTrue.Front(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, true&gt;::length() const</c></summary>
    public uint Length() =>
        Bindings.DetailBSFixedStringOfWcharTAndTrue.Length(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, true&gt;::operator=(const wchar_t *)</c></summary>
    public DetailBSFixedStringOfWcharTAndTrue OperatorAssign(nint @string)
    {
        var result = Bindings.DetailBSFixedStringOfWcharTAndTrue.OperatorAssign(Handle, @string);
        return ShareLifetime(new DetailBSFixedStringOfWcharTAndTrue(result));
    }

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, true&gt;::size() const</c></summary>
    public uint Size() =>
        Bindings.DetailBSFixedStringOfWcharTAndTrue.Size(Handle);
}
