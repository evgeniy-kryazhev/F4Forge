namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::InputEvent</c>.</summary>
public sealed class InputEvent : CommonLibObject
{
    internal InputEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static InputEvent? FromHandle(nint address) => address == 0 ? null : new InputEvent(address);

    /// <summary><c>RE::InputEvent::HasIDCode() const</c></summary>
    public bool HasIDCode() =>
        Bindings.InputEvent.HasIDCode(Handle);

    /// <summary><c>RE::InputEvent::QUserEvent() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse QUserEvent()
    {
        var result = Bindings.InputEvent.QUserEvent(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }
}
