namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSListForm</c>.</summary>
public sealed class BGSListForm : CommonLibObject, IGameForm<BGSListForm>
{
    internal BGSListForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSListForm? FromHandle(nint address) => address == 0 ? null : new BGSListForm(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x5E;

    /// <summary><c>RE::BGSListForm::AddScriptAddedForm(RE::TESForm*)</c></summary>
    public void AddScriptAddedForm(TESForm? form) =>
        Bindings.BGSListForm.AddScriptAddedForm(Handle, form?.Handle ?? 0);

    /// <summary><c>RE::BGSListForm::ContainsItem(const RE::TESForm*) const</c></summary>
    public bool ContainsItem(TESForm? form) =>
        Bindings.BGSListForm.ContainsItem(Handle, form?.Handle ?? 0);

    /// <summary><c>RE::BGSListForm::ForEachForm(std::function&lt;RE::BSContainer::ForEachResult (RE::TESForm *)&gt;) const</c></summary>
    public void ForEachForm(nint callback) =>
        Bindings.BGSListForm.ForEachForm(Handle, callback);

    /// <summary><c>RE::BGSListForm::GetItemIndex(const RE::TESForm&amp;) const</c></summary>
    public NativeValue GetItemIndex(TESForm item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return Bindings.BGSListForm.GetItemIndex(Handle, item.Handle);
    }
}
