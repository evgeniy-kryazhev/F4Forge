namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::MemoryManager::AutoScrapBuffer</c>.</summary>
public sealed class MemoryManagerAutoScrapBuffer : CommonLibObject
{
    internal MemoryManagerAutoScrapBuffer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MemoryManagerAutoScrapBuffer? FromHandle(nint address) => address == 0 ? null : new MemoryManagerAutoScrapBuffer(address);

    /// <summary><c>RE::MemoryManager::AutoScrapBuffer::AutoScrapBuffer()</c></summary>
    public static OwnedValue<MemoryManagerAutoScrapBuffer> Create()
    {
        var result = Bindings.MemoryManagerAutoScrapBuffer.Create();
        return OwnedValue<MemoryManagerAutoScrapBuffer>.Create(result, static address => new MemoryManagerAutoScrapBuffer(address));
    }

    /// <summary><c>RE::MemoryManager::AutoScrapBuffer::GetPtr() const</c></summary>
    public nint GetPtr() =>
        Bindings.MemoryManagerAutoScrapBuffer.GetPtr(Handle);
}
