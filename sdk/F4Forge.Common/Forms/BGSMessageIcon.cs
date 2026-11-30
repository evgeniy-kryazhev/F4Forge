namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BGSMessageIcon</c>.</summary>
public sealed class BGSMessageIcon : CommonLibObject
{
    internal BGSMessageIcon(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSMessageIcon? FromHandle(nint address) => address == 0 ? null : new BGSMessageIcon(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::BGSMessageIcon::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.BGSMessageIcon.ClearDataComponent(Handle);

    /// <summary><c>RE::BGSMessageIcon::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0) =>
        Bindings.BGSMessageIcon.CopyComponent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::BGSMessageIcon::GetMessageIconTextureName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetMessageIconTextureName()
    {
        var result = Bindings.BGSMessageIcon.GetMessageIconTextureName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BGSMessageIcon::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.BGSMessageIcon.InitializeDataComponent(Handle);

    /// <summary><c>RE::BGSMessageIcon::SetMessageIconTextureName(RE::detail::BSFixedString&lt;char, false&gt;)</c></summary>
    public void SetMessageIconTextureName(DetailBSFixedStringOfCharAndFalse texture)
    {
        ArgumentNullException.ThrowIfNull(texture);

        Bindings.BGSMessageIcon.SetMessageIconTextureName(Handle, texture.Handle);
    }
}
