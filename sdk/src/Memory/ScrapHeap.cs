namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ScrapHeap</c>.</summary>
public sealed class ScrapHeap : CommonLibObject
{
    internal ScrapHeap(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ScrapHeap? FromHandle(nint address) => address == 0 ? null : new ScrapHeap(address);

    /// <summary>Views the same native address as its primary IMemoryStore base subobject.</summary>
    public IMemoryStore AsIMemoryStore() => ShareLifetime(new IMemoryStore(Handle));

    /// <summary>Views the same native address as its primary IMemoryStoreBase base subobject.</summary>
    public IMemoryStoreBase AsIMemoryStoreBase() => ShareLifetime(new IMemoryStoreBase(Handle));

    /// <summary><c>RE::ScrapHeap::Allocate(unsigned long long, unsigned long long)</c></summary>
    public nint Allocate(ulong size, ulong alignment) =>
        Bindings.ScrapHeap.Allocate(Handle, size, alignment);

    /// <summary><c>RE::ScrapHeap::AllocateAlignImpl(unsigned long long, unsigned int)</c></summary>
    public nint AllocateAlignImpl(ulong size, uint alignment) =>
        Bindings.ScrapHeap.AllocateAlignImpl(Handle, size, alignment);

    /// <summary><c>RE::ScrapHeap::ContainsBlockImpl(const void *) const</c></summary>
    public bool ContainsBlockImpl(nint block) =>
        Bindings.ScrapHeap.ContainsBlockImpl(Handle, block);

    /// <summary><c>RE::ScrapHeap::Deallocate(void *)</c></summary>
    public void Deallocate(nint mem) =>
        Bindings.ScrapHeap.Deallocate(Handle, mem);

    /// <summary><c>RE::ScrapHeap::DeallocateAlignImpl(void *&amp;)</c></summary>
    public void DeallocateAlignImpl(nint block) =>
        Bindings.ScrapHeap.DeallocateAlignImpl(Handle, block);

    /// <summary><c>RE::ScrapHeap::GetMemoryStats(RE::MemoryStats*)</c></summary>
    public void GetMemoryStats(nint arg0) =>
        Bindings.ScrapHeap.GetMemoryStats(Handle, arg0);

    /// <summary><c>RE::ScrapHeap::Size(const void *) const</c></summary>
    public ulong Size(nint mem) =>
        Bindings.ScrapHeap.Size(Handle, mem);
}
