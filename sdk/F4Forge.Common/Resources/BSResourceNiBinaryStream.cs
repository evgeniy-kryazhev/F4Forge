namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResourceNiBinaryStream</c>.</summary>
public sealed class BSResourceNiBinaryStream : CommonLibObject
{
    internal BSResourceNiBinaryStream(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceNiBinaryStream? FromHandle(nint address) => address == 0 ? null : new BSResourceNiBinaryStream(address);

    /// <summary><c>RE::BSResourceNiBinaryStream::BinaryStreamWithRescan(const char *)</c></summary>
    public static BSResourceNiBinaryStream? BinaryStreamWithRescan(nint fileName)
    {
        var result = Bindings.BSResourceNiBinaryStream.BinaryStreamWithRescan(fileName);
        return BSResourceNiBinaryStream.FromHandle(result);
    }

    /// <summary><c>RE::BSResourceNiBinaryStream::DoRead(void *, unsigned long long)</c></summary>
    public ulong DoRead(nint buf, ulong bytes) =>
        Bindings.BSResourceNiBinaryStream.DoRead(Handle, buf, bytes);

    /// <summary><c>RE::BSResourceNiBinaryStream::DoWrite(const void *, unsigned long long)</c></summary>
    public ulong DoWrite(nint buf, ulong bytes) =>
        Bindings.BSResourceNiBinaryStream.DoWrite(Handle, buf, bytes);

    /// <summary><c>RE::BSResourceNiBinaryStream::GetBufferInfo(RE::NiBinaryStream::BufferInfo &amp;)</c></summary>
    public void GetBufferInfo(nint buf) =>
        Bindings.BSResourceNiBinaryStream.GetBufferInfo(Handle, buf);

    /// <summary><c>RE::BSResourceNiBinaryStream::GetPosition() const</c></summary>
    public ulong GetPosition() =>
        Bindings.BSResourceNiBinaryStream.GetPosition(Handle);

    /// <summary><c>RE::BSResourceNiBinaryStream::Seek(long long)</c></summary>
    public void Seek(long numBytes) =>
        Bindings.BSResourceNiBinaryStream.Seek(Handle, numBytes);

    /// <summary><c>RE::BSResourceNiBinaryStream::operator bool() const</c></summary>
    public bool Convert() =>
        Bindings.BSResourceNiBinaryStream.Convert(Handle);
}
