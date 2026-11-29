namespace F4Forge.Magic;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::TESEnchantableForm</c>.</summary>
public sealed class TESEnchantableForm : CommonLibObject
{
    internal TESEnchantableForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESEnchantableForm? FromHandle(nint address) => address == 0 ? null : new TESEnchantableForm(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESEnchantableForm::GetBaseCharge() const</c></summary>
    public ushort GetBaseCharge() =>
        Bindings.TESEnchantableForm.GetBaseCharge(Handle);

    /// <summary><c>RE::TESEnchantableForm::GetBaseEnchanting() const</c></summary>
    public EnchantmentItem? GetBaseEnchanting()
    {
        var result = Bindings.TESEnchantableForm.GetBaseEnchanting(Handle);
        return ShareLifetime(EnchantmentItem.FromHandle(result));
    }

    /// <summary><c>RE::TESEnchantableForm::GetCastingType() const</c></summary>
    public int GetCastingType() =>
        Bindings.TESEnchantableForm.GetCastingType(Handle);

    /// <summary><c>RE::TESEnchantableForm::SetBaseCharge(unsigned short)</c></summary>
    public void SetBaseCharge(ushort amount) =>
        Bindings.TESEnchantableForm.SetBaseCharge(Handle, amount);

    /// <summary><c>RE::TESEnchantableForm::SetBaseEnchanting(RE::EnchantmentItem*)</c></summary>
    public void SetBaseEnchanting(EnchantmentItem? ench) =>
        Bindings.TESEnchantableForm.SetBaseEnchanting(Handle, ench?.Handle ?? 0);
}
