namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TESIdleForm</c>.</summary>
public sealed class TESIdleForm : CommonLibObject, IGameForm<TESIdleForm>
{
    internal TESIdleForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESIdleForm? FromHandle(nint address) => address == 0 ? null : new TESIdleForm(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x51;

    /// <summary><c>RE::TESIdleForm::CheckConditions(RE::TESObjectREFR*, RE::TESObjectREFR*, bool)</c></summary>
    public bool CheckConditions(TESObjectREFR? actionRef, TESObjectREFR? targetRef, bool recurseUp) =>
        Bindings.TESIdleForm.CheckConditions(Handle, actionRef?.Handle ?? 0, targetRef?.Handle ?? 0, recurseUp);
}
