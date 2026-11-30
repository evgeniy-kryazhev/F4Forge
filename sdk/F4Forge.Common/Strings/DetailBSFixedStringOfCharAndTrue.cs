namespace F4Forge.Strings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::detail::BSFixedString&lt;char, true&gt;</c>.</summary>
public sealed class DetailBSFixedStringOfCharAndTrue : CommonLibObject
{
    internal DetailBSFixedStringOfCharAndTrue(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static DetailBSFixedStringOfCharAndTrue? FromHandle(nint address) => address == 0 ? null : new DetailBSFixedStringOfCharAndTrue(address);

    /// <summary><c>RE::detail::BSFixedString&lt;char, true&gt;::BSFixedString(const char *)</c></summary>
    public static OwnedValue<DetailBSFixedStringOfCharAndTrue> Create(nint @string)
    {
        var result = Bindings.DetailBSFixedStringOfCharAndTrue.CreateOverloadd21d69c1501a3515(@string);
        return OwnedValue<DetailBSFixedStringOfCharAndTrue>.Create(result, static address => new DetailBSFixedStringOfCharAndTrue(address));
    }

    /// <summary><c>RE::detail::BSFixedString&lt;char, true&gt;::back() const</c></summary>
    public nint Back() =>
        Bindings.DetailBSFixedStringOfCharAndTrue.Back(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, true&gt;::c_str() const</c></summary>
    public nint CStr() =>
        Bindings.DetailBSFixedStringOfCharAndTrue.CStr(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, true&gt;::contains(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;) const</c></summary>
    public bool Contains(nint rhs) =>
        Bindings.DetailBSFixedStringOfCharAndTrue.Contains(Handle, rhs);

    /// <summary><c>RE::detail::BSFixedString&lt;char, true&gt;::data() const</c></summary>
    public nint Data() =>
        Bindings.DetailBSFixedStringOfCharAndTrue.Data(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, true&gt;::empty() const</c></summary>
    public bool Empty() =>
        Bindings.DetailBSFixedStringOfCharAndTrue.Empty(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, true&gt;::front() const</c></summary>
    public nint Front() =>
        Bindings.DetailBSFixedStringOfCharAndTrue.Front(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, true&gt;::length() const</c></summary>
    public uint Length() =>
        Bindings.DetailBSFixedStringOfCharAndTrue.Length(Handle);

    /// <summary><c>RE::detail::BSFixedString&lt;char, true&gt;::operator=(const char *)</c></summary>
    public DetailBSFixedStringOfCharAndTrue OperatorAssign(nint @string)
    {
        var result = Bindings.DetailBSFixedStringOfCharAndTrue.OperatorAssign(Handle, @string);
        return ShareLifetime(new DetailBSFixedStringOfCharAndTrue(result));
    }

    /// <summary><c>RE::detail::BSFixedString&lt;char, true&gt;::size() const</c></summary>
    public uint Size() =>
        Bindings.DetailBSFixedStringOfCharAndTrue.Size(Handle);
}
