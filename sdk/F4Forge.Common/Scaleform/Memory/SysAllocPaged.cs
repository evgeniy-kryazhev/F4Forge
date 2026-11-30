namespace F4Forge.Scaleform.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::SysAllocPaged</c>.</summary>
public sealed class SysAllocPaged : CommonLibObject
{
    internal SysAllocPaged(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static SysAllocPaged? FromHandle(nint address) => address == 0 ? null : new SysAllocPaged(address);

    /// <summary><c>Scaleform::SysAllocPaged::Alloc(unsigned long long, unsigned long long)</c></summary>
    public nint Alloc(ulong size, ulong align) =>
        Bindings.Scaleform.SysAllocPaged.Alloc(Handle, size, align);

    /// <summary><c>Scaleform::SysAllocPaged::AllocSysDirect(unsigned long long, unsigned long long, unsigned long long *, unsigned long long *)</c></summary>
    public nint AllocSysDirect(ulong size, ulong alignment, nint actualSize, nint actualAlign) =>
        Bindings.Scaleform.SysAllocPaged.AllocSysDirect(Handle, size, alignment, actualSize, actualAlign);

    /// <summary><c>Scaleform::SysAllocPaged::Free(void *, unsigned long long, unsigned long long)</c></summary>
    public bool Free(nint ptr, ulong size, ulong align) =>
        Bindings.Scaleform.SysAllocPaged.Free(Handle, ptr, size, align);

    /// <summary><c>Scaleform::SysAllocPaged::FreeSysDirect(void *, unsigned long long, unsigned long long)</c></summary>
    public bool FreeSysDirect(nint ptr, ulong size, ulong alignment) =>
        Bindings.Scaleform.SysAllocPaged.FreeSysDirect(Handle, ptr, size, alignment);

    /// <summary><c>Scaleform::SysAllocPaged::GetBase() const</c></summary>
    public ulong GetBase() =>
        Bindings.Scaleform.SysAllocPaged.GetBase(Handle);

    /// <summary><c>Scaleform::SysAllocPaged::GetFootprint() const</c></summary>
    public ulong GetFootprint() =>
        Bindings.Scaleform.SysAllocPaged.GetFootprint(Handle);

    /// <summary><c>Scaleform::SysAllocPaged::GetInfo(Scaleform::SysAllocPaged::Info *) const</c></summary>
    public void GetInfo(nint info) =>
        Bindings.Scaleform.SysAllocPaged.GetInfo(Handle, info);

    /// <summary><c>Scaleform::SysAllocPaged::GetSize() const</c></summary>
    public ulong GetSize() =>
        Bindings.Scaleform.SysAllocPaged.GetSize(Handle);

    /// <summary><c>Scaleform::SysAllocPaged::GetUsedSpace() const</c></summary>
    public ulong GetUsedSpace() =>
        Bindings.Scaleform.SysAllocPaged.GetUsedSpace(Handle);

    /// <summary><c>Scaleform::SysAllocPaged::ReallocInPlace(void *, unsigned long long, unsigned long long, unsigned long long)</c></summary>
    public bool ReallocInPlace(nint oldPtr, ulong oldSize, ulong newSize, ulong align) =>
        Bindings.Scaleform.SysAllocPaged.ReallocInPlace(Handle, oldPtr, oldSize, newSize, align);

    /// <summary><c>Scaleform::SysAllocPaged::VisitMem(Scaleform::Heap::MemVisitor *) const</c></summary>
    public void VisitMem(nint visitor) =>
        Bindings.Scaleform.SysAllocPaged.VisitMem(Handle, visitor);

    /// <summary><c>Scaleform::SysAllocPaged::VisitSegments(Scaleform::Heap::SegVisitor *, unsigned long long, unsigned long long) const</c></summary>
    public void VisitSegments(nint visitor, ulong catSeg, ulong catUnused) =>
        Bindings.Scaleform.SysAllocPaged.VisitSegments(Handle, visitor, catSeg, catUnused);
}
