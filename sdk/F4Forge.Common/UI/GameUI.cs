namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Input;
using F4Forge.Strings;
using F4Forge.Threading;

/// <summary>Typed view of <c>RE::UI</c>.</summary>
public sealed class GameUI : CommonLibObject
{
    internal GameUI(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameUI? FromHandle(nint address) => address == 0 ? null : new GameUI(address);

    /// <summary>Views the same native address as its primary BSInputEventReceiver base subobject.</summary>
    public BSInputEventReceiver AsBSInputEventReceiver() => ShareLifetime(new BSInputEventReceiver(Handle));

    /// <summary><c>RE::UI::CustomRendererHasQuads(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool CustomRendererHasQuads(DetailBSFixedStringOfCharAndFalse customRendererName)
    {
        ArgumentNullException.ThrowIfNull(customRendererName);

        return Bindings.UI.CustomRendererHasQuads(Handle, customRendererName.Handle);
    }

    /// <summary><c>RE::UI::GetMenu(const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public NativeValue GetMenu(DetailBSFixedStringOfCharAndFalse name)
    {
        ArgumentNullException.ThrowIfNull(name);

        return Bindings.UI.GetMenu(Handle, name.Handle);
    }

    /// <summary><c>RE::UI::GetMenuMapRWLock()</c></summary>
    public static BSReadWriteLock GetMenuMapRWLock()
    {
        var result = Bindings.UI.GetMenuMapRWLock();
        return new BSReadWriteLock(result);
    }

    /// <summary><c>RE::UI::GetMenuOpen(const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool GetMenuOpen(DetailBSFixedStringOfCharAndFalse name)
    {
        ArgumentNullException.ThrowIfNull(name);

        return Bindings.UI.GetMenuOpen(Handle, name.Handle);
    }

    /// <summary><c>RE::UI::GetSingleton()</c></summary>
    public static GameUI? GetSingleton()
    {
        var result = Bindings.UI.GetSingleton();
        return GameUI.FromHandle(result);
    }

    /// <summary><c>RE::UI::RefreshCursor()</c></summary>
    public void RefreshCursor() =>
        Bindings.UI.RefreshCursor(Handle);

    /// <summary><c>RE::UI::RegisterMenu(const char *, RE::IMenu *(*)(const RE::UIMessage &amp;), void (*)())</c></summary>
    public void RegisterMenu(nint menu, bool enableCreate, bool enableStaticUpdate) =>
        Bindings.UI.RegisterMenu(Handle, menu, enableCreate, enableStaticUpdate);

    /// <summary><c>RE::UI::UpdateControllerType()</c></summary>
    public void UpdateControllerType() =>
        Bindings.UI.UpdateControllerType(Handle);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveMenuModeChangeEvent() =>
        Events.MenuModeChangeEvent.ObserveUI(Handle);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveMenuModeCounterChangedEvent() =>
        Events.MenuModeCounterChangedEvent.ObserveUI(Handle);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveMenuOpenCloseEvent() =>
        Events.MenuOpenCloseEvent.ObserveUI(Handle);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveTutorialEvent() =>
        Events.TutorialEvent.ObserveUI(Handle);
}
