namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSResource::Stream</c>.</summary>
public sealed class BSResourceStream : CommonLibObject
{
    internal BSResourceStream(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceStream? FromHandle(nint address) => address == 0 ? null : new BSResourceStream(address);

    /// <summary><c>RE::BSResource::Stream::CreateAsync(RE::BSTSmartPointer&lt;RE::BSResource::AsyncStream, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public uint CreateAsync(nint streamOut) =>
        Bindings.BSResourceStream.CreateAsync(Handle, streamOut);

    /// <summary><c>RE::BSResource::Stream::CreateOp(RE::BSTSmartPointer&lt;RE::BSResource::ICacheDriveOp, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const char *) const</c></summary>
    public uint CreateOp(nint opOut, nint name) =>
        Bindings.BSResourceStream.CreateOp(Handle, opOut, name);

    /// <summary><c>RE::BSResource::Stream::DoClone(RE::BSTSmartPointer&lt;RE::BSResource::Stream, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public void DoClone(nint result) =>
        Bindings.BSResourceStream.DoClone(Handle, result);

    /// <summary><c>RE::BSResource::Stream::DoCreateAsync(RE::BSTSmartPointer&lt;RE::BSResource::AsyncStream, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public uint DoCreateAsync(nint result) =>
        Bindings.BSResourceStream.DoCreateAsync(Handle, result);

    /// <summary><c>RE::BSResource::Stream::DoCreateOp(RE::BSTSmartPointer&lt;RE::BSResource::ICacheDriveOp, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const char *) const</c></summary>
    public uint DoCreateOp(nint result, nint arg2) =>
        Bindings.BSResourceStream.DoCreateOp(Handle, result, arg2);

    /// <summary><c>RE::BSResource::Stream::DoGetIsFromArchive() const</c></summary>
    public bool DoGetIsFromArchive() =>
        Bindings.BSResourceStream.DoGetIsFromArchive(Handle);

    /// <summary><c>RE::BSResource::Stream::DoGetName(RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool DoGetName(DetailBSFixedStringOfCharAndFalse result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return Bindings.BSResourceStream.DoGetName(Handle, result.Handle);
    }

    /// <summary><c>RE::BSResource::Stream::DoPrefetchAll(unsigned int) const</c></summary>
    public uint DoPrefetchAll(uint priority) =>
        Bindings.BSResourceStream.DoPrefetchAll(Handle, priority);

    /// <summary><c>RE::BSResource::Stream::DoPrefetchAt(unsigned long long, unsigned long long, unsigned int) const</c></summary>
    public uint DoPrefetchAt(ulong bytes, ulong offset, uint priority) =>
        Bindings.BSResourceStream.DoPrefetchAt(Handle, bytes, offset, priority);

    /// <summary><c>RE::BSResource::Stream::DoQTaggedPrioritizedReadSupported() const</c></summary>
    public bool DoQTaggedPrioritizedReadSupported() =>
        Bindings.BSResourceStream.DoQTaggedPrioritizedReadSupported(Handle);

    /// <summary><c>RE::BSResource::Stream::DoRead(void *, unsigned long long, unsigned long long &amp;) const</c></summary>
    public unsafe uint DoRead(nint buffer, ulong bytes, ref ulong read)
    {
        fixed (ulong* readPointer = &read)
        {
            return Bindings.BSResourceStream.DoRead(Handle, buffer, bytes, (nint)readPointer);
        }
    }

    /// <summary><c>RE::BSResource::Stream::DoReadAt(void *, unsigned long long, unsigned long long, unsigned long long &amp;) const</c></summary>
    public unsafe uint DoReadAt(nint buffer, ulong bytes, ulong pos, ref ulong read)
    {
        fixed (ulong* readPointer = &read)
        {
            return Bindings.BSResourceStream.DoReadAt(Handle, buffer, bytes, pos, (nint)readPointer);
        }
    }

    /// <summary><c>RE::BSResource::Stream::DoSeek(long long, RE::BSResource::SeekMode, unsigned long long &amp;) const</c></summary>
    public unsafe uint DoSeek(long offset, int seekMode, ref ulong pos)
    {
        fixed (ulong* posPointer = &pos)
        {
            return Bindings.BSResourceStream.DoSeek(Handle, offset, seekMode, (nint)posPointer);
        }
    }

    /// <summary><c>RE::BSResource::Stream::DoSetEndOfStream()</c></summary>
    public uint DoSetEndOfStream() =>
        Bindings.BSResourceStream.DoSetEndOfStream(Handle);

    /// <summary><c>RE::BSResource::Stream::DoStartTaggedPrioritizedRead(void *, unsigned long long, unsigned long long, unsigned int, volatile unsigned int *, unsigned int &amp;, RE::BSEventFlag*) const</c></summary>
    public unsafe uint DoStartTaggedPrioritizedRead(
        nint buffer,
        ulong bytes,
        ulong offset,
        uint priority,
        nint completionTag,
        ref uint completionTagWaitValue,
        nint eventFlag)
    {
        fixed (uint* completionTagWaitValuePointer = &completionTagWaitValue)
        {
            return Bindings.BSResourceStream.DoStartTaggedPrioritizedRead(
                Handle,
                buffer,
                bytes,
                offset,
                priority,
                completionTag,
                (nint)completionTagWaitValuePointer,
                eventFlag);
        }
    }

