namespace F4Forge.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::MemoryManager</c>.</summary>
public sealed class MemoryManager : CommonLibObject
{
    internal MemoryManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MemoryManager? FromHandle(nint address) => address == 0 ? null : new MemoryManager(address);

    /// <summary><c>RE::MemoryManager::Allocate(unsigned long long, unsigned int, bool)</c></summary>
    public nint Allocate(ulong size, uint alignment, bool alignmentRequired) =>
        Bindings.MemoryManager.Allocate(Handle, size, alignment, alignmentRequired);

    /// <summary><c>RE::MemoryManager::Deallocate(void *, bool)</c></summary>
    public void Deallocate(nint mem, bool alignmentRequired) =>
        Bindings.MemoryManager.Deallocate(Handle, mem, alignmentRequired);

    /// <summary><c>RE::MemoryManager::GetSingleton()</c></summary>
    public static MemoryManager GetSingleton()
    {
        var result = Bindings.MemoryManager.GetSingleton();
        return new MemoryManager(result);
    }

    /// <summary><c>RE::MemoryManager::GetThreadScrapHeap()</c></summary>
    public ScrapHeap? GetThreadScrapHeap()
    {
        var result = Bindings.MemoryManager.GetThreadScrapHeap(Handle);
        return ShareLifetime(ScrapHeap.FromHandle(result));
    }

    /// <summary><c>RE::MemoryManager::Reallocate(void *, unsigned long long, unsigned int, bool)</c></summary>
    public nint Reallocate(nint oldMem, ulong newSize, uint alignment, bool alignmentRequired) =>
        Bindings.MemoryManager.Reallocate(Handle, oldMem, newSize, alignment, alignmentRequired);

    /// <summary><c>RE::MemoryManager::RegisterMemoryManager()</c></summary>
    public void RegisterMemoryManager() =>
        Bindings.MemoryManager.RegisterMemoryManager(Handle);
}
