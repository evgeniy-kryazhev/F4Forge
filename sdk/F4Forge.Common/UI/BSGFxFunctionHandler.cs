namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSGFxFunctionHandler</c>.</summary>
public sealed class BSGFxFunctionHandler : CommonLibObject
{
    internal BSGFxFunctionHandler(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSGFxFunctionHandler? FromHandle(nint address) => address == 0 ? null : new BSGFxFunctionHandler(address);

    /// <summary><c>RE::BSGFxFunctionHandler::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint arg0) =>
        Bindings.BSGFxFunctionHandler.Call(Handle, arg0);
}