    /// <summary><c>RE::BSResource::Stream::DoWaitTags(volatile unsigned int *, unsigned int, RE::BSEventFlag*) const</c></summary>
    public uint DoWaitTags(nint completionTag, uint completionTagWaitValue, nint eventFlag) =>
        Bindings.BSResourceStream.DoWaitTags(Handle, completionTag, completionTagWaitValue, eventFlag);

    /// <summary><c>RE::BSResource::Stream::DoWrite(const void *, unsigned long long, unsigned long long &amp;) const</c></summary>
    public unsafe uint DoWrite(nint buffer, ulong bytes, ref ulong write)
    {
        fixed (ulong* writePointer = &write)
        {
            return Bindings.BSResourceStream.DoWrite(Handle, buffer, bytes, (nint)writePointer);
        }
    }

    /// <summary><c>RE::BSResource::Stream::GetName(RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool GetName(DetailBSFixedStringOfCharAndFalse dst)
    {
        ArgumentNullException.ThrowIfNull(dst);

        return Bindings.BSResourceStream.GetName(Handle, dst.Handle);
    }

    /// <summary><c>RE::BSResource::Stream::Open(bool, bool)</c></summary>
    public uint Open(bool buffered, bool fullReadHint) =>
        Bindings.BSResourceStream.Open(Handle, buffered, fullReadHint);

    /// <summary><c>RE::BSResource::Stream::PrefetchAll(unsigned int) const</c></summary>
    public uint PrefetchAll(uint v) =>
        Bindings.BSResourceStream.PrefetchAll(Handle, v);

    /// <summary><c>RE::BSResource::Stream::PrefetchAt(unsigned long long, unsigned long long, unsigned int) const</c></summary>
    public uint PrefetchAt(ulong v, ulong bV, uint cV) =>
        Bindings.BSResourceStream.PrefetchAt(Handle, v, bV, cV);

    /// <summary><c>RE::BSResource::Stream::QBuffered() const</c></summary>
    public uint QBuffered() =>
        Bindings.BSResourceStream.QBuffered(Handle);

    /// <summary><c>RE::BSResource::Stream::QFullReadHint() const</c></summary>
    public uint QFullReadHint() =>
        Bindings.BSResourceStream.QFullReadHint(Handle);

    /// <summary><c>RE::BSResource::Stream::QTaggedPrioritizedReadSupported() const</c></summary>
    public bool QTaggedPrioritizedReadSupported() =>
        Bindings.BSResourceStream.QTaggedPrioritizedReadSupported(Handle);

    /// <summary><c>RE::BSResource::Stream::Read(void *, unsigned long long, unsigned long long &amp;) const</c></summary>
    public unsafe uint Read(nint buffer, ulong toRead, ref ulong read)
    {
        fixed (ulong* readPointer = &read)
        {
            return Bindings.BSResourceStream.Read(Handle, buffer, toRead, (nint)readPointer);
        }
    }

    /// <summary><c>RE::BSResource::Stream::ReadAt(void *, unsigned long long, unsigned long long, unsigned long long &amp;) const</c></summary>
    public unsafe uint ReadAt(nint buffer, ulong offset, ulong toRead, ref ulong read)
    {
        fixed (ulong* readPointer = &read)
        {
            return Bindings.BSResourceStream.ReadAt(Handle, buffer, offset, toRead, (nint)readPointer);
        }
    }

    /// <summary><c>RE::BSResource::Stream::Seek(unsigned long long, RE::BSResource::SeekMode, unsigned long long &amp;) const</c></summary>
    public unsafe uint Seek(ulong toSeek, int mode, ref ulong sought)
    {
        fixed (ulong* soughtPointer = &sought)
        {
            return Bindings.BSResourceStream.Seek(Handle, toSeek, mode, (nint)soughtPointer);
        }
    }

    /// <summary><c>RE::BSResource::Stream::SetEndOfStream()</c></summary>
    public uint SetEndOfStream() =>
        Bindings.BSResourceStream.SetEndOfStream(Handle);

    /// <summary><c>RE::BSResource::Stream::StartTaggedPrioritizedRead(void *, unsigned long long, unsigned long long, unsigned int, volatile unsigned int *, unsigned int &amp;, RE::BSEventFlag*) const</c></summary>
    public unsafe uint StartTaggedPrioritizedRead(nint buf, ulong v, ulong bV, uint cV, nint dV, ref uint eV, nint eventFlag)
    {
        fixed (uint* eVPointer = &eV)
        {
            return Bindings.BSResourceStream.StartTaggedPrioritizedRead(Handle, buf, v, bV, cV, dV, (nint)eVPointer, eventFlag);
        }
    }

    /// <summary><c>RE::BSResource::Stream::WaitTags(volatile unsigned int *, unsigned int, RE::BSEventFlag*) const</c></summary>
    public uint WaitTags(nint v, uint bV, nint eventFlag) =>
        Bindings.BSResourceStream.WaitTags(Handle, v, bV, eventFlag);

    /// <summary><c>RE::BSResource::Stream::Write(const void *, unsigned long long, unsigned long long &amp;) const</c></summary>
    public unsafe uint Write(nint buffer, ulong toWrite, ref ulong written)
    {
        fixed (ulong* writtenPointer = &written)
        {
            return Bindings.BSResourceStream.Write(Handle, buffer, toWrite, (nint)writtenPointer);
        }
    }
}
