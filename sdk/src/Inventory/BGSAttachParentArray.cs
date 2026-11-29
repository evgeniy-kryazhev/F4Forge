namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSAttachParentArray</c>.</summary>
public sealed class BGSAttachParentArray : CommonLibObject
{
    internal BGSAttachParentArray(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSAttachParentArray? FromHandle(nint address) => address == 0 ? null : new BGSAttachParentArray(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::BGSAttachParentArray::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.BGSAttachParentArray.ClearDataComponent(Handle);

    /// <summary><c>RE::BGSAttachParentArray::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0) =>
        Bindings.BGSAttachParentArray.CopyComponentOverload86c9bc7304390cf6(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::BGSAttachParentArray::CopyComponent(RE::BaseFormComponent*, RE::TESForm*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0, TESForm? arg1) =>
        Bindings.BGSAttachParentArray.CopyComponentOverload4e43eb9e44effa61(Handle, arg0?.Handle ?? 0, arg1?.Handle ?? 0);

    /// <summary><c>RE::BGSAttachParentArray::GetFormComponentType() const</c></summary>
    public uint GetFormComponentType() =>
        Bindings.BGSAttachParentArray.GetFormComponentType(Handle);

    /// <summary><c>RE::BGSAttachParentArray::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.BGSAttachParentArray.InitializeDataComponent(Handle);

    /// <summary><c>RE::BGSAttachParentArray::SetParentGroupNumber(RE::BGSKeyword*, unsigned int)</c></summary>
    public void SetParentGroupNumber(BGSKeyword? parent, uint groupID) =>
        Bindings.BGSAttachParentArray.SetParentGroupNumber(Handle, parent?.Handle ?? 0, groupID);
}
