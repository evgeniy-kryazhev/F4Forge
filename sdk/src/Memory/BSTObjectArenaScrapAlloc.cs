namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTObjectArenaScrapAlloc</c>.</summary>
public sealed class BSTObjectArenaScrapAlloc : CommonLibObject
{
    internal BSTObjectArenaScrapAlloc(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTObjectArenaScrapAlloc? FromHandle(nint address) => address == 0 ? null : new BSTObjectArenaScrapAlloc(address);

    /// <summary><c>RE::BSTObjectArenaScrapAlloc::allocate_bytes(unsigned long long)</c></summary>
    public nint AllocateBytes(ulong bytes) =>
        Bindings.BSTObjectArenaScrapAlloc.AllocateBytes(Handle, bytes);

    /// <summary><c>RE::BSTObjectArenaScrapAlloc::deallocate_bytes(void *)</c></summary>
    public void DeallocateBytes(nint ptr) =>
        Bindings.BSTObjectArenaScrapAlloc.DeallocateBytes(Handle, ptr);
}
