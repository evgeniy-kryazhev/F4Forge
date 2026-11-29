namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESForm::FormSortFunc</c>.</summary>
public sealed class TESFormFormSortFunc : CommonLibObject
{
    internal TESFormFormSortFunc(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESFormFormSortFunc? FromHandle(nint address) => address == 0 ? null : new TESFormFormSortFunc(address);

    /// <summary><c>RE::TESForm::FormSortFunc::operator()(const RE::TESForm*, const RE::TESForm*)</c></summary>
    public int OperatorCall(TESForm? arg1, TESForm? arg2) =>
        Bindings.TESFormFormSortFunc.OperatorCall(Handle, arg1?.Handle ?? 0, arg2?.Handle ?? 0);
}
