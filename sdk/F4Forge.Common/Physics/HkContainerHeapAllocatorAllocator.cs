namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkContainerHeapAllocator::Allocator</c>.</summary>
public sealed class HkContainerHeapAllocatorAllocator : CommonLibObject
{
    internal HkContainerHeapAllocatorAllocator(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkContainerHeapAllocatorAllocator? FromHandle(nint address) => address == 0 ? null : new HkContainerHeapAllocatorAllocator(address);

    /// <summary><c>RE::hkContainerHeapAllocator::Allocator::BlockAlloc(int)</c></summary>
    public nint BlockAlloc(int numBytes) =>
        Bindings.HkContainerHeapAllocatorAllocator.BlockAlloc(Handle, numBytes);

    /// <summary><c>RE::hkContainerHeapAllocator::Allocator::BlockFree(void *, int)</c></summary>
    public void BlockFree(nint ptr, int numBytes) =>
        Bindings.HkContainerHeapAllocatorAllocator.BlockFree(Handle, ptr, numBytes);

    /// <summary><c>RE::hkContainerHeapAllocator::Allocator::BufAlloc(int &amp;)</c></summary>
    public unsafe nint BufAlloc(ref int reqNumBytesInOut)
    {
        fixed (int* reqNumBytesInOutPointer = &reqNumBytesInOut)
        {
            return Bindings.HkContainerHeapAllocatorAllocator.BufAlloc(Handle, (nint)reqNumBytesInOutPointer);
        }
    }

    /// <summary><c>RE::hkContainerHeapAllocator::Allocator::BufFree(void *, int)</c></summary>
    public void BufFree(nint ptr, int numBytes) =>
        Bindings.HkContainerHeapAllocatorAllocator.BufFree(Handle, ptr, numBytes);

    /// <summary><c>RE::hkContainerHeapAllocator::Allocator::GetAllocatedSize(const void *, int) const</c></summary>
    public int GetAllocatedSize(nint obj, int numBytes) =>
        Bindings.HkContainerHeapAllocatorAllocator.GetAllocatedSize(Handle, obj, numBytes);

    /// <summary><c>RE::hkContainerHeapAllocator::Allocator::GetMemoryStatistics(RE::hkMemoryAllocator::MemoryStatistics &amp;) const</c></summary>
    public void GetMemoryStatistics(nint usage) =>
        Bindings.HkContainerHeapAllocatorAllocator.GetMemoryStatistics(Handle, usage);
}
