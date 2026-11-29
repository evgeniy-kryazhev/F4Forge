namespace F4Forge.Scaleform.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::MemoryHeap::HeapTracer</c>.</summary>
public sealed class MemoryHeapHeapTracer : CommonLibObject
{
    internal MemoryHeapHeapTracer(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static MemoryHeapHeapTracer? FromHandle(nint address) => address == 0 ? null : new MemoryHeapHeapTracer(address);

    /// <summary><c>Scaleform::MemoryHeap::HeapTracer::OnAlloc(const Scaleform::MemoryHeap *, unsigned long long, unsigned long long, unsigned int, const void *)</c></summary>
    public void OnAlloc(MemoryHeap? heap, ulong size, ulong align, uint sid, nint ptr) =>
        Bindings.Scaleform.MemoryHeapHeapTracer.OnAlloc(Handle, heap?.Handle ?? 0, size, align, sid, ptr);

    /// <summary><c>Scaleform::MemoryHeap::HeapTracer::OnCreateHeap(const Scaleform::MemoryHeap *)</c></summary>
    public void OnCreateHeap(MemoryHeap? heap) =>
        Bindings.Scaleform.MemoryHeapHeapTracer.OnCreateHeap(Handle, heap?.Handle ?? 0);

    /// <summary><c>Scaleform::MemoryHeap::HeapTracer::OnDestroyHeap(const Scaleform::MemoryHeap *)</c></summary>
    public void OnDestroyHeap(MemoryHeap? heap) =>
        Bindings.Scaleform.MemoryHeapHeapTracer.OnDestroyHeap(Handle, heap?.Handle ?? 0);

    /// <summary><c>Scaleform::MemoryHeap::HeapTracer::OnFree(const Scaleform::MemoryHeap *, const void *)</c></summary>
    public void OnFree(MemoryHeap? heap, nint ptr) =>
        Bindings.Scaleform.MemoryHeapHeapTracer.OnFree(Handle, heap?.Handle ?? 0, ptr);

    /// <summary><c>Scaleform::MemoryHeap::HeapTracer::OnRealloc(const Scaleform::MemoryHeap *, const void *, unsigned long long, const void *)</c></summary>
    public void OnRealloc(MemoryHeap? heap, nint oldPtr, ulong newSize, nint newPtr) =>
        Bindings.Scaleform.MemoryHeapHeapTracer.OnRealloc(Handle, heap?.Handle ?? 0, oldPtr, newSize, newPtr);
}
