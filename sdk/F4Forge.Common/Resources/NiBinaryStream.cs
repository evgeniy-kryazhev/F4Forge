namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiBinaryStream</c>.</summary>
public sealed class NiBinaryStream : CommonLibObject
{
    internal NiBinaryStream(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiBinaryStream? FromHandle(nint address) => address == 0 ? null : new NiBinaryStream(address);

    /// <summary><c>RE::NiBinaryStream::DoRead(void *, unsigned long long)</c></summary>
    public ulong DoRead(nint buffer, ulong bytes) =>
        Bindings.NiBinaryStream.DoRead(Handle, buffer, bytes);

    /// <summary><c>RE::NiBinaryStream::DoWrite(const void *, unsigned long long)</c></summary>
    public ulong DoWrite(nint buffer, ulong bytes) =>
        Bindings.NiBinaryStream.DoWrite(Handle, buffer, bytes);

    /// <summary><c>RE::NiBinaryStream::GetBufferInfo(RE::NiBinaryStream::BufferInfo &amp;)</c></summary>
    public void GetBufferInfo(nint info) =>
        Bindings.NiBinaryStream.GetBufferInfo(Handle, info);

    /// <summary><c>RE::NiBinaryStream::GetPosition() const</c></summary>
    public ulong GetPosition() =>
        Bindings.NiBinaryStream.GetPosition(Handle);

    /// <summary><c>RE::NiBinaryStream::Seek(long long)</c></summary>
    public void Seek(long numBytes) =>
        Bindings.NiBinaryStream.Seek(Handle, numBytes);

    /// <summary><c>RE::NiBinaryStream::binary_read(void *, unsigned long long)</c></summary>
    public ulong BinaryRead(nint buffer, ulong totalBytes) =>
        Bindings.NiBinaryStream.BinaryRead(Handle, buffer, totalBytes);

    /// <summary><c>RE::NiBinaryStream::binary_write(const void *, unsigned long long)</c></summary>
    public ulong BinaryWrite(nint buffer, ulong totalBytes) =>
        Bindings.NiBinaryStream.BinaryWrite(Handle, buffer, totalBytes);

    /// <summary><c>RE::NiBinaryStream::operator bool() const</c></summary>
    public bool Convert() =>
        Bindings.NiBinaryStream.Convert(Handle);
}
