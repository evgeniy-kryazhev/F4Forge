namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Geometry;
using F4Forge.Input;
using F4Forge.Strings;
using F4Forge.UI;
using F4Forge.World;

/// <summary>Typed view of <c>RE::PipboyManager</c>.</summary>
public sealed class PipboyManager : CommonLibObject
{
    internal PipboyManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyManager? FromHandle(nint address) => address == 0 ? null : new PipboyManager(address);

    /// <summary><c>RE::PipboyManager::AddMenuToPipboy(RE::IMenu&amp;, const RE::NiRect&lt;float&gt; &amp;, const RE::NiRect&lt;float&gt; &amp;)</c></summary>
    public void AddMenuToPipboy(IMenu menu, NiRectOfFloat standVP, NiRectOfFloat powerVP)
    {
        ArgumentNullException.ThrowIfNull(menu);
        ArgumentNullException.ThrowIfNull(standVP);
        ArgumentNullException.ThrowIfNull(powerVP);

        Bindings.PipboyManager.AddMenuToPipboy(Handle, menu.Handle, standVP.Handle, powerVP.Handle);
    }

    /// <summary><c>RE::PipboyManager::ClosedownPipboy()</c></summary>
    public void ClosedownPipboy() =>
        Bindings.PipboyManager.ClosedownPipboy(Handle);

    /// <summary><c>RE::PipboyManager::EnablePipboyShader()</c></summary>
    public void EnablePipboyShader() =>
        Bindings.PipboyManager.EnablePipboyShader(Handle);

    /// <summary><c>RE::PipboyManager::GetSingleton()</c></summary>
    public static PipboyManager? GetSingleton()
    {
        var result = Bindings.PipboyManager.GetSingleton();
        return PipboyManager.FromHandle(result);
    }

    /// <summary><c>RE::PipboyManager::InitPipboy()</c></summary>
    public void InitPipboy() =>
        Bindings.PipboyManager.InitPipboy(Handle);

    /// <summary><c>RE::PipboyManager::LowerPipboy(RE::PipboyManager::LOWER_REASON)</c></summary>
    public void LowerPipboy(int reason) =>
        Bindings.PipboyManager.LowerPipboy(Handle, reason);

    /// <summary><c>RE::PipboyManager::OnButtonEvent(const RE::ButtonEvent*)</c></summary>
    public void OnButtonEvent(ButtonEvent? arg0) =>
        Bindings.PipboyManager.OnButtonEvent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::PipboyManager::OnMouseMoveEvent(const RE::MouseMoveEvent*)</c></summary>
    public void OnMouseMoveEvent(nint arg0) =>
        Bindings.PipboyManager.OnMouseMoveEvent(Handle, arg0);

    /// <summary><c>RE::PipboyManager::OnPipboyCloseAnim()</c></summary>
    public void OnPipboyCloseAnim() =>
        Bindings.PipboyManager.OnPipboyCloseAnim(Handle);

    /// <summary><c>RE::PipboyManager::OnPipboyCloseAnimFailed()</c></summary>
    public void OnPipboyCloseAnimFailed() =>
        Bindings.PipboyManager.OnPipboyCloseAnimFailed(Handle);

    /// <summary><c>RE::PipboyManager::OnPipboyClosed()</c></summary>
    public void OnPipboyClosed() =>
        Bindings.PipboyManager.OnPipboyClosed(Handle);

    /// <summary><c>RE::PipboyManager::OnPipboyOpenAnim()</c></summary>
    public void OnPipboyOpenAnim() =>
        Bindings.PipboyManager.OnPipboyOpenAnim(Handle);

    /// <summary><c>RE::PipboyManager::OnPipboyOpenAnimFailed()</c></summary>
    public void OnPipboyOpenAnimFailed() =>
        Bindings.PipboyManager.OnPipboyOpenAnimFailed(Handle);

    /// <summary><c>RE::PipboyManager::OnPipboyOpened()</c></summary>
    public void OnPipboyOpened() =>
        Bindings.PipboyManager.OnPipboyOpened(Handle);

    /// <summary><c>RE::PipboyManager::OnThumbstickEvent(const RE::ThumbstickEvent*)</c></summary>
    public void OnThumbstickEvent(nint arg0) =>
        Bindings.PipboyManager.OnThumbstickEvent(Handle, arg0);

