namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Input;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::LoadingMenu</c>.</summary>
public sealed class LoadingMenu : CommonLibObject
{
    internal LoadingMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static LoadingMenu? FromHandle(nint address) => address == 0 ? null : new LoadingMenu(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::LoadingMenu::AdvanceMovie(float, unsigned long long)</c></summary>
    public void AdvanceMovie(float timeDelta, ulong time) =>
        Bindings.LoadingMenu.AdvanceMovie(Handle, timeDelta, time);

    /// <summary><c>RE::LoadingMenu::Call(const Scaleform::GFx::FunctionHandler::Params &amp;)</c></summary>
    public void Call(nint arg0) =>
        Bindings.LoadingMenu.Call(Handle, arg0);

    /// <summary><c>RE::LoadingMenu::MapCodeObjectFunctions()</c></summary>
    public void MapCodeObjectFunctions() =>
        Bindings.LoadingMenu.MapCodeObjectFunctions(Handle);

    /// <summary><c>RE::LoadingMenu::OnButtonEvent(const RE::ButtonEvent*)</c></summary>
    public void OnButtonEvent(ButtonEvent? arg0) =>
        Bindings.LoadingMenu.OnButtonEvent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::LoadingMenu::OnButtonEventRelease(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool OnButtonEventRelease(DetailBSFixedStringOfCharAndFalse eventName)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        return Bindings.LoadingMenu.OnButtonEventRelease(Handle, eventName.Handle);
    }

    /// <summary><c>RE::LoadingMenu::OnThumbstickEvent(const RE::ThumbstickEvent*)</c></summary>
    public void OnThumbstickEvent(nint arg0) =>
        Bindings.LoadingMenu.OnThumbstickEvent(Handle, arg0);

    /// <summary><c>RE::LoadingMenu::PopulateLoadScreens()</c></summary>
    public void PopulateLoadScreens() =>
        Bindings.LoadingMenu.PopulateLoadScreens(Handle);

    /// <summary><c>RE::LoadingMenu::ProcessMessage(RE::UIMessage&amp;)</c></summary>
    public int ProcessMessage(UIMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return Bindings.LoadingMenu.ProcessMessage(Handle, message.Handle);
    }

    /// <summary><c>RE::LoadingMenu::ShouldHandleEvent(const RE::InputEvent*)</c></summary>
    public bool ShouldHandleEvent(InputEvent? arg0) =>
        Bindings.LoadingMenu.ShouldHandleEvent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::LoadingMenu::StartTestingLoadMenu()</c></summary>
    public static void StartTestingLoadMenu() =>
        Bindings.LoadingMenu.StartTestingLoadMenu();
}
