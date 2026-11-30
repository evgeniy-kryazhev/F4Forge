namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTDataBuffer&lt;1, RE::BSDataBufferHeapAllocator&gt;</c>.</summary>
public sealed class BSTDataBufferOf1AndREBSDataBufferHeapAllocator : CommonLibObject
{
    internal BSTDataBufferOf1AndREBSDataBufferHeapAllocator(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTDataBufferOf1AndREBSDataBufferHeapAllocator? FromHandle(nint address) => address == 0 ? null : new BSTDataBufferOf1AndREBSDataBufferHeapAllocator(address);

    /// <summary><c>RE::BSTDataBuffer&lt;1, RE::BSDataBufferHeapAllocator&gt;::GetBlock(unsigned char) const</c></summary>
    public NativeValue GetBlock(byte id) =>
        Bindings.BSTDataBufferOf1UAndREBSDataBufferHeapAllocator.GetBlock(Handle, id);
}
