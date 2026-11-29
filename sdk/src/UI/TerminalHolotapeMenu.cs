namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TerminalHolotapeMenu</c>.</summary>
public sealed class TerminalHolotapeMenu : CommonLibObject
{
    internal TerminalHolotapeMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TerminalHolotapeMenu? FromHandle(nint address) => address == 0 ? null : new TerminalHolotapeMenu(address);

    /// <summary>Views the same native address as its primary HolotapeMenu base subobject.</summary>
    public HolotapeMenu AsHolotapeMenu() => ShareLifetime(new HolotapeMenu(Handle));

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::TerminalHolotapeMenu::ProcessCancel()</c></summary>
    public void ProcessCancel() =>
        Bindings.TerminalHolotapeMenu.ProcessCancel(Handle);

    /// <summary><c>RE::TerminalHolotapeMenu::ProcessChatterImpl(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void ProcessChatterImpl(nint arg0) =>
        Bindings.TerminalHolotapeMenu.ProcessChatterImpl(Handle, arg0);
}
