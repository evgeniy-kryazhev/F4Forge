namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSAudioMonitor::Receiver</c>.</summary>
public sealed class BSAudioMonitorReceiver : CommonLibObject
{
    internal BSAudioMonitorReceiver(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSAudioMonitorReceiver? FromHandle(nint address) => address == 0 ? null : new BSAudioMonitorReceiver(address);

    /// <summary><c>RE::BSAudioMonitor::Receiver::GetAmplitude() const</c></summary>
    public float GetAmplitude() =>
        Bindings.BSAudioMonitorReceiver.GetAmplitude(Handle);

    /// <summary><c>RE::BSAudioMonitor::Receiver::Receiver(const float &amp;)</c></summary>
    public unsafe static OwnedValue<BSAudioMonitorReceiver> Create(in float amplitude)
    {
        fixed (float* amplitudePointer = &amplitude)
        {
            var result = Bindings.BSAudioMonitorReceiver.CreateOverload93fbe2112da4960b((nint)amplitudePointer);
            return OwnedValue<BSAudioMonitorReceiver>.Create(result, static address => new BSAudioMonitorReceiver(address));
        }
    }

    /// <summary><c>RE::BSAudioMonitor::Receiver::Receiver(const float *)</c></summary>
    public static OwnedValue<BSAudioMonitorReceiver> Create(nint amplitude)
    {
        var result = Bindings.BSAudioMonitorReceiver.CreateOverload9424ea112dc7a8b7(amplitude);
        return OwnedValue<BSAudioMonitorReceiver>.Create(result, static address => new BSAudioMonitorReceiver(address));
    }
}
