namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::IMemoryHeap</c>.</summary>
public sealed class IMemoryHeap : CommonLibObject
{
    internal IMemoryHeap(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IMemoryHeap? FromHandle(nint address) => address == 0 ? null : new IMemoryHeap(address);

    /// <summary>Views the same native address as its primary IMemoryStore base subobject.</summary>
    public IMemoryStore AsIMemoryStore() => ShareLifetime(new IMemoryStore(Handle));

    /// <summary>Views the same native address as its primary IMemoryStoreBase base subobject.</summary>
    public IMemoryStoreBase AsIMemoryStoreBase() => ShareLifetime(new IMemoryStoreBase(Handle));

    /// <summary><c>RE::IMemoryHeap::Allocate(unsigned long long, unsigned int)</c></summary>
    public nint Allocate(ulong size, uint alignment) =>
        Bindings.IMemoryHeap.Allocate(Handle, size, alignment);

    /// <summary><c>RE::IMemoryHeap::AllocateAlignImpl(unsigned long long, unsigned int)</c></summary>
    public nint AllocateAlignImpl(ulong size, uint alignment) =>
        Bindings.IMemoryHeap.AllocateAlignImpl(Handle, size, alignment);

    /// <summary><c>RE::IMemoryHeap::ContainsBlockImpl(const void *) const</c></summary>
    public bool ContainsBlockImpl(nint block) =>
        Bindings.IMemoryHeap.ContainsBlockImpl(Handle, block);

    /// <summary><c>RE::IMemoryHeap::Deallocate(void *, unsigned int)</c></summary>
    public void Deallocate(nint mem, uint arg1) =>
        Bindings.IMemoryHeap.Deallocate(Handle, mem, arg1);

    /// <summary><c>RE::IMemoryHeap::DeallocateAlignImpl(void *&amp;)</c></summary>
    public void DeallocateAlignImpl(nint block) =>
        Bindings.IMemoryHeap.DeallocateAlignImpl(Handle, block);

    /// <summary><c>RE::IMemoryHeap::GetHeapStats(RE::HeapStats*, bool)</c></summary>
    public void GetHeapStats(nint stats, bool fullBlockInfo) =>
        Bindings.IMemoryHeap.GetHeapStats(Handle, stats, fullBlockInfo);

    /// <summary><c>RE::IMemoryHeap::GetName() const</c></summary>
    public nint GetName() =>
        Bindings.IMemoryHeap.GetName(Handle);

    /// <summary><c>RE::IMemoryHeap::GetPageSize() const</c></summary>
    public uint GetPageSize() =>
        Bindings.IMemoryHeap.GetPageSize(Handle);

    /// <summary><c>RE::IMemoryHeap::PointerInHeap(const void *) const</c></summary>
    public bool PointerInHeap(nint pointer) =>
        Bindings.IMemoryHeap.PointerInHeap(Handle, pointer);

    /// <summary><c>RE::IMemoryHeap::ShouldTrySmallBlockPools(unsigned long long, RE::MEM_CONTEXT)</c></summary>
    public bool ShouldTrySmallBlockPools(ulong size, int context) =>
        Bindings.IMemoryHeap.ShouldTrySmallBlockPools(Handle, size, context);

    /// <summary><c>RE::IMemoryHeap::TotalSize(const void *) const</c></summary>
    public ulong TotalSize(nint pointer) =>
        Bindings.IMemoryHeap.TotalSize(Handle, pointer);
}
