namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTArrayHeapAllocator</c>.</summary>
public sealed class BSTArrayHeapAllocator : CommonLibObject
{
    internal BSTArrayHeapAllocator(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTArrayHeapAllocator? FromHandle(nint address) => address == 0 ? null : new BSTArrayHeapAllocator(address);

    /// <summary><c>RE::BSTArrayHeapAllocator::BSTArrayHeapAllocator()</c></summary>
    public static OwnedValue<BSTArrayHeapAllocator> Create()
    {
        var result = Bindings.BSTArrayHeapAllocator.CreateOverloadfc1d677de565ffb9();
        return OwnedValue<BSTArrayHeapAllocator>.Create(result, static address => new BSTArrayHeapAllocator(address));
    }

    /// <summary><c>RE::BSTArrayHeapAllocator::BSTArrayHeapAllocator(RE::BSTArrayHeapAllocator &amp;&amp;)</c></summary>
    public static OwnedValue<BSTArrayHeapAllocator> Create(nint rhs)
    {
        var result = Bindings.BSTArrayHeapAllocator.CreateOverload49535711acd8634f(rhs);
        return OwnedValue<BSTArrayHeapAllocator>.Create(result, static address => new BSTArrayHeapAllocator(address));
    }

    /// <summary><c>RE::BSTArrayHeapAllocator::allocate(unsigned int)</c></summary>
    public nint Allocate(uint bytes) =>
        Bindings.BSTArrayHeapAllocator.Allocate(Handle, bytes);

    /// <summary><c>RE::BSTArrayHeapAllocator::capacity() const</c></summary>
    public uint Capacity() =>
        Bindings.BSTArrayHeapAllocator.Capacity(Handle);

    /// <summary><c>RE::BSTArrayHeapAllocator::data()</c></summary>
    public nint Data() =>
        Bindings.BSTArrayHeapAllocator.DataOverload5295ed00374e2c5e(Handle);

    /// <summary><c>RE::BSTArrayHeapAllocator::data() const</c></summary>
    public nint DataReadOnly() =>
        Bindings.BSTArrayHeapAllocator.DataOverload95bfbbe36eb15671(Handle);

    /// <summary><c>RE::BSTArrayHeapAllocator::deallocate(void *)</c></summary>
    public void Deallocate(nint ptr) =>
        Bindings.BSTArrayHeapAllocator.Deallocate(Handle, ptr);

    /// <summary><c>RE::BSTArrayHeapAllocator::operator=(RE::BSTArrayHeapAllocator &amp;&amp;)</c></summary>
    public BSTArrayHeapAllocator OperatorAssign(nint rhs)
    {
        var result = Bindings.BSTArrayHeapAllocator.OperatorAssign(Handle, rhs);
        return ShareLifetime(new BSTArrayHeapAllocator(result));
    }

    /// <summary><c>RE::BSTArrayHeapAllocator::set_capacity(unsigned int, unsigned int)</c></summary>
    public void SetCapacity(uint capacity, uint arg1) =>
        Bindings.BSTArrayHeapAllocator.SetCapacity(Handle, capacity, arg1);

    /// <summary><c>RE::BSTArrayHeapAllocator::set_data(void *)</c></summary>
    public void SetData(nint data) =>
        Bindings.BSTArrayHeapAllocator.SetData(Handle, data);
}
