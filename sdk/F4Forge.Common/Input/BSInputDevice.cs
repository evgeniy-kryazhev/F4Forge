namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSInputDevice</c>.</summary>
public sealed class BSInputDevice : CommonLibObject
{
    internal BSInputDevice(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSInputDevice? FromHandle(nint address) => address == 0 ? null : new BSInputDevice(address);

    /// <summary><c>RE::BSInputDevice::ClearInputState()</c></summary>
    public void ClearInputState() =>
        Bindings.BSInputDevice.ClearInputState(Handle);

    /// <summary><c>RE::BSInputDevice::Initialize()</c></summary>
    public void Initialize() =>
        Bindings.BSInputDevice.Initialize(Handle);

    /// <summary><c>RE::BSInputDevice::IsConnected() const</c></summary>
    public bool IsConnected() =>
        Bindings.BSInputDevice.IsConnected(Handle);

    /// <summary><c>RE::BSInputDevice::Poll(float)</c></summary>
    public void Poll(float pollDelta) =>
        Bindings.BSInputDevice.Poll(Handle, pollDelta);

    /// <summary><c>RE::BSInputDevice::Shutdown()</c></summary>
    public void Shutdown() =>
        Bindings.BSInputDevice.Shutdown(Handle);
}
