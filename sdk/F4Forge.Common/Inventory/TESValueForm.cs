namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESValueForm</c>.</summary>
public sealed class TESValueForm : CommonLibObject
{
    internal TESValueForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESValueForm? FromHandle(nint address) => address == 0 ? null : new TESValueForm(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESValueForm::GetFormValue() const</c></summary>
    public int GetFormValue() =>
        Bindings.TESValueForm.GetFormValueOverload438e01b99f9c42b0(Handle);

    /// <summary><c>RE::TESValueForm::GetFormValue(const RE::TESForm*, const RE::TBO_InstanceData*)</c></summary>
    public static uint GetFormValue(TESForm? form, TBOInstanceData? data) =>
        Bindings.TESValueForm.GetFormValueOverloada9d13ce788781506(form?.Handle ?? 0, data?.Handle ?? 0);

    /// <summary><c>RE::TESValueForm::SetFormValue(RE::TESForm&amp;, int)</c></summary>
    public static void SetFormValue(TESForm form, int @value)
    {
        ArgumentNullException.ThrowIfNull(form);

        Bindings.TESValueForm.SetFormValue(form.Handle, @value);
    }
}
