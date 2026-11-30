namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::MenuControls</c>.</summary>
public sealed class MenuControls : CommonLibObject
{
    internal MenuControls(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MenuControls? FromHandle(nint address) => address == 0 ? null : new MenuControls(address);

    /// <summary>Views the same native address as its primary BSInputEventReceiver base subobject.</summary>
    public BSInputEventReceiver AsBSInputEventReceiver() => ShareLifetime(new BSInputEventReceiver(Handle));

    /// <summary><c>RE::MenuControls::ForcePauseGame() const</c></summary>
    public void ForcePauseGame() =>
        Bindings.MenuControls.ForcePauseGame(Handle);

    /// <summary><c>RE::MenuControls::ForceResumeGame() const</c></summary>
    public void ForceResumeGame() =>
        Bindings.MenuControls.ForceResumeGame(Handle);

    /// <summary><c>RE::MenuControls::GetSingleton()</c></summary>
    public static MenuControls? GetSingleton()
    {
        var result = Bindings.MenuControls.GetSingleton();
        return MenuControls.FromHandle(result);
    }

    /// <summary><c>RE::MenuControls::QueueScreenshot() const</c></summary>
    public bool QueueScreenshot() =>
        Bindings.MenuControls.QueueScreenshot(Handle);

    /// <summary><c>RE::MenuControls::RegisterHandler(RE::BSInputEventUser*)</c></summary>
    public void RegisterHandler(BSInputEventUser? handler) =>
        Bindings.MenuControls.RegisterHandler(Handle, handler?.Handle ?? 0);

    /// <summary><c>RE::MenuControls::UnregisterHandler(RE::BSInputEventUser*)</c></summary>
    public void UnregisterHandler(BSInputEventUser? handler) =>
        Bindings.MenuControls.UnregisterHandler(Handle, handler?.Handle ?? 0);
}
