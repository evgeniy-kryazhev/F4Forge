namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::MessageBoxMenu</c>.</summary>
public sealed class MessageBoxMenu : CommonLibObject
{
    internal MessageBoxMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MessageBoxMenu? FromHandle(nint address) => address == 0 ? null : new MessageBoxMenu(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::MessageBoxMenu::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint arg0) =>
        Bindings.MessageBoxMenu.Call(Handle, arg0);

    /// <summary><c>RE::MessageBoxMenu::MapCodeObjectFunctions()</c></summary>
    public void MapCodeObjectFunctions() =>
        Bindings.MessageBoxMenu.MapCodeObjectFunctions(Handle);

    /// <summary><c>RE::MessageBoxMenu::ProcessMessage(RE::UIMessage&amp;)</c></summary>
    public int ProcessMessage(UIMessage arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        return Bindings.MessageBoxMenu.ProcessMessage(Handle, arg0.Handle);
    }

    /// <summary><c>RE::MessageBoxMenu::ShowMessage()</c></summary>
    public void ShowMessage() =>
        Bindings.MessageBoxMenu.ShowMessage(Handle);
}
