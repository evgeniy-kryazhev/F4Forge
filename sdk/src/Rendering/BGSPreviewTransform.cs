namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSPreviewTransform</c>.</summary>
public sealed class BGSPreviewTransform : CommonLibObject
{
    internal BGSPreviewTransform(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSPreviewTransform? FromHandle(nint address) => address == 0 ? null : new BGSPreviewTransform(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::BGSPreviewTransform::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.BGSPreviewTransform.ClearDataComponent(Handle);

    /// <summary><c>RE::BGSPreviewTransform::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0) =>
        Bindings.BGSPreviewTransform.CopyComponentOverload814873f6d417f118(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::BGSPreviewTransform::CopyComponent(RE::BaseFormComponent*, RE::TESForm*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0, TESForm? arg1) =>
        Bindings.BGSPreviewTransform.CopyComponentOverload1ffb0a920995161b(Handle, arg0?.Handle ?? 0, arg1?.Handle ?? 0);

    /// <summary><c>RE::BGSPreviewTransform::GetFormComponentType() const</c></summary>
    public uint GetFormComponentType() =>
        Bindings.BGSPreviewTransform.GetFormComponentType(Handle);

    /// <summary><c>RE::BGSPreviewTransform::InitComponent()</c></summary>
    public void InitComponent() =>
        Bindings.BGSPreviewTransform.InitComponent(Handle);

    /// <summary><c>RE::BGSPreviewTransform::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.BGSPreviewTransform.InitializeDataComponent(Handle);
}
