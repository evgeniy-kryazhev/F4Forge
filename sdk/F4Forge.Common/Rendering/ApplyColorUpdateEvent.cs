namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ApplyColorUpdateEvent</c>.</summary>
public sealed class ApplyColorUpdateEvent : CommonLibObject
{
    internal ApplyColorUpdateEvent(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ApplyColorUpdateEvent? FromHandle(nint address) => address == 0 ? null : new ApplyColorUpdateEvent(address);

    /// <summary><c>RE::ApplyColorUpdateEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.ApplyColorUpdateEvent.GetEventSource();
}
