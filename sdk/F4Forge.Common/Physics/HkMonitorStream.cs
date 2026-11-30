namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkMonitorStream</c>.</summary>
public sealed class HkMonitorStream : CommonLibObject
{
    internal HkMonitorStream(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkMonitorStream? FromHandle(nint address) => address == 0 ? null : new HkMonitorStream(address);

    /// <summary><c>RE::hkMonitorStream::Clear()</c></summary>
    public void Clear() =>
        Bindings.HkMonitorStream.Clear(Handle);

    /// <summary><c>RE::hkMonitorStream::GetSingleton()</c></summary>
    public static HkMonitorStream? GetSingleton()
    {
        var result = Bindings.HkMonitorStream.GetSingleton();
        return HkMonitorStream.FromHandle(result);
    }

    /// <summary><c>RE::hkMonitorStream::Reset()</c></summary>
    public void Reset() =>
        Bindings.HkMonitorStream.Reset(Handle);

    /// <summary><c>RE::hkMonitorStream::Resize(int)</c></summary>
    public void Resize(int newSize) =>
        Bindings.HkMonitorStream.Resize(Handle, newSize);
}
