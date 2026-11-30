namespace F4Forge.Strings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::detail::BSFixedString&lt;wchar_t, false&gt;</c>.</summary>
public sealed class DetailBSFixedStringOfWcharTAndFalse : CommonLibObject
{
    internal DetailBSFixedStringOfWcharTAndFalse(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static DetailBSFixedStringOfWcharTAndFalse? FromHandle(nint address) => address == 0 ? null : new DetailBSFixedStringOfWcharTAndFalse(address);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, false&gt;::BSFixedString(const wchar_t *)</c></summary>
    public static OwnedValue<DetailBSFixedStringOfWcharTAndFalse> Create(nint @string)
    {
        var result = Bindings.DetailBSFixedStringOfWcharTAndFalse.CreateOverloadb475533b451ca8a2(@string);
        return OwnedValue<DetailBSFixedStringOfWcharTAndFalse>.Create(result, static address => new DetailBSFixedStringOfWcharTAndFalse(address));
    }

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, false&gt;::back() const</c></summary>
    public nint Back() =>
        Bindings.DetailBSFixedStringOfWcharTAndFalse.Back(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, false&gt;::c_str() const</c></summary>
    public nint CStr() =>
        Bindings.DetailBSFixedStringOfWcharTAndFalse.CStr(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, false&gt;::contains(std::basic_string_view&lt;wchar_t, std::char_traits&lt;wchar_t&gt;&gt;) const</c></summary>
    public bool Contains(nint rhs) =>
        Bindings.DetailBSFixedStringOfWcharTAndFalse.Contains(Handle, rhs);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, false&gt;::data() const</c></summary>
    public nint Data() =>
        Bindings.DetailBSFixedStringOfWcharTAndFalse.Data(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, false&gt;::empty() const</c></summary>
    public bool Empty() =>
        Bindings.DetailBSFixedStringOfWcharTAndFalse.Empty(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, false&gt;::front() const</c></summary>
    public nint Front() =>
        Bindings.DetailBSFixedStringOfWcharTAndFalse.Front(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, false&gt;::length() const</c></summary>
    public uint Length() =>
        Bindings.DetailBSFixedStringOfWcharTAndFalse.Length(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, false&gt;::operator=(const wchar_t *)</c></summary>
    public DetailBSFixedStringOfWcharTAndFalse OperatorAssign(nint @string)
    {
        var result = Bindings.DetailBSFixedStringOfWcharTAndFalse.OperatorAssign(Handle, @string);
        return ShareLifetime(new DetailBSFixedStringOfWcharTAndFalse(result));
    }

    /// <summary><c>RE::detail::BSFixedString&lt;wchar_t, false&gt;::size() const</c></summary>
    public uint Size() =>
        Bindings.DetailBSFixedStringOfWcharTAndFalse.Size(Handle);
}
