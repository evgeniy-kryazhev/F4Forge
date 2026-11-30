namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSAudioMonitor::Request</c>.</summary>
public sealed class BSAudioMonitorRequest : CommonLibObject
{
    internal BSAudioMonitorRequest(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSAudioMonitorRequest? FromHandle(nint address) => address == 0 ? null : new BSAudioMonitorRequest(address);

    /// <summary><c>RE::BSAudioMonitor::Request::GetID() const</c></summary>
    public ushort GetID() =>
        Bindings.BSAudioMonitorRequest.GetID(Handle);

    /// <summary><c>RE::BSAudioMonitor::Request::GetSendLevel() const</c></summary>
    public float GetSendLevel() =>
        Bindings.BSAudioMonitorRequest.GetSendLevel(Handle);

    /// <summary><c>RE::BSAudioMonitor::Request::Request(unsigned short, float)</c></summary>
    public static OwnedValue<BSAudioMonitorRequest> Create(ushort monitorID, float sendLevel)
    {
        var result = Bindings.BSAudioMonitorRequest.CreateOverloade2d42f020c75790f(monitorID, sendLevel);
        return OwnedValue<BSAudioMonitorRequest>.Create(result, static address => new BSAudioMonitorRequest(address));
    }
}
