namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TerminalMenuButtons</c>.</summary>
public sealed class TerminalMenuButtons : CommonLibObject
{
    internal TerminalMenuButtons(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TerminalMenuButtons? FromHandle(nint address) => address == 0 ? null : new TerminalMenuButtons(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::TerminalMenuButtons::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint arg0) =>
        Bindings.TerminalMenuButtons.Call(Handle, arg0);

    /// <summary><c>RE::TerminalMenuButtons::MapCodeObjectFunctions()</c></summary>
    public void MapCodeObjectFunctions() =>
        Bindings.TerminalMenuButtons.MapCodeObjectFunctions(Handle);

    /// <summary><c>RE::TerminalMenuButtons::ProcessMessage(RE::UIMessage&amp;)</c></summary>
    public int ProcessMessage(UIMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return Bindings.TerminalMenuButtons.ProcessMessage(Handle, message.Handle);
    }
}
