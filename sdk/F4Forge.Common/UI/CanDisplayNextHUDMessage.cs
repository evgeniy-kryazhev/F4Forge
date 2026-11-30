namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::CanDisplayNextHUDMessage</c>.</summary>
public sealed class CanDisplayNextHUDMessage : CommonLibObject
{
    internal CanDisplayNextHUDMessage(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static CanDisplayNextHUDMessage? FromHandle(nint address) => address == 0 ? null : new CanDisplayNextHUDMessage(address);

    /// <summary><c>RE::CanDisplayNextHUDMessage::CanDisplayNextHUDMessage(bool)</c></summary>
    public static OwnedValue<CanDisplayNextHUDMessage> Create(bool @value)
    {
        var result = Bindings.CanDisplayNextHUDMessage.CreateOverload7f9dee2877a7f11b(@value);
        return OwnedValue<CanDisplayNextHUDMessage>.Create(result, static address => new CanDisplayNextHUDMessage(address));
    }

    /// <summary><c>RE::CanDisplayNextHUDMessage::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.CanDisplayNextHUDMessage.GetEventSource();
}
