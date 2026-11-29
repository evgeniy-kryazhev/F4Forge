namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSSoundTagComponent</c>.</summary>
public sealed class BGSSoundTagComponent : CommonLibObject
{
    internal BGSSoundTagComponent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSSoundTagComponent? FromHandle(nint address) => address == 0 ? null : new BGSSoundTagComponent(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::BGSSoundTagComponent::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.BGSSoundTagComponent.ClearDataComponent(Handle);

    /// <summary><c>RE::BGSSoundTagComponent::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0) =>
        Bindings.BGSSoundTagComponent.CopyComponentOverload11fbc8aef1c7b750(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::BGSSoundTagComponent::CopyComponent(RE::BaseFormComponent*, RE::TESForm*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0, TESForm? arg1) =>
        Bindings.BGSSoundTagComponent.CopyComponentOverload7b9e8f5a922fa7d3(Handle, arg0?.Handle ?? 0, arg1?.Handle ?? 0);

    /// <summary><c>RE::BGSSoundTagComponent::GetFormComponentType() const</c></summary>
    public uint GetFormComponentType() =>
        Bindings.BGSSoundTagComponent.GetFormComponentType(Handle);

    /// <summary><c>RE::BGSSoundTagComponent::InitComponent()</c></summary>
    public void InitComponent() =>
        Bindings.BGSSoundTagComponent.InitComponent(Handle);

    /// <summary><c>RE::BGSSoundTagComponent::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.BGSSoundTagComponent.InitializeDataComponent(Handle);
}
