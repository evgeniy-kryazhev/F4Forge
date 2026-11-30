namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::SWFToCodeFunctionHandler</c>.</summary>
public sealed class SWFToCodeFunctionHandler : CommonLibObject
{
    internal SWFToCodeFunctionHandler(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static SWFToCodeFunctionHandler? FromHandle(nint address) => address == 0 ? null : new SWFToCodeFunctionHandler(address);

    /// <summary><c>RE::SWFToCodeFunctionHandler::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint arg0) =>
        Bindings.SWFToCodeFunctionHandler.Call(Handle, arg0);

    /// <summary><c>RE::SWFToCodeFunctionHandler::MapCodeMethodToASFunction(const char *, int)</c></summary>
    public void MapCodeMethodToASFunction(nint functionName, int functionID) =>
        Bindings.SWFToCodeFunctionHandler.MapCodeMethodToASFunction(Handle, functionName, functionID);

    /// <summary><c>RE::SWFToCodeFunctionHandler::MapCodeObjectFunctions()</c></summary>
    public void MapCodeObjectFunctions() =>
        Bindings.SWFToCodeFunctionHandler.MapCodeObjectFunctions(Handle);

    /// <summary><c>RE::SWFToCodeFunctionHandler::RegisterCodeObject(Scaleform::GFx::Movie &amp;, Scaleform::GFx::Value &amp;)</c></summary>
    public void RegisterCodeObject(nint movie, nint menuObj) =>
        Bindings.SWFToCodeFunctionHandler.RegisterCodeObject(Handle, movie, menuObj);
}
