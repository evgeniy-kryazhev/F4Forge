namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::Archive2::AsyncReaderStream</c>.</summary>
public sealed class BSResourceArchive2AsyncReaderStream : CommonLibObject
{
    internal BSResourceArchive2AsyncReaderStream(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceArchive2AsyncReaderStream? FromHandle(nint address) => address == 0 ? null : new BSResourceArchive2AsyncReaderStream(address);

    /// <summary><c>RE::BSResource::Archive2::AsyncReaderStream::AsyncReaderStream()</c></summary>
    public static OwnedValue<BSResourceArchive2AsyncReaderStream> Create()
    {
        var result = Bindings.BSResourceArchive2AsyncReaderStream.Create();
        return OwnedValue<BSResourceArchive2AsyncReaderStream>.Create(result, static address => new BSResourceArchive2AsyncReaderStream(address));
    }

    /// <summary><c>RE::BSResource::Archive2::AsyncReaderStream::DoClone(RE::BSTSmartPointer&lt;RE::BSResource::AsyncStream, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public void DoClone(nint result) =>
        Bindings.BSResourceArchive2AsyncReaderStream.DoClone(Handle, result);

    /// <summary><c>RE::BSResource::Archive2::AsyncReaderStream::DoClose()</c></summary>
    public void DoClose() =>
        Bindings.BSResourceArchive2AsyncReaderStream.DoClose(Handle);

    /// <summary><c>RE::BSResource::Archive2::AsyncReaderStream::DoOpen()</c></summary>
    public uint DoOpen() =>
        Bindings.BSResourceArchive2AsyncReaderStream.DoOpen(Handle);

    /// <summary><c>RE::BSResource::Archive2::AsyncReaderStream::DoStartPacketAlignedBufferedRead(RE::BSResource::AsyncStream::PacketAlignedBuffer *, unsigned long long, unsigned long long) const</c></summary>
    public uint DoStartPacketAlignedBufferedRead(nint buffer, ulong bytes, ulong offset) =>
        Bindings.BSResourceArchive2AsyncReaderStream.DoStartPacketAlignedBufferedRead(Handle, buffer, bytes, offset);

    /// <summary><c>RE::BSResource::Archive2::AsyncReaderStream::DoStartRead(void *, unsigned long long, unsigned long long) const</c></summary>
    public uint DoStartRead(nint buffer, ulong bytes, ulong offset) =>
        Bindings.BSResourceArchive2AsyncReaderStream.DoStartRead(Handle, buffer, bytes, offset);

    /// <summary><c>RE::BSResource::Archive2::AsyncReaderStream::DoStartWrite(const void *, unsigned long long, unsigned long long) const</c></summary>
    public uint DoStartWrite(nint arg0, ulong arg1, ulong arg2) =>
        Bindings.BSResourceArchive2AsyncReaderStream.DoStartWrite(Handle, arg0, arg1, arg2);

    /// <summary><c>RE::BSResource::Archive2::AsyncReaderStream::DoTruncate(unsigned long long) const</c></summary>
    public uint DoTruncate(ulong arg0) =>
        Bindings.BSResourceArchive2AsyncReaderStream.DoTruncate(Handle, arg0);

    /// <summary><c>RE::BSResource::Archive2::AsyncReaderStream::DoWait(unsigned long long &amp;, bool)</c></summary>
    public unsafe uint DoWait(ref ulong transferred, bool block)
    {
        fixed (ulong* transferredPointer = &transferred)
        {
            return Bindings.BSResourceArchive2AsyncReaderStream.DoWait(Handle, (nint)transferredPointer, block);
        }
    }
}
