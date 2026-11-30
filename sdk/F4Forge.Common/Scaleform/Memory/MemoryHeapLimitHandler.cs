namespace F4Forge.Scaleform.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::MemoryHeap::LimitHandler</c>.</summary>
public sealed class MemoryHeapLimitHandler : CommonLibObject
{
    internal MemoryHeapLimitHandler(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static MemoryHeapLimitHandler? FromHandle(nint address) => address == 0 ? null : new MemoryHeapLimitHandler(address);

    /// <summary><c>Scaleform::MemoryHeap::LimitHandler::OnExceedLimit(Scaleform::MemoryHeap *, unsigned long long)</c></summary>
    public bool OnExceedLimit(MemoryHeap? heap, ulong overLimit) =>
        Bindings.Scaleform.MemoryHeapLimitHandler.OnExceedLimit(Handle, heap?.Handle ?? 0, overLimit);

    /// <summary><c>Scaleform::MemoryHeap::LimitHandler::OnFreeSegment(Scaleform::MemoryHeap *, unsigned long long)</c></summary>
    public void OnFreeSegment(MemoryHeap? heap, ulong freeingSize) =>
        Bindings.Scaleform.MemoryHeapLimitHandler.OnFreeSegment(Handle, heap?.Handle ?? 0, freeingSize);
}
