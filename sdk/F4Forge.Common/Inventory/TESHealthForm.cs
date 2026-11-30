namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESHealthForm</c>.</summary>
public sealed class TESHealthForm : CommonLibObject
{
    internal TESHealthForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESHealthForm? FromHandle(nint address) => address == 0 ? null : new TESHealthForm(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESHealthForm::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.TESHealthForm.ClearDataComponent(Handle);

    /// <summary><c>RE::TESHealthForm::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0) =>
        Bindings.TESHealthForm.CopyComponent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::TESHealthForm::GetFormHealth(const RE::TESForm*, const RE::TBO_InstanceData*)</c></summary>
    public static uint GetFormHealth(TESForm? form, TBOInstanceData? data) =>
        Bindings.TESHealthForm.GetFormHealth(form?.Handle ?? 0, data?.Handle ?? 0);

    /// <summary><c>RE::TESHealthForm::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.TESHealthForm.InitializeDataComponent(Handle);
}