    /// <summary><c>RE::PipboyManager::PlayItemAnimOnClose()</c></summary>
    public void PlayItemAnimOnClose() =>
        Bindings.PipboyManager.PlayItemAnimOnClose(Handle);

    /// <summary><c>RE::PipboyManager::PlayPipboyCloseAnim(bool)</c></summary>
    public void PlayPipboyCloseAnim(bool noAnim) =>
        Bindings.PipboyManager.PlayPipboyCloseAnim(Handle, noAnim);

    /// <summary><c>RE::PipboyManager::PlayPipboyGenericOpenAnim(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, const RE::detail::BSFixedString&lt;char, false&gt; &amp;, bool)</c></summary>
    public void PlayPipboyGenericOpenAnim(
        DetailBSFixedStringOfCharAndFalse menu,
        DetailBSFixedStringOfCharAndFalse anim,
        bool noAnim)
    {
        ArgumentNullException.ThrowIfNull(menu);
        ArgumentNullException.ThrowIfNull(anim);

        Bindings.PipboyManager.PlayPipboyGenericOpenAnim(Handle, menu.Handle, anim.Handle, noAnim);
    }

    /// <summary><c>RE::PipboyManager::PlayPipboyLoadHolotapeAnim(RE::BGSNote*, bool)</c></summary>
    public void PlayPipboyLoadHolotapeAnim(BGSNote? holotape, bool noAnim) =>
        Bindings.PipboyManager.PlayPipboyLoadHolotapeAnim(Handle, holotape?.Handle ?? 0, noAnim);

    /// <summary><c>RE::PipboyManager::PlayPipboyOpenAnim(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void PlayPipboyOpenAnim(DetailBSFixedStringOfCharAndFalse menuName)
    {
        ArgumentNullException.ThrowIfNull(menuName);

        Bindings.PipboyManager.PlayPipboyOpenAnim(Handle, menuName.Handle);
    }

    /// <summary><c>RE::PipboyManager::PlayPipboyOpenTerminalAnim(RE::BGSTerminal*)</c></summary>
    public void PlayPipboyOpenTerminalAnim(BGSTerminal? terminal) =>
        Bindings.PipboyManager.PlayPipboyOpenTerminalAnim(Handle, terminal?.Handle ?? 0);

    /// <summary><c>RE::PipboyManager::ProcessEvent(const RE::BSAnimationGraphEvent&amp;, RE::BSTEventSource&lt;RE::BSAnimationGraphEvent&gt; *)</c></summary>
    public int ProcessEvent(nint @event, nint source) =>
        Bindings.PipboyManager.ProcessEvent(Handle, @event, source);

    /// <summary><c>RE::PipboyManager::ProcessLoweringReason()</c></summary>
    public void ProcessLoweringReason() =>
        Bindings.PipboyManager.ProcessLoweringReason(Handle);

    /// <summary><c>RE::PipboyManager::QPipboyActive()</c></summary>
    public bool QPipboyActive() =>
        Bindings.PipboyManager.QPipboyActive(Handle);

    /// <summary><c>RE::PipboyManager::RaisePipboy()</c></summary>
    public void RaisePipboy() =>
        Bindings.PipboyManager.RaisePipboy(Handle);

    /// <summary><c>RE::PipboyManager::RefreshPipboyRenderSurface()</c></summary>
    public void RefreshPipboyRenderSurface() =>
        Bindings.PipboyManager.RefreshPipboyRenderSurface(Handle);

    /// <summary><c>RE::PipboyManager::ShouldHandleEvent(const RE::InputEvent*)</c></summary>
    public bool ShouldHandleEvent(InputEvent? arg0) =>
        Bindings.PipboyManager.ShouldHandleEvent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::PipboyManager::StartAnimationGraphListening()</c></summary>
    public void StartAnimationGraphListening() =>
        Bindings.PipboyManager.StartAnimationGraphListening(Handle);

    /// <summary><c>RE::PipboyManager::StopAnimationGraphListening()</c></summary>
    public void StopAnimationGraphListening() =>
        Bindings.PipboyManager.StopAnimationGraphListening(Handle);

    /// <summary><c>RE::PipboyManager::UpdateCursorConstraint(bool)</c></summary>
    public void UpdateCursorConstraint(bool enable) =>
        Bindings.PipboyManager.UpdateCursorConstraint(Handle, enable);
}
