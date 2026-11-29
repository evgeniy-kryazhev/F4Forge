namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Input;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::IMenu</c>.</summary>
public sealed class IMenu : CommonLibObject
{
    internal IMenu(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IMenu? FromHandle(nint address) => address == 0 ? null : new IMenu(address);

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::IMenu::AdvanceMovie(float, unsigned long long)</c></summary>
    public void AdvanceMovie(float timeDelta, ulong time) =>
        Bindings.IMenu.AdvanceMovie(Handle, timeDelta, time);

    /// <summary><c>RE::IMenu::AdvancesUnderPauseMenu() const</c></summary>
    public bool AdvancesUnderPauseMenu() =>
        Bindings.IMenu.AdvancesUnderPauseMenu(Handle);

    /// <summary><c>RE::IMenu::AssignsCursorToRenderer() const</c></summary>
    public bool AssignsCursorToRenderer() =>
        Bindings.IMenu.AssignsCursorToRenderer(Handle);

    /// <summary><c>RE::IMenu::CacheShaderFXQuadsForRenderer_Impl()</c></summary>
    public bool CacheShaderFXQuadsForRendererImpl() =>
        Bindings.IMenu.CacheShaderFXQuadsForRendererImpl(Handle);

    /// <summary><c>RE::IMenu::CanAdvanceMovie(bool)</c></summary>
    public bool CanAdvanceMovie(bool pauseMenuShowing) =>
        Bindings.IMenu.CanAdvanceMovie(Handle, pauseMenuShowing);

    /// <summary><c>RE::IMenu::CanHandleWhenDisabled(const RE::ButtonEvent*)</c></summary>
    public bool CanHandleWhenDisabled(ButtonEvent? @event) =>
        Bindings.IMenu.CanHandleWhenDisabled(Handle, @event?.Handle ?? 0);

    /// <summary><c>RE::IMenu::DoAdvanceMovie(float)</c></summary>
    public void DoAdvanceMovie(float timeDelta) =>
        Bindings.IMenu.DoAdvanceMovie(Handle, timeDelta);

    /// <summary><c>RE::IMenu::IsMenuDisplayEnabled() const</c></summary>
    public bool IsMenuDisplayEnabled() =>
        Bindings.IMenu.IsMenuDisplayEnabled(Handle);

    /// <summary><c>RE::IMenu::OnAddedToMenuStack()</c></summary>
    public void OnAddedToMenuStack() =>
        Bindings.IMenu.OnAddedToMenuStack(Handle);

    /// <summary><c>RE::IMenu::OnButtonEvent(const RE::ButtonEvent*)</c></summary>
    public void OnButtonEvent(ButtonEvent? @event) =>
        Bindings.IMenu.OnButtonEvent(Handle, @event?.Handle ?? 0);

    /// <summary><c>RE::IMenu::OnButtonEventRelease(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool OnButtonEventRelease(DetailBSFixedStringOfCharAndFalse eventName)
    {
        ArgumentNullException.ThrowIfNull(eventName);

        return Bindings.IMenu.OnButtonEventRelease(Handle, eventName.Handle);
    }

    /// <summary><c>RE::IMenu::OnMenuDisplayStateChanged()</c></summary>
    public void OnMenuDisplayStateChanged() =>
        Bindings.IMenu.OnMenuDisplayStateChanged(Handle);

    /// <summary><c>RE::IMenu::OnMenuStackChanged(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, bool)</c></summary>
    public void OnMenuStackChanged(DetailBSFixedStringOfCharAndFalse topMenuName, bool passesTopMenuTest)
    {
        ArgumentNullException.ThrowIfNull(topMenuName);

        Bindings.IMenu.OnMenuStackChanged(Handle, topMenuName.Handle, passesTopMenuTest);
    }

    /// <summary><c>RE::IMenu::OnRemovedFromMenuStack()</c></summary>
    public void OnRemovedFromMenuStack() =>
        Bindings.IMenu.OnRemovedFromMenuStack(Handle);

    /// <summary><c>RE::IMenu::OnSetSafeRect()</c></summary>
    public void OnSetSafeRect() =>
        Bindings.IMenu.OnSetSafeRect(Handle);

    /// <summary><c>RE::IMenu::OnStack() const</c></summary>
    public bool OnStack() =>
        Bindings.IMenu.OnStack(Handle);

    /// <summary><c>RE::IMenu::PassesRenderConditionText(RE::MENU_RENDER_CONTEXT, const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool PassesRenderConditionText(int reason, DetailBSFixedStringOfCharAndFalse customRendererName)
    {
        ArgumentNullException.ThrowIfNull(customRendererName);

        return Bindings.IMenu.PassesRenderConditionText(Handle, reason, customRendererName.Handle);
    }

    /// <summary><c>RE::IMenu::PostDisplay()</c></summary>
    public void PostDisplay() =>
        Bindings.IMenu.PostDisplay(Handle);

    /// <summary><c>RE::IMenu::PreDisplay()</c></summary>
    public void PreDisplay() =>
        Bindings.IMenu.PreDisplay(Handle);

    /// <summary><c>RE::IMenu::ProcessMessage(RE::UIMessage&amp;)</c></summary>
    public int ProcessMessage(UIMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return Bindings.IMenu.ProcessMessage(Handle, message.Handle);
    }

    /// <summary><c>RE::IMenu::ProcessScaleformEvent(Scaleform::GFx::Movie *, const RE::IUIMessageData*)</c></summary>
    public int ProcessScaleformEvent(nint movie, IUIMessageData? data) =>
        Bindings.IMenu.ProcessScaleformEvent(Handle, movie, data?.Handle ?? 0);

    /// <summary><c>RE::IMenu::RefreshPlatform()</c></summary>
    public void RefreshPlatform() =>
        Bindings.IMenu.RefreshPlatform(Handle);

    /// <summary><c>RE::IMenu::RendersUnderPauseMenu() const</c></summary>
    public bool RendersUnderPauseMenu() =>
        Bindings.IMenu.RendersUnderPauseMenu(Handle);

    /// <summary><c>RE::IMenu::SetIsTopButtonBar(bool)</c></summary>
    public void SetIsTopButtonBar(bool isTopButtonBar) =>
        Bindings.IMenu.SetIsTopButtonBar(Handle, isTopButtonBar);

    /// <summary><c>RE::IMenu::SetMenuCodeObject(Scaleform::GFx::Movie &amp;, std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public void SetMenuCodeObject(nint movie, nint menuObjPath) =>
        Bindings.IMenu.SetMenuCodeObject(Handle, movie, menuObjPath);

    /// <summary><c>RE::IMenu::SetViewportRect(const RE::NiRect&lt;float&gt; &amp;)</c></summary>
    public void SetViewportRect(NiRectOfFloat viewportRect)
    {
        ArgumentNullException.ThrowIfNull(viewportRect);

        Bindings.IMenu.SetViewportRect(Handle, viewportRect.Handle);
    }

    /// <summary><c>RE::IMenu::ShouldHandleEvent(const RE::InputEvent*)</c></summary>
    public bool ShouldHandleEvent(InputEvent? @event) =>
        Bindings.IMenu.ShouldHandleEvent(Handle, @event?.Handle ?? 0);

    /// <summary><c>RE::IMenu::TransferCachedShaderFXQuadsForRenderer(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void TransferCachedShaderFXQuadsForRenderer(DetailBSFixedStringOfCharAndFalse rendererName)
    {
        ArgumentNullException.ThrowIfNull(rendererName);

        Bindings.IMenu.TransferCachedShaderFXQuadsForRenderer(Handle, rendererName.Handle);
    }

    /// <summary><c>RE::IMenu::UpdateFlag(RE::UI_MENU_FLAGS, bool)</c></summary>
    public void UpdateFlag(int flag, bool set) =>
        Bindings.IMenu.UpdateFlag(Handle, flag, set);

    /// <summary><c>RE::IMenu::UsesCursor() const</c></summary>
    public bool UsesCursor() =>
        Bindings.IMenu.UsesCursor(Handle);
}
