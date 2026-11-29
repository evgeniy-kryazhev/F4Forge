namespace F4Forge.Scaleform.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::SysAlloc</c>.</summary>
public sealed class SysAlloc : CommonLibObject
{
    internal SysAlloc(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static SysAlloc? FromHandle(nint address) => address == 0 ? null : new SysAlloc(address);

    /// <summary><c>Scaleform::SysAlloc::Alloc(unsigned long long, unsigned long long)</c></summary>
    public nint Alloc(ulong size, ulong align) =>
        Bindings.Scaleform.SysAlloc.Alloc(Handle, size, align);

    /// <summary><c>Scaleform::SysAlloc::Free(void *, unsigned long long, unsigned long long)</c></summary>
    public void Free(nint ptr, ulong size, ulong align) =>
        Bindings.Scaleform.SysAlloc.Free(Handle, ptr, size, align);

    /// <summary><c>Scaleform::SysAlloc::InitHeapEngine(const void *)</c></summary>
    public bool InitHeapEngine(nint heapDesc) =>
        Bindings.Scaleform.SysAlloc.InitHeapEngine(Handle, heapDesc);

    /// <summary><c>Scaleform::SysAlloc::Realloc(void *, unsigned long long, unsigned long long, unsigned long long)</c></summary>
    public nint Realloc(nint oldPtr, ulong oldSize, ulong newSize, ulong align) =>
        Bindings.Scaleform.SysAlloc.Realloc(Handle, oldPtr, oldSize, newSize, align);

    /// <summary><c>Scaleform::SysAlloc::ShutdownHeapEngine()</c></summary>
    public bool ShutdownHeapEngine() =>
        Bindings.Scaleform.SysAlloc.ShutdownHeapEngine(Handle);
}
