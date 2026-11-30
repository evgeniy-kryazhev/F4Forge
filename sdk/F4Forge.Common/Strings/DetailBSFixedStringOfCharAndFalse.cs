namespace F4Forge.Strings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::detail::BSFixedString&lt;char, false&gt;</c>.</summary>
public sealed class DetailBSFixedStringOfCharAndFalse : CommonLibObject
{
    internal DetailBSFixedStringOfCharAndFalse(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static DetailBSFixedStringOfCharAndFalse? FromHandle(nint address) => address == 0 ? null : new DetailBSFixedStringOfCharAndFalse(address);

    /// <summary><c>RE::detail::BSFixedString&lt;char, false&gt;::BSFixedString(const char *)</c></summary>
    public static OwnedValue<DetailBSFixedStringOfCharAndFalse> Create(nint @string)
    {
        var result = Bindings.DetailBSFixedStringOfCharAndFalse.CreateOverloadd476bb224ba048d2(@string);
        return OwnedValue<DetailBSFixedStringOfCharAndFalse>.Create(result, static address => new DetailBSFixedStringOfCharAndFalse(address));
    }

    /// <summary><c>RE::detail::BSFixedString&lt;char, false&gt;::back() const</c></summary>
    public nint Back() =>
        Bindings.DetailBSFixedStringOfCharAndFalse.Back(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, false&gt;::c_str() const</c></summary>
    public nint CStr() =>
        Bindings.DetailBSFixedStringOfCharAndFalse.CStr(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, false&gt;::contains(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;) const</c></summary>
    public bool Contains(nint rhs) =>
        Bindings.DetailBSFixedStringOfCharAndFalse.Contains(Handle, rhs);

    /// <summary><c>RE::detail::BSFixedString&lt;char, false&gt;::data() const</c></summary>
    public nint Data() =>
        Bindings.DetailBSFixedStringOfCharAndFalse.Data(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, false&gt;::empty() const</c></summary>
    public bool Empty() =>
        Bindings.DetailBSFixedStringOfCharAndFalse.Empty(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, false&gt;::front() const</c></summary>
    public nint Front() =>
        Bindings.DetailBSFixedStringOfCharAndFalse.Front(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, false&gt;::length() const</c></summary>
    public uint Length() =>
        Bindings.DetailBSFixedStringOfCharAndFalse.Length(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, false&gt;::operator=(const char *)</c></summary>
    public DetailBSFixedStringOfCharAndFalse OperatorAssign(nint @string)
    {
        var result = Bindings.DetailBSFixedStringOfCharAndFalse.OperatorAssign(Handle, @string);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::detail::BSFixedString&lt;char, false&gt;::size() const</c></summary>
    public uint Size() =>
        Bindings.DetailBSFixedStringOfCharAndFalse.Size(Handle);
}
