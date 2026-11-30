namespace F4Forge.Scaleform.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::KeyboardState::IListener</c>.</summary>
public sealed class GFxKeyboardStateIListener : CommonLibObject
{
    internal GFxKeyboardStateIListener(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxKeyboardStateIListener? FromHandle(nint address) => address == 0 ? null : new GFxKeyboardStateIListener(address);

    /// <summary><c>Scaleform::GFx::KeyboardState::IListener::OnKeyDown(Scaleform::GFx::InteractiveObject *, const Scaleform::GFx::EventId &amp;, int)</c></summary>
    public void OnKeyDown(nint movie, nint eventID, int keyMask) =>
        Bindings.Scaleform.GFxKeyboardStateIListener.OnKeyDown(Handle, movie, eventID, keyMask);

    /// <summary><c>Scaleform::GFx::KeyboardState::IListener::OnKeyUp(Scaleform::GFx::InteractiveObject *, const Scaleform::GFx::EventId &amp;, int)</c></summary>
    public void OnKeyUp(nint movie, nint eventID, int keyMask) =>
        Bindings.Scaleform.GFxKeyboardStateIListener.OnKeyUp(Handle, movie, eventID, keyMask);

    /// <summary><c>Scaleform::GFx::KeyboardState::IListener::Update(const Scaleform::GFx::EventId &amp;)</c></summary>
    public void Update(nint eventID) =>
        Bindings.Scaleform.GFxKeyboardStateIListener.Update(Handle, eventID);
}
