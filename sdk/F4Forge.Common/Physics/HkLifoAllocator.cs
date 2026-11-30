namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkLifoAllocator</c>.</summary>
public sealed class HkLifoAllocator : CommonLibObject
{
    internal HkLifoAllocator(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkLifoAllocator? FromHandle(nint address) => address == 0 ? null : new HkLifoAllocator(address);

    /// <summary><c>RE::hkLifoAllocator::BlockAlloc(int)</c></summary>
    public nint BlockAlloc(int numBytesIn) =>
        Bindings.HkLifoAllocator.BlockAlloc(Handle, numBytesIn);

    /// <summary><c>RE::hkLifoAllocator::BlockFree(void *, int)</c></summary>
    public void BlockFree(nint ptr, int numBytesIn) =>
        Bindings.HkLifoAllocator.BlockFree(Handle, ptr, numBytesIn);

    /// <summary><c>RE::hkLifoAllocator::BufAlloc(int &amp;)</c></summary>
    public unsafe nint BufAlloc(ref int reqNumBytesInOut)
    {
        fixed (int* reqNumBytesInOutPointer = &reqNumBytesInOut)
        {
            return Bindings.HkLifoAllocator.BufAlloc(Handle, (nint)reqNumBytesInOutPointer);
        }
    }

    /// <summary><c>RE::hkLifoAllocator::BufFree(void *, int)</c></summary>
    public void BufFree(nint ptr, int numBytes) =>
        Bindings.HkLifoAllocator.BufFree(Handle, ptr, numBytes);

    /// <summary><c>RE::hkLifoAllocator::BufRealloc(void *, int, int &amp;)</c></summary>
    public unsafe nint BufRealloc(nint old, int oldNumBytes, ref int reqNumBytesInOut)
    {
        fixed (int* reqNumBytesInOutPointer = &reqNumBytesInOut)
        {
            return Bindings.HkLifoAllocator.BufRealloc(Handle, old, oldNumBytes, (nint)reqNumBytesInOutPointer);
        }
    }

    /// <summary><c>RE::hkLifoAllocator::GetAllocatedSize(const void *, int) const</c></summary>
    public int GetAllocatedSize(nint obj, int numBytes) =>
        Bindings.HkLifoAllocator.GetAllocatedSize(Handle, obj, numBytes);

    /// <summary><c>RE::hkLifoAllocator::GetMemoryStatistics(RE::hkMemoryAllocator::MemoryStatistics &amp;) const</c></summary>
    public void GetMemoryStatistics(nint stats) =>
        Bindings.HkLifoAllocator.GetMemoryStatistics(Handle, stats);

    /// <summary><c>RE::hkLifoAllocator::Init(RE::hkMemoryAllocator*, RE::hkMemoryAllocator*, RE::hkMemoryAllocator*)</c></summary>
    public void Init(HkMemoryAllocator? slabAllocator, HkMemoryAllocator? largeAllocator, HkMemoryAllocator? internalAllocator) =>
        Bindings.HkLifoAllocator.Init(Handle, slabAllocator?.Handle ?? 0, largeAllocator?.Handle ?? 0, internalAllocator?.Handle ?? 0);

    /// <summary><c>RE::hkLifoAllocator::Quit(RE::hkMemoryAllocator **)</c></summary>
    public void Quit(nint allocators) =>
        Bindings.HkLifoAllocator.Quit(Handle, allocators);

    /// <summary><c>RE::hkLifoAllocator::hkLifoAllocator()</c></summary>
    public static OwnedValue<HkLifoAllocator> Create()
    {
        var result = Bindings.HkLifoAllocator.Create();
        return OwnedValue<HkLifoAllocator>.Create(result, static address => new HkLifoAllocator(address));
    }
}
