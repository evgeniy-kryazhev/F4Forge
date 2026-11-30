namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::MonitorAPO</c>.</summary>
public sealed class MonitorAPO : CommonLibObject
{
    internal MonitorAPO(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MonitorAPO? FromHandle(nint address) => address == 0 ? null : new MonitorAPO(address);

    /// <summary><c>RE::MonitorAPO::LockForProcess(unsigned int, const REX::W32::XAPO_LOCKFORPROCESS_BUFFER_PARAMETERS *, unsigned int, const REX::W32::XAPO_LOCKFORPROCESS_BUFFER_PARAMETERS *)</c></summary>
    public int LockForProcess(
        uint inputLockedParameterCount,
        nint inputLockedParameters,
        uint outputLockedParameterCount,
        nint outputLockedParameters) =>
        Bindings.MonitorAPO.LockForProcess(
            Handle,
            inputLockedParameterCount,
            inputLockedParameters,
            outputLockedParameterCount,
            outputLockedParameters);

    /// <summary><c>RE::MonitorAPO::Process(unsigned int, const REX::W32::XAPO_PROCESS_BUFFER_PARAMETERS *, unsigned int, REX::W32::XAPO_PROCESS_BUFFER_PARAMETERS *, int)</c></summary>
    public void Process(
        uint inputProcessParameterCount,
        nint InputProcessParameters,
        uint outputProcessParameterCount,
        nint outputProcessParameters,
        int isEnabled) =>
        Bindings.MonitorAPO.Process(
            Handle,
            inputProcessParameterCount,
            InputProcessParameters,
            outputProcessParameterCount,
            outputProcessParameters,
            isEnabled);

    /// <summary><c>RE::MonitorAPO::Reset()</c></summary>
    public void Reset() =>
        Bindings.MonitorAPO.Reset(Handle);
}
