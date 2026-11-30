namespace F4Forge.Strings;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSLocalizedString</c>.</summary>
public sealed class BGSLocalizedString : CommonLibObject
{
    internal BGSLocalizedString(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSLocalizedString? FromHandle(nint address) => address == 0 ? null : new BGSLocalizedString(address);

    /// <summary><c>RE::BGSLocalizedString::c_str() const</c></summary>
    public nint CStr() =>
        Bindings.BGSLocalizedString.CStr(Handle);

    /// <summary><c>RE::BGSLocalizedString::data() const</c></summary>
    public nint Data() =>
        Bindings.BGSLocalizedString.Data(Handle);

    /// <summary><c>RE::BGSLocalizedString::empty() const</c></summary>
    public bool Empty() =>
        Bindings.BGSLocalizedString.Empty(Handle);

    /// <summary><c>RE::BGSLocalizedString::length() const</c></summary>
    public uint Length() =>
        Bindings.BGSLocalizedString.Length(Handle);

    /// <summary><c>RE::BGSLocalizedString::operator std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;() const</c></summary>
    public NativeValue Convert() =>
        Bindings.BGSLocalizedString.Convert(Handle);

    /// <summary><c>RE::BGSLocalizedString::operator=(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public BGSLocalizedString OperatorAssign(nint rhs)
    {
        var result = Bindings.BGSLocalizedString.OperatorAssign(Handle, rhs);
        return ShareLifetime(new BGSLocalizedString(result));
    }

    /// <summary><c>RE::BGSLocalizedString::size() const</c></summary>
    public uint Size() =>
        Bindings.BGSLocalizedString.Size(Handle);
}
