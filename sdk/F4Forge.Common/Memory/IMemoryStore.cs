namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::IMemoryStore</c>.</summary>
public sealed class IMemoryStore : CommonLibObject
{
    internal IMemoryStore(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IMemoryStore? FromHandle(nint address) => address == 0 ? null : new IMemoryStore(address);

    /// <summary>Views the same native address as its primary IMemoryStoreBase base subobject.</summary>
    public IMemoryStoreBase AsIMemoryStoreBase() => ShareLifetime(new IMemoryStoreBase(Handle));

    /// <summary><c>RE::IMemoryStore::AllocateAlignImpl(unsigned long long, unsigned int)</c></summary>
    public nint AllocateAlignImpl(ulong size, uint alignment) =>
        Bindings.IMemoryStore.AllocateAlignImpl(Handle, size, alignment);

    /// <summary><c>RE::IMemoryStore::DeallocateAlignImpl(void *&amp;)</c></summary>
    public void DeallocateAlignImpl(nint block) =>
        Bindings.IMemoryStore.DeallocateAlignImpl(Handle, block);

    /// <summary><c>RE::IMemoryStore::TryAllocateImpl(unsigned long long, unsigned int)</c></summary>
    public nint TryAllocateImpl(ulong size, uint alignment) =>
        Bindings.IMemoryStore.TryAllocateImpl(Handle, size, alignment);
}
