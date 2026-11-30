namespace F4Forge.Runtime;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Input;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::IDEvent</c>.</summary>
public sealed class IDEvent : CommonLibObject
{
    internal IDEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IDEvent? FromHandle(nint address) => address == 0 ? null : new IDEvent(address);

    /// <summary>Views the same native address as its primary InputEvent base subobject.</summary>
    public InputEvent AsInputEvent() => ShareLifetime(new InputEvent(Handle));

    /// <summary><c>RE::IDEvent::HasIDCode() const</c></summary>
    public bool HasIDCode() =>
        Bindings.IDEvent.HasIDCode(Handle);

    /// <summary><c>RE::IDEvent::QDisabled() const</c></summary>
    public bool QDisabled() =>
        Bindings.IDEvent.QDisabled(Handle);

    /// <summary><c>RE::IDEvent::QIDCode() const</c></summary>
    public uint QIDCode() =>
        Bindings.IDEvent.QIDCode(Handle);

    /// <summary><c>RE::IDEvent::QRawUserEvent() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse QRawUserEvent()
    {
        var result = Bindings.IDEvent.QRawUserEvent(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::IDEvent::QUserEvent() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse QUserEvent()
    {
        var result = Bindings.IDEvent.QUserEvent(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }
}
