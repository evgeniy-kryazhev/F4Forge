namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::AsyncStream</c>.</summary>
public sealed class BSResourceAsyncStream : CommonLibObject
{
    internal BSResourceAsyncStream(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceAsyncStream? FromHandle(nint address) => address == 0 ? null : new BSResourceAsyncStream(address);

    /// <summary><c>RE::BSResource::AsyncStream::DoClone(RE::BSTSmartPointer&lt;RE::BSResource::AsyncStream, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public void DoClone(nint result) =>
        Bindings.BSResourceAsyncStream.DoClone(Handle, result);

    /// <summary><c>RE::BSResource::AsyncStream::DoPrefetchAt(unsigned long long, unsigned long long, unsigned int) const</c></summary>
    public uint DoPrefetchAt(ulong bytes, ulong pos, uint priority) =>
        Bindings.BSResourceAsyncStream.DoPrefetchAt(Handle, bytes, pos, priority);

    /// <summary><c>RE::BSResource::AsyncStream::DoStartPacketAlignedBufferedRead(RE::BSResource::AsyncStream::PacketAlignedBuffer *, unsigned long long, unsigned long long) const</c></summary>
    public uint DoStartPacketAlignedBufferedRead(nint buffer, ulong bytes, ulong offset) =>
        Bindings.BSResourceAsyncStream.DoStartPacketAlignedBufferedRead(Handle, buffer, bytes, offset);

    /// <summary><c>RE::BSResource::AsyncStream::DoStartRead(void *, unsigned long long, unsigned long long) const</c></summary>
    public uint DoStartRead(nint buffer, ulong bytes, ulong offset) =>
        Bindings.BSResourceAsyncStream.DoStartRead(Handle, buffer, bytes, offset);

    /// <summary><c>RE::BSResource::AsyncStream::DoStartWrite(const void *, unsigned long long, unsigned long long) const</c></summary>
    public uint DoStartWrite(nint buffer, ulong bytes, ulong offset) =>
        Bindings.BSResourceAsyncStream.DoStartWrite(Handle, buffer, bytes, offset);

    /// <summary><c>RE::BSResource::AsyncStream::DoTruncate(unsigned long long) const</c></summary>
    public uint DoTruncate(ulong bytes) =>
        Bindings.BSResourceAsyncStream.DoTruncate(Handle, bytes);

    /// <summary><c>RE::BSResource::AsyncStream::DoWait(unsigned long long &amp;, bool)</c></summary>
    public unsafe uint DoWait(ref ulong transferred, bool block)
    {
        fixed (ulong* transferredPointer = &transferred)
        {
            return Bindings.BSResourceAsyncStream.DoWait(Handle, (nint)transferredPointer, block);
        }
    }
}
