namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESTexture</c>.</summary>
public sealed class TESTexture : CommonLibObject
{
    internal TESTexture(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESTexture? FromHandle(nint address) => address == 0 ? null : new TESTexture(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESTexture::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.TESTexture.ClearDataComponent(Handle);

    /// <summary><c>RE::TESTexture::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0) =>
        Bindings.TESTexture.CopyComponent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::TESTexture::GetAsNormalFile(RE::BSStringT&lt;char, 65535, RE::DynamicMemoryManagementPol&gt; &amp;) const</c></summary>
    public nint GetAsNormalFile(nint outFilename) =>
        Bindings.TESTexture.GetAsNormalFile(Handle, outFilename);

    /// <summary><c>RE::TESTexture::GetDefaultPath() const</c></summary>
    public nint GetDefaultPath() =>
        Bindings.TESTexture.GetDefaultPath(Handle);

    /// <summary><c>RE::TESTexture::GetMaxAllowedSize()</c></summary>
    public uint GetMaxAllowedSize() =>
        Bindings.TESTexture.GetMaxAllowedSize(Handle);

    /// <summary><c>RE::TESTexture::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.TESTexture.InitializeDataComponent(Handle);
}
