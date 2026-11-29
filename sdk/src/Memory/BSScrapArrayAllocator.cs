namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScrapArrayAllocator</c>.</summary>
public sealed class BSScrapArrayAllocator : CommonLibObject
{
    internal BSScrapArrayAllocator(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScrapArrayAllocator? FromHandle(nint address) => address == 0 ? null : new BSScrapArrayAllocator(address);

    /// <summary><c>RE::BSScrapArrayAllocator::BSScrapArrayAllocator()</c></summary>
    public static OwnedValue<BSScrapArrayAllocator> Create()
    {
        var result = Bindings.BSScrapArrayAllocator.Create();
        return OwnedValue<BSScrapArrayAllocator>.Create(result, static address => new BSScrapArrayAllocator(address));
    }

    /// <summary><c>RE::BSScrapArrayAllocator::allocate(unsigned int)</c></summary>
    public nint Allocate(uint bytes) =>
        Bindings.BSScrapArrayAllocator.Allocate(Handle, bytes);

    /// <summary><c>RE::BSScrapArrayAllocator::capacity() const</c></summary>
    public uint Capacity() =>
        Bindings.BSScrapArrayAllocator.Capacity(Handle);

    /// <summary><c>RE::BSScrapArrayAllocator::data()</c></summary>
    public nint Data() =>
        Bindings.BSScrapArrayAllocator.DataOverload9990479fc348c649(Handle);

    /// <summary><c>RE::BSScrapArrayAllocator::data() const</c></summary>
    public nint DataReadOnly() =>
        Bindings.BSScrapArrayAllocator.DataOverloaded2710fb05ba28c6(Handle);

    /// <summary><c>RE::BSScrapArrayAllocator::deallocate(void *)</c></summary>
    public void Deallocate(nint ptr) =>
        Bindings.BSScrapArrayAllocator.Deallocate(Handle, ptr);

    /// <summary><c>RE::BSScrapArrayAllocator::set_capacity(unsigned int, unsigned int)</c></summary>
    public void SetCapacity(uint capacity, uint arg1) =>
        Bindings.BSScrapArrayAllocator.SetCapacity(Handle, capacity, arg1);

    /// <summary><c>RE::BSScrapArrayAllocator::set_data(void *)</c></summary>
    public void SetData(nint data) =>
        Bindings.BSScrapArrayAllocator.SetData(Handle, data);
}
