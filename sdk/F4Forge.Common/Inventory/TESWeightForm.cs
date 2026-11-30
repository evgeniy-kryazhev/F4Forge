namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESWeightForm</c>.</summary>
public sealed class TESWeightForm : CommonLibObject
{
    internal TESWeightForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESWeightForm? FromHandle(nint address) => address == 0 ? null : new TESWeightForm(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESWeightForm::GetFormWeight() const</c></summary>
    public float GetFormWeight() =>
        Bindings.TESWeightForm.GetFormWeightOverloadd52085fcf2259fbc(Handle);

    /// <summary><c>RE::TESWeightForm::GetFormWeight(const RE::TESForm*, const RE::TBO_InstanceData*)</c></summary>
    public static float GetFormWeight(TESForm? form, TBOInstanceData? data) =>
        Bindings.TESWeightForm.GetFormWeightOverload8fe145b1f693aa6a(form?.Handle ?? 0, data?.Handle ?? 0);

    /// <summary><c>RE::TESWeightForm::SetFormWeight(float)</c></summary>
    public void SetFormWeight(float weight) =>
        Bindings.TESWeightForm.SetFormWeight(Handle, weight);
}
