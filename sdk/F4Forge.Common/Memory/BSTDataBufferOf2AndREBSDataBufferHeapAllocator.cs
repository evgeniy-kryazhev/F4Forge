namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSTDataBuffer&lt;2, RE::BSDataBufferHeapAllocator&gt;</c>.</summary>
public sealed class BSTDataBufferOf2AndREBSDataBufferHeapAllocator : CommonLibObject
{
    internal BSTDataBufferOf2AndREBSDataBufferHeapAllocator(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTDataBufferOf2AndREBSDataBufferHeapAllocator? FromHandle(nint address) => address == 0 ? null : new BSTDataBufferOf2AndREBSDataBufferHeapAllocator(address);

    /// <summary><c>RE::BSTDataBuffer&lt;2, RE::BSDataBufferHeapAllocator&gt;::GetBlock(unsigned char) const</c></summary>
    public NativeValue GetBlock(byte id) =>
        Bindings.BSTDataBufferOf2UAndREBSDataBufferHeapAllocator.GetBlock(Handle, id);
}
