namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::IMemoryStoreBase</c>.</summary>
public sealed class IMemoryStoreBase : CommonLibObject
{
    internal IMemoryStoreBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IMemoryStoreBase? FromHandle(nint address) => address == 0 ? null : new IMemoryStoreBase(address);

    /// <summary><c>RE::IMemoryStoreBase::ContainsBlockImpl(const void *) const</c></summary>
    public bool ContainsBlockImpl(nint block) =>
        Bindings.IMemoryStoreBase.ContainsBlockImpl(Handle, block);

    /// <summary><c>RE::IMemoryStoreBase::GetMemoryStats(RE::MemoryStats*)</c></summary>
    public void GetMemoryStats(nint stats) =>
        Bindings.IMemoryStoreBase.GetMemoryStats(Handle, stats);

    /// <summary><c>RE::IMemoryStoreBase::Size(const void *) const</c></summary>
    public ulong Size(nint mem) =>
        Bindings.IMemoryStoreBase.Size(Handle, mem);
}
