namespace F4Forge.Scaleform.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::MemoryHeap::HeapVisitor</c>.</summary>
public sealed class MemoryHeapHeapVisitor : CommonLibObject
{
    internal MemoryHeapHeapVisitor(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static MemoryHeapHeapVisitor? FromHandle(nint address) => address == 0 ? null : new MemoryHeapHeapVisitor(address);

    /// <summary><c>Scaleform::MemoryHeap::HeapVisitor::Visit(Scaleform::MemoryHeap *, Scaleform::MemoryHeap *)</c></summary>
    public void Visit(MemoryHeap? parentHeap, MemoryHeap? childHeap) =>
        Bindings.Scaleform.MemoryHeapHeapVisitor.Visit(Handle, parentHeap?.Handle ?? 0, childHeap?.Handle ?? 0);
}
