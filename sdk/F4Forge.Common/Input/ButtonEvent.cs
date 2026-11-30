namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Runtime;

/// <summary>Typed view of <c>RE::ButtonEvent</c>.</summary>
public sealed class ButtonEvent : CommonLibObject
{
    internal ButtonEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ButtonEvent? FromHandle(nint address) => address == 0 ? null : new ButtonEvent(address);

    /// <summary>Views the same native address as its primary IDEvent base subobject.</summary>
    public IDEvent AsIDEvent() => ShareLifetime(new IDEvent(Handle));

    /// <summary>Views the same native address as its primary InputEvent base subobject.</summary>
    public InputEvent AsInputEvent() => ShareLifetime(new InputEvent(Handle));

    /// <summary><c>RE::ButtonEvent::GetBSButtonCode() const</c></summary>
    public int GetBSButtonCode() =>
        Bindings.ButtonEvent.GetBSButtonCode(Handle);

    /// <summary><c>RE::ButtonEvent::QAnalogValue() const</c></summary>
    public float QAnalogValue() =>
        Bindings.ButtonEvent.QAnalogValue(Handle);

    /// <summary><c>RE::ButtonEvent::QHeldDown() const</c></summary>
    public bool QHeldDown() =>
        Bindings.ButtonEvent.QHeldDownOverload66e01d0be9eeae04(Handle);

    /// <summary><c>RE::ButtonEvent::QHeldDown(float) const</c></summary>
    public bool QHeldDown(float heldDownSecs) =>
        Bindings.ButtonEvent.QHeldDownOverload943a51e2d0c498e2(Handle, heldDownSecs);

    /// <summary><c>RE::ButtonEvent::QHeldDownSecs() const</c></summary>
    public float QHeldDownSecs() =>
        Bindings.ButtonEvent.QHeldDownSecs(Handle);

    /// <summary><c>RE::ButtonEvent::QJustPressed() const</c></summary>
    public bool QJustPressed() =>
        Bindings.ButtonEvent.QJustPressed(Handle);

    /// <summary><c>RE::ButtonEvent::QPressed() const</c></summary>
    public bool QPressed() =>
        Bindings.ButtonEvent.QPressed(Handle);

    /// <summary><c>RE::ButtonEvent::QReleased() const</c></summary>
    public bool QReleased() =>
        Bindings.ButtonEvent.QReleasedOverloadc655b5773cdc48c0(Handle);

    /// <summary><c>RE::ButtonEvent::QReleased(float) const</c></summary>
    public bool QReleased(float heldDownSecs) =>
        Bindings.ButtonEvent.QReleasedOverloade2c859ec3a5b4106(Handle, heldDownSecs);
}
