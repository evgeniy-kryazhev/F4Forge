namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Input;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::TerminalMenu</c>.</summary>
public sealed class TerminalMenu : CommonLibObject
{
    internal TerminalMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TerminalMenu? FromHandle(nint address) => address == 0 ? null : new TerminalMenu(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::TerminalMenu::AdvanceMovie(float, unsigned long long)</c></summary>
    public void AdvanceMovie(float timeDelta, ulong time) =>
        Bindings.TerminalMenu.AdvanceMovie(Handle, timeDelta, time);

    /// <summary><c>RE::TerminalMenu::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint arg0) =>
        Bindings.TerminalMenu.Call(Handle, arg0);

    /// <summary><c>RE::TerminalMenu::CanHandleWhenDisabled(const RE::ButtonEvent*)</c></summary>
    public bool CanHandleWhenDisabled(ButtonEvent? @event) =>
        Bindings.TerminalMenu.CanHandleWhenDisabled(Handle, @event?.Handle ?? 0);

    /// <summary><c>RE::TerminalMenu::MapCodeObjectFunctions()</c></summary>
    public void MapCodeObjectFunctions() =>
        Bindings.TerminalMenu.MapCodeObjectFunctions(Handle);

    /// <summary><c>RE::TerminalMenu::OnButtonEvent(const RE::ButtonEvent*)</c></summary>
    public void OnButtonEvent(ButtonEvent? @event) =>
        Bindings.TerminalMenu.OnButtonEvent(Handle, @event?.Handle ?? 0);

    /// <summary><c>RE::TerminalMenu::OnButtonEventRelease(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool OnButtonEventRelease(DetailBSFixedStringOfCharAndFalse eventName)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        return Bindings.TerminalMenu.OnButtonEventRelease(Handle, eventName.Handle);
    }

    /// <summary><c>RE::TerminalMenu::ProcessMessage(RE::UIMessage&amp;)</c></summary>
    public int ProcessMessage(UIMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return Bindings.TerminalMenu.ProcessMessage(Handle, message.Handle);
    }

    /// <summary><c>RE::TerminalMenu::ShouldHandleEvent(const RE::InputEvent*)</c></summary>
    public bool ShouldHandleEvent(InputEvent? @event) =>
        Bindings.TerminalMenu.ShouldHandleEvent(Handle, @event?.Handle ?? 0);
}
