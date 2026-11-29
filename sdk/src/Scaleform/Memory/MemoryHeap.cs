namespace F4Forge.Scaleform.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::MemoryHeap</c>.</summary>
public sealed class MemoryHeap : CommonLibObject
{
    internal MemoryHeap(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static MemoryHeap? FromHandle(nint address) => address == 0 ? null : new MemoryHeap(address);

    /// <summary><c>Scaleform::MemoryHeap::AddRef()</c></summary>
    public void AddRef() =>
        Bindings.Scaleform.MemoryHeap.AddRef(Handle);

    /// <summary><c>Scaleform::MemoryHeap::Alloc(unsigned long long, const Scaleform::AllocInfo *)</c></summary>
    public nint Alloc(ulong size, nint info) =>
        Bindings.Scaleform.MemoryHeap.AllocOverload29c50c03fbca70ab(Handle, size, info);

    /// <summary><c>Scaleform::MemoryHeap::Alloc(unsigned long long, unsigned long long, const Scaleform::AllocInfo *)</c></summary>
    public nint Alloc(ulong size, ulong align, nint info) =>
        Bindings.Scaleform.MemoryHeap.AllocOverload948ec38af10848a2(Handle, size, align, info);

    /// <summary><c>Scaleform::MemoryHeap::AllocAutoHeap(const void *, unsigned long long, const Scaleform::AllocInfo *)</c></summary>
    public nint AllocAutoHeap(nint thisPtr, ulong size, nint info) =>
        Bindings.Scaleform.MemoryHeap.AllocAutoHeapOverload696728a02978a73d(Handle, thisPtr, size, info);

    /// <summary><c>Scaleform::MemoryHeap::AllocAutoHeap(const void *, unsigned long long, unsigned long long, const Scaleform::AllocInfo *)</c></summary>
    public nint AllocAutoHeap(nint thisPtr, ulong size, ulong align, nint info) =>
        Bindings.Scaleform.MemoryHeap.AllocAutoHeapOverload4249c51781eaf1fc(Handle, thisPtr, size, align, info);

    /// <summary><c>Scaleform::MemoryHeap::AllocSysDirect(unsigned long long)</c></summary>
    public nint AllocSysDirect(ulong size) =>
        Bindings.Scaleform.MemoryHeap.AllocSysDirect(Handle, size);

    /// <summary><c>Scaleform::MemoryHeap::ArenaIsEmpty(unsigned long long)</c></summary>
    public bool ArenaIsEmpty(ulong arena) =>
        Bindings.Scaleform.MemoryHeap.ArenaIsEmpty(Handle, arena);

    /// <summary><c>Scaleform::MemoryHeap::AssignToCurrentThread()</c></summary>
    public void AssignToCurrentThread() =>
        Bindings.Scaleform.MemoryHeap.AssignToCurrentThread(Handle);

    /// <summary><c>Scaleform::MemoryHeap::CheckIntegrity() const</c></summary>
    public void CheckIntegrity() =>
        Bindings.Scaleform.MemoryHeap.CheckIntegrity(Handle);

    /// <summary><c>Scaleform::MemoryHeap::CreateArena(unsigned long long, Scaleform::SysAllocPaged *)</c></summary>
    public void CreateArena(ulong arena, SysAllocPaged? sysAlloc) =>
        Bindings.Scaleform.MemoryHeap.CreateArena(Handle, arena, sysAlloc?.Handle ?? 0);

    /// <summary><c>Scaleform::MemoryHeap::CreateHeap(const char *, const Scaleform::MemoryHeap::HeapDesc &amp;)</c></summary>
    public MemoryHeap? CreateHeap(nint name, nint desc) =>
        ShareLifetime(MemoryHeap.FromHandle(Bindings.Scaleform.MemoryHeap.CreateHeap(Handle, name, desc)));

    /// <summary><c>Scaleform::MemoryHeap::DestroyArena(unsigned long long)</c></summary>
    public void DestroyArena(ulong arena) =>
        Bindings.Scaleform.MemoryHeap.DestroyArena(Handle, arena);

    /// <summary><c>Scaleform::MemoryHeap::DestroyItself()</c></summary>
    public void DestroyItself() =>
        Bindings.Scaleform.MemoryHeap.DestroyItself(Handle);

    /// <summary><c>Scaleform::MemoryHeap::DumpMemoryLeaks()</c></summary>
    public bool DumpMemoryLeaks() =>
        Bindings.Scaleform.MemoryHeap.DumpMemoryLeaks(Handle);

    /// <summary><c>Scaleform::MemoryHeap::Free(void *)</c></summary>
    public void Free(nint ptr) =>
        Bindings.Scaleform.MemoryHeap.Free(Handle, ptr);

    /// <summary><c>Scaleform::MemoryHeap::FreeSysDirect(void *, unsigned long long)</c></summary>
    public void FreeSysDirect(nint ptr, ulong size) =>
        Bindings.Scaleform.MemoryHeap.FreeSysDirect(Handle, ptr, size);

    /// <summary><c>Scaleform::MemoryHeap::GetAllocHeap(const void *)</c></summary>
    public MemoryHeap? GetAllocHeap(nint thisPtr) =>
        ShareLifetime(MemoryHeap.FromHandle(Bindings.Scaleform.MemoryHeap.GetAllocHeap(Handle, thisPtr)));

    /// <summary><c>Scaleform::MemoryHeap::GetFootprint() const</c></summary>
    public ulong GetFootprint() =>
        Bindings.Scaleform.MemoryHeap.GetFootprint(Handle);

    /// <summary><c>Scaleform::MemoryHeap::GetRootStats(Scaleform::MemoryHeap::RootStats *)</c></summary>
    public void GetRootStats(nint stats) =>
        Bindings.Scaleform.MemoryHeap.GetRootStats(Handle, stats);

    /// <summary><c>Scaleform::MemoryHeap::GetStats(Scaleform::StatBag *)</c></summary>
    public bool GetStats(nint bag) =>
        Bindings.Scaleform.MemoryHeap.GetStats(Handle, bag);

    /// <summary><c>Scaleform::MemoryHeap::GetTotalFootprint() const</c></summary>
    public ulong GetTotalFootprint() =>
        Bindings.Scaleform.MemoryHeap.GetTotalFootprint(Handle);

    /// <summary><c>Scaleform::MemoryHeap::GetTotalUsedSpace() const</c></summary>
    public ulong GetTotalUsedSpace() =>
        Bindings.Scaleform.MemoryHeap.GetTotalUsedSpace(Handle);

    /// <summary><c>Scaleform::MemoryHeap::GetUsableSize(const void *)</c></summary>
    public ulong GetUsableSize(nint ptr) =>
        Bindings.Scaleform.MemoryHeap.GetUsableSize(Handle, ptr);

    /// <summary><c>Scaleform::MemoryHeap::GetUsedSpace() const</c></summary>
    public ulong GetUsedSpace() =>
        Bindings.Scaleform.MemoryHeap.GetUsedSpace(Handle);

    /// <summary><c>Scaleform::MemoryHeap::GetUserDebugStats(Scaleform::MemoryHeap::RootStats *) const</c></summary>
    public void GetUserDebugStats(nint stats) =>
        Bindings.Scaleform.MemoryHeap.GetUserDebugStats(Handle, stats);

    /// <summary><c>Scaleform::MemoryHeap::Realloc(void *, unsigned long long)</c></summary>
    public nint Realloc(nint oldPtr, ulong newSize) =>
        Bindings.Scaleform.MemoryHeap.Realloc(Handle, oldPtr, newSize);

    /// <summary><c>Scaleform::MemoryHeap::Release()</c></summary>
    public void Release() =>
        Bindings.Scaleform.MemoryHeap.Release(Handle);

    /// <summary><c>Scaleform::MemoryHeap::ReleaseCachedMem()</c></summary>
    public void ReleaseCachedMem() =>
        Bindings.Scaleform.MemoryHeap.ReleaseCachedMem(Handle);

    /// <summary><c>Scaleform::MemoryHeap::SetLimit(unsigned long long)</c></summary>
    public void SetLimit(ulong newLimit) =>
        Bindings.Scaleform.MemoryHeap.SetLimit(Handle, newLimit);

    /// <summary><c>Scaleform::MemoryHeap::SetLimitHandler(Scaleform::MemoryHeap::LimitHandler *)</c></summary>
    public void SetLimitHandler(MemoryHeapLimitHandler? handler) =>
        Bindings.Scaleform.MemoryHeap.SetLimitHandler(Handle, handler?.Handle ?? 0);

    /// <summary><c>Scaleform::MemoryHeap::SetTracer(Scaleform::MemoryHeap::HeapTracer *)</c></summary>
    public void SetTracer(MemoryHeapHeapTracer? tracer) =>
        Bindings.Scaleform.MemoryHeap.SetTracer(Handle, tracer?.Handle ?? 0);

    /// <summary><c>Scaleform::MemoryHeap::UltimateCheck()</c></summary>
    public void UltimateCheck() =>
        Bindings.Scaleform.MemoryHeap.UltimateCheck(Handle);

    /// <summary><c>Scaleform::MemoryHeap::VisitHeapSegments(Scaleform::Heap::SegVisitor *) const</c></summary>
    public void VisitHeapSegments(nint visitor) =>
        Bindings.Scaleform.MemoryHeap.VisitHeapSegments(Handle, visitor);

    /// <summary><c>Scaleform::MemoryHeap::VisitMem(Scaleform::Heap::MemVisitor *, unsigned int)</c></summary>
    public void VisitMem(nint visitor, uint flags) =>
        Bindings.Scaleform.MemoryHeap.VisitMem(Handle, visitor, flags);

    /// <summary><c>Scaleform::MemoryHeap::VisitRootSegments(Scaleform::Heap::SegVisitor *)</c></summary>
    public void VisitRootSegments(nint visitor) =>
        Bindings.Scaleform.MemoryHeap.VisitRootSegments(Handle, visitor);
}
