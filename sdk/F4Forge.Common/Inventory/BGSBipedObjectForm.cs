namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSBipedObjectForm</c>.</summary>
public sealed class BGSBipedObjectForm : CommonLibObject
{
    internal BGSBipedObjectForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSBipedObjectForm? FromHandle(nint address) => address == 0 ? null : new BGSBipedObjectForm(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::BGSBipedObjectForm::FillsBipedSlot(int) const</c></summary>
    public bool FillsBipedSlot(int bipedSlot) =>
        Bindings.BGSBipedObjectForm.FillsBipedSlot(Handle, bipedSlot);
}
