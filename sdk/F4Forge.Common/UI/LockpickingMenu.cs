namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Input;
using F4Forge.Strings;
using F4Forge.World;

/// <summary>Typed view of <c>RE::LockpickingMenu</c>.</summary>
public sealed class LockpickingMenu : CommonLibObject
{
    internal LockpickingMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static LockpickingMenu? FromHandle(nint address) => address == 0 ? null : new LockpickingMenu(address);

    /// <summary>Views the same native address as its primary GameMenuBase base subobject.</summary>
    public GameMenuBase AsGameMenuBase() => ShareLifetime(new GameMenuBase(Handle));

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::LockpickingMenu::AdvanceMovie(float, unsigned long long)</c></summary>
    public void AdvanceMovie(float timeDelta, ulong time) =>
        Bindings.LockpickingMenu.AdvanceMovie(Handle, timeDelta, time);

    /// <summary><c>RE::LockpickingMenu::DamageLockpick()</c></summary>
    public static void DamageLockpick() =>
        Bindings.LockpickingMenu.DamageLockpick();

    /// <summary><c>RE::LockpickingMenu::OnButtonEvent(const RE::ButtonEvent*)</c></summary>
    public void OnButtonEvent(ButtonEvent? arg0) =>
        Bindings.LockpickingMenu.OnButtonEvent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::LockpickingMenu::OnButtonEventRelease(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool OnButtonEventRelease(DetailBSFixedStringOfCharAndFalse eventName)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        return Bindings.LockpickingMenu.OnButtonEventRelease(Handle, eventName.Handle);
    }

    /// <summary><c>RE::LockpickingMenu::OnMouseMoveEvent(const RE::MouseMoveEvent*)</c></summary>
    public void OnMouseMoveEvent(nint arg0) =>
        Bindings.LockpickingMenu.OnMouseMoveEvent(Handle, arg0);

    /// <summary><c>RE::LockpickingMenu::OnThumbstickEvent(const RE::ThumbstickEvent*)</c></summary>
    public void OnThumbstickEvent(nint arg0) =>
        Bindings.LockpickingMenu.OnThumbstickEvent(Handle, arg0);

    /// <summary><c>RE::LockpickingMenu::OpenLockpickingMenu(RE::TESObjectREFR*)</c></summary>
    public static void OpenLockpickingMenu(TESObjectREFR? lockedRef) =>
        Bindings.LockpickingMenu.OpenLockpickingMenu(lockedRef?.Handle ?? 0);

    /// <summary><c>RE::LockpickingMenu::ProcessMessage(RE::UIMessage&amp;)</c></summary>
    public int ProcessMessage(UIMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return Bindings.LockpickingMenu.ProcessMessage(Handle, message.Handle);
    }

    /// <summary><c>RE::LockpickingMenu::ShouldHandleEvent(const RE::InputEvent*)</c></summary>
    public bool ShouldHandleEvent(InputEvent? arg0) =>
        Bindings.LockpickingMenu.ShouldHandleEvent(Handle, arg0?.Handle ?? 0);
}
