namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESFullName</c>.</summary>
public sealed class TESFullName : CommonLibObject
{
    internal TESFullName(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESFullName? FromHandle(nint address) => address == 0 ? null : new TESFullName(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESFullName::GetFullName() const</c></summary>
    public nint GetFullName() =>
        Bindings.TESFullName.GetFullNameOverload64772aa4bc4b5620(Handle);

    /// <summary><c>RE::TESFullName::GetFullName(const RE::TESForm&amp;, bool)</c></summary>
    public static NativeValue GetFullName(TESForm form, bool strict)
    {
        ArgumentNullException.ThrowIfNull(form);

        return Bindings.TESFullName.GetFullNameOverload10428d12a8c8d917(form.Handle, strict);
    }

    /// <summary><c>RE::TESFullName::GetFullNameLength() const</c></summary>
    public uint GetFullNameLength() =>
        Bindings.TESFullName.GetFullNameLength(Handle);

    /// <summary><c>RE::TESFullName::GetSparseFullNameMap()</c></summary>
    public static nint GetSparseFullNameMap() =>
        Bindings.TESFullName.GetSparseFullNameMap();

    /// <summary><c>RE::TESFullName::SetFullName(RE::TESForm&amp;, std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public static void SetFullName(TESForm form, nint fullName)
    {
        ArgumentNullException.ThrowIfNull(form);

        Bindings.TESFullName.SetFullName(form.Handle, fullName);
    }
}
