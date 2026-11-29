namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::FunctionHandler</c>.</summary>
public sealed class GFxFunctionHandler : CommonLibObject
{
    internal GFxFunctionHandler(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxFunctionHandler? FromHandle(nint address) => address == 0 ? null : new GFxFunctionHandler(address);

    /// <summary><c>Scaleform::GFx::FunctionHandler::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint @params) =>
        Bindings.Scaleform.GFxFunctionHandler.Call(Handle, @params);
}
