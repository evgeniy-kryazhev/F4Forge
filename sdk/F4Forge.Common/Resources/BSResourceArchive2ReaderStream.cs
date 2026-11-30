namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSResource::Archive2::ReaderStream</c>.</summary>
public sealed class BSResourceArchive2ReaderStream : CommonLibObject
{
    internal BSResourceArchive2ReaderStream(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceArchive2ReaderStream? FromHandle(nint address) => address == 0 ? null : new BSResourceArchive2ReaderStream(address);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::CtxInFullRead() const</c></summary>
    public bool CtxInFullRead() =>
        Bindings.BSResourceArchive2ReaderStream.CtxInFullRead(Handle);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::CtxInScrapHeap() const</c></summary>
    public bool CtxInScrapHeap() =>
        Bindings.BSResourceArchive2ReaderStream.CtxInScrapHeap(Handle);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::CtxMultiplexed() const</c></summary>
    public bool CtxMultiplexed() =>
        Bindings.BSResourceArchive2ReaderStream.CtxMultiplexed(Handle);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::DoClone(RE::BSTSmartPointer&lt;RE::BSResource::Stream, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public void DoClone(nint result) =>
        Bindings.BSResourceArchive2ReaderStream.DoClone(Handle, result);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::DoClose()</c></summary>
    public void DoClose() =>
        Bindings.BSResourceArchive2ReaderStream.DoClose(Handle);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::DoCreateAsync(RE::BSTSmartPointer&lt;RE::BSResource::AsyncStream, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public uint DoCreateAsync(nint result) =>
        Bindings.BSResourceArchive2ReaderStream.DoCreateAsync(Handle, result);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::DoGetIsFromArchive() const</c></summary>
    public bool DoGetIsFromArchive() =>
        Bindings.BSResourceArchive2ReaderStream.DoGetIsFromArchive(Handle);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::DoGetKey() const</c></summary>
    public ulong DoGetKey() =>
        Bindings.BSResourceArchive2ReaderStream.DoGetKey(Handle);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::DoGetName(RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool DoGetName(DetailBSFixedStringOfCharAndFalse result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return Bindings.BSResourceArchive2ReaderStream.DoGetName(Handle, result.Handle);
    }

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::DoOpen()</c></summary>
    public uint DoOpen() =>
        Bindings.BSResourceArchive2ReaderStream.DoOpen(Handle);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::DoPrefetchAll(unsigned int) const</c></summary>
    public uint DoPrefetchAll(uint priority) =>
        Bindings.BSResourceArchive2ReaderStream.DoPrefetchAll(Handle, priority);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::DoRead(void *, unsigned long long, unsigned long long &amp;) const</c></summary>
    public unsafe uint DoRead(nint buffer, ulong bytes, ref ulong read)
    {
        fixed (ulong* readPointer = &read)
        {
            return Bindings.BSResourceArchive2ReaderStream.DoRead(Handle, buffer, bytes, (nint)readPointer);
        }
    }

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::DoSeek(long long, RE::BSResource::SeekMode, unsigned long long &amp;) const</c></summary>
    public unsafe uint DoSeek(long offset, int whence, ref ulong pos)
    {
        fixed (ulong* posPointer = &pos)
        {
            return Bindings.BSResourceArchive2ReaderStream.DoSeek(Handle, offset, whence, (nint)posPointer);
        }
    }

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::DoWrite(const void *, unsigned long long, unsigned long long &amp;) const</c></summary>
    public unsafe uint DoWrite(nint arg0, ulong arg1, ref ulong write)
    {
        fixed (ulong* writePointer = &write)
        {
            return Bindings.BSResourceArchive2ReaderStream.DoWrite(Handle, arg0, arg1, (nint)writePointer);
        }
    }

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::HasEmbeddedName() const</c></summary>
    public bool HasEmbeddedName() =>
        Bindings.BSResourceArchive2ReaderStream.HasEmbeddedName(Handle);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::IsCompressed() const</c></summary>
    public bool IsCompressed() =>
        Bindings.BSResourceArchive2ReaderStream.IsCompressed(Handle);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::IsCompressedPlatform() const</c></summary>
    public bool IsCompressedPlatform() =>
        Bindings.BSResourceArchive2ReaderStream.IsCompressedPlatform(Handle);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::IsCompressedStandard() const</c></summary>
    public bool IsCompressedStandard() =>
        Bindings.BSResourceArchive2ReaderStream.IsCompressedStandard(Handle);

    /// <summary><c>RE::BSResource::Archive2::ReaderStream::ReaderStream()</c></summary>
    public static OwnedValue<BSResourceArchive2ReaderStream> Create()
    {
        var result = Bindings.BSResourceArchive2ReaderStream.Create();
        return OwnedValue<BSResourceArchive2ReaderStream>.Create(result, static address => new BSResourceArchive2ReaderStream(address));
    }
}
