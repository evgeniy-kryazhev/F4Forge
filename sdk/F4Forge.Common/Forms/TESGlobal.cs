namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESGlobal</c>.</summary>
public sealed class TESGlobal : CommonLibObject, IGameForm<TESGlobal>
{
    internal TESGlobal(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESGlobal? FromHandle(nint address) => address == 0 ? null : new TESGlobal(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x0B;

    /// <summary><c>RE::TESGlobal::GetValue() const</c></summary>
    public float GetValue() =>
        Bindings.TESGlobal.GetValue(Handle);
}
