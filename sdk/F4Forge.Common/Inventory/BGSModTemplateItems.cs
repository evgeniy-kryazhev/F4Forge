namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSMod::Template::Items</c>.</summary>
public sealed class BGSModTemplateItems : CommonLibObject
{
    internal BGSModTemplateItems(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSModTemplateItems? FromHandle(nint address) => address == 0 ? null : new BGSModTemplateItems(address);

    /// <summary><c>RE::BGSMod::Template::Items::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.BGSModTemplateItems.ClearDataComponent(Handle);

    /// <summary><c>RE::BGSMod::Template::Items::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponentOverload720839dc3656eaa(BaseFormComponent? arg0) =>
        Bindings.BGSModTemplateItems.CopyComponentOverload720839dc3656eaa(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::BGSMod::Template::Items::CopyComponent(RE::BaseFormComponent*, RE::TESForm*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0, TESForm? arg1) =>
        Bindings.BGSModTemplateItems.CopyComponentOverloadc088f4eb1ade8aed(Handle, arg0?.Handle ?? 0, arg1?.Handle ?? 0);

    /// <summary><c>RE::BGSMod::Template::Items::CreateInstanceDataForObjectAndExtra(RE::TESBoundObject&amp;, RE::ExtraDataList&amp;, const RE::INSTANCE_FILTER*, bool)</c></summary>
    public static void CreateInstanceDataForObjectAndExtra(
        TESBoundObject @object,
        ExtraDataList extra,
        nint filter,
        bool useDefault)
    {
        ArgumentNullException.ThrowIfNull(@object);
        ArgumentNullException.ThrowIfNull(extra);

        Bindings.BGSModTemplateItems.CreateInstanceDataForObjectAndExtra(@object.Handle, extra.Handle, filter, useDefault);
    }

    /// <summary><c>RE::BGSMod::Template::Items::GetFormComponentType() const</c></summary>
    public uint GetFormComponentType() =>
        Bindings.BGSModTemplateItems.GetFormComponentType(Handle);

    /// <summary><c>RE::BGSMod::Template::Items::InitComponent()</c></summary>
    public void InitComponent() =>
        Bindings.BGSModTemplateItems.InitComponent(Handle);

    /// <summary><c>RE::BGSMod::Template::Items::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.BGSModTemplateItems.InitializeDataComponent(Handle);
}
