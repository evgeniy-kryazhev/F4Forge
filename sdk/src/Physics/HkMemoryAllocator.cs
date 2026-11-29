namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkMemoryAllocator</c>.</summary>
public sealed class HkMemoryAllocator : CommonLibObject
{
    internal HkMemoryAllocator(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkMemoryAllocator? FromHandle(nint address) => address == 0 ? null : new HkMemoryAllocator(address);

    /// <summary><c>RE::hkMemoryAllocator::BlockAlloc(int)</c></summary>
    public nint BlockAlloc(int numBytesIn) =>
        Bindings.HkMemoryAllocator.BlockAlloc(Handle, numBytesIn);

    /// <summary><c>RE::hkMemoryAllocator::BlockAllocBatch(void **, int, int)</c></summary>
    public void BlockAllocBatch(nint ptrsOut, int numPtrs, int blockSize) =>
        Bindings.HkMemoryAllocator.BlockAllocBatch(Handle, ptrsOut, numPtrs, blockSize);

    /// <summary><c>RE::hkMemoryAllocator::BlockFree(void *, int)</c></summary>
    public void BlockFree(nint ptr, int numBytesIn) =>
        Bindings.HkMemoryAllocator.BlockFree(Handle, ptr, numBytesIn);

    /// <summary><c>RE::hkMemoryAllocator::BlockFreeBatch(void **, int, int)</c></summary>
    public void BlockFreeBatch(nint ptrsIn, int numPtrs, int blockSize) =>
        Bindings.HkMemoryAllocator.BlockFreeBatch(Handle, ptrsIn, numPtrs, blockSize);

    /// <summary><c>RE::hkMemoryAllocator::BufAlloc(int &amp;)</c></summary>
    public unsafe nint BufAlloc(ref int reqNumBytesInOut)
    {
        fixed (int* reqNumBytesInOutPointer = &reqNumBytesInOut)
        {
            return Bindings.HkMemoryAllocator.BufAlloc(Handle, (nint)reqNumBytesInOutPointer);
        }
    }

    /// <summary><c>RE::hkMemoryAllocator::BufFree(void *, int)</c></summary>
    public void BufFree(nint ptr, int numBytes) =>
        Bindings.HkMemoryAllocator.BufFree(Handle, ptr, numBytes);

    /// <summary><c>RE::hkMemoryAllocator::BufRealloc(void *, int, int &amp;)</c></summary>
    public unsafe nint BufRealloc(nint old, int oldNumBytes, ref int reqNumBytesInOut)
    {
        fixed (int* reqNumBytesInOutPointer = &reqNumBytesInOut)
        {
            return Bindings.HkMemoryAllocator.BufRealloc(Handle, old, oldNumBytes, (nint)reqNumBytesInOutPointer);
        }
    }

    /// <summary><c>RE::hkMemoryAllocator::GetAllocatedSize(const void *, int) const</c></summary>
    public int GetAllocatedSize(nint obj, int numBytes) =>
        Bindings.HkMemoryAllocator.GetAllocatedSize(Handle, obj, numBytes);

    /// <summary><c>RE::hkMemoryAllocator::GetExtendedInterface()</c></summary>
    public nint GetExtendedInterface() =>
        Bindings.HkMemoryAllocator.GetExtendedInterface(Handle);

    /// <summary><c>RE::hkMemoryAllocator::GetMemoryStatistics(RE::hkMemoryAllocator::MemoryStatistics &amp;) const</c></summary>
    public void GetMemoryStatistics(nint stats) =>
        Bindings.HkMemoryAllocator.GetMemoryStatistics(Handle, stats);

    /// <summary><c>RE::hkMemoryAllocator::ResetPeakMemoryStatistics()</c></summary>
    public void ResetPeakMemoryStatistics() =>
        Bindings.HkMemoryAllocator.ResetPeakMemoryStatistics(Handle);
}
