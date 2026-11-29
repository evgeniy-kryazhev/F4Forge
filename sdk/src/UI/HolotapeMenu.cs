namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Input;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::HolotapeMenu</c>.</summary>
public sealed class HolotapeMenu : CommonLibObject
{
    internal HolotapeMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HolotapeMenu? FromHandle(nint address) => address == 0 ? null : new HolotapeMenu(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::HolotapeMenu::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint arg0) =>
        Bindings.HolotapeMenu.Call(Handle, arg0);

    /// <summary><c>RE::HolotapeMenu::CanHandleWhenDisabled(const RE::ButtonEvent*)</c></summary>
    public bool CanHandleWhenDisabled(ButtonEvent? @event) =>
        Bindings.HolotapeMenu.CanHandleWhenDisabled(Handle, @event?.Handle ?? 0);

    /// <summary><c>RE::HolotapeMenu::MapCodeObjectFunctions()</c></summary>
    public void MapCodeObjectFunctions() =>
        Bindings.HolotapeMenu.MapCodeObjectFunctions(Handle);

    /// <summary><c>RE::HolotapeMenu::OnButtonEventRelease(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool OnButtonEventRelease(DetailBSFixedStringOfCharAndFalse eventName)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        return Bindings.HolotapeMenu.OnButtonEventRelease(Handle, eventName.Handle);
    }

    /// <summary><c>RE::HolotapeMenu::OnThumbstickEvent(const RE::ThumbstickEvent*)</c></summary>
    public void OnThumbstickEvent(nint @event) =>
        Bindings.HolotapeMenu.OnThumbstickEvent(Handle, @event);

    /// <summary><c>RE::HolotapeMenu::ProcessCancel()</c></summary>
    public void ProcessCancel() =>
        Bindings.HolotapeMenu.ProcessCancel(Handle);

    /// <summary><c>RE::HolotapeMenu::ProcessChatterImpl(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void ProcessChatterImpl(nint arg0) =>
        Bindings.HolotapeMenu.ProcessChatterImpl(Handle, arg0);

    /// <summary><c>RE::HolotapeMenu::ProcessEvent(const RE::MenuOpenCloseEvent&amp;, RE::BSTEventSource&lt;RE::MenuOpenCloseEvent&gt; *)</c></summary>
    public int ProcessEvent(nint @event, nint source) =>
        Bindings.HolotapeMenu.ProcessEvent(Handle, @event, source);

    /// <summary><c>RE::HolotapeMenu::ShouldHandleEvent(const RE::InputEvent*)</c></summary>
    public bool ShouldHandleEvent(InputEvent? @event) =>
        Bindings.HolotapeMenu.ShouldHandleEvent(Handle, @event?.Handle ?? 0);

    /// <summary><c>RE::HolotapeMenu::ShowHolotapeInPipboy(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public static void ShowHolotapeInPipboy(DetailBSFixedStringOfCharAndFalse holotapePath)
    {
        ArgumentNullException.ThrowIfNull(holotapePath);

        Bindings.HolotapeMenu.ShowHolotapeInPipboy(holotapePath.Handle);
    }

    /// <summary><c>RE::HolotapeMenu::ShowHolotapeInTerminal(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public static void ShowHolotapeInTerminal(DetailBSFixedStringOfCharAndFalse holotapePath)
    {
        ArgumentNullException.ThrowIfNull(holotapePath);

        Bindings.HolotapeMenu.ShowHolotapeInTerminal(holotapePath.Handle);
    }
}
