namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSGFxFunctionBase</c>.</summary>
public sealed class BSGFxFunctionBase : CommonLibObject
{
    internal BSGFxFunctionBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSGFxFunctionBase? FromHandle(nint address) => address == 0 ? null : new BSGFxFunctionBase(address);

    /// <summary><c>RE::BSGFxFunctionBase::CallFlashFunction(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void CallFlashFunction(nint arg0) =>
        Bindings.BSGFxFunctionBase.CallFlashFunction(Handle, arg0);
}
