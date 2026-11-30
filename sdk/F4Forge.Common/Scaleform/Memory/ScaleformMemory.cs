namespace F4Forge.Scaleform.Memory;

using F4Forge.Bridge;

/// <summary>Operations from <c>Scaleform::Memory</c>.</summary>
public static class ScaleformMemory
{
    /// <summary><c>Scaleform::Memory::Alloc(unsigned long long)</c></summary>
    public static nint Alloc(ulong size) =>
        Bindings.Scaleform.Memory.AllocOverloadb3ecf8f87735bbf7(size);

    /// <summary><c>Scaleform::Memory::Alloc(unsigned long long, const Scaleform::AllocInfo &amp;)</c></summary>
    public static nint Alloc(ulong size, nint info) =>
        Bindings.Scaleform.Memory.AllocOverloadefa9180654b1d0c1(size, info);

    /// <summary><c>Scaleform::Memory::Alloc(unsigned long long, unsigned long long)</c></summary>
    public static nint Alloc(ulong size, ulong align) =>
        Bindings.Scaleform.Memory.AllocOverloadd38887b05853b51a(size, align);

    /// <summary><c>Scaleform::Memory::Alloc(unsigned long long, unsigned long long, const Scaleform::AllocInfo &amp;)</c></summary>
    public static nint Alloc(ulong size, ulong align, nint info) =>
        Bindings.Scaleform.Memory.AllocOverload9068b17a0166346(size, align, info);

    /// <summary><c>Scaleform::Memory::AllocAutoHeap(const void *, unsigned long long)</c></summary>
    public static nint AllocAutoHeap(nint ptr, ulong size) =>
        Bindings.Scaleform.Memory.AllocAutoHeapOverload92b33a1e56f0c36b(ptr, size);

    /// <summary><c>Scaleform::Memory::AllocAutoHeap(const void *, unsigned long long, const Scaleform::AllocInfo &amp;)</c></summary>
    public static nint AllocAutoHeap(nint ptr, ulong size, nint info) =>
        Bindings.Scaleform.Memory.AllocAutoHeapOverload9ae7975ed0db974d(ptr, size, info);

    /// <summary><c>Scaleform::Memory::AllocAutoHeap(const void *, unsigned long long, unsigned long long)</c></summary>
    public static nint AllocAutoHeap(nint ptr, ulong size, ulong align) =>
        Bindings.Scaleform.Memory.AllocAutoHeapOverload78ff0dc670165dd6(ptr, size, align);

    /// <summary><c>Scaleform::Memory::AllocAutoHeap(const void *, unsigned long long, unsigned long long, const Scaleform::AllocInfo &amp;)</c></summary>
    public static nint AllocAutoHeap(nint ptr, ulong size, ulong align, nint info) =>
        Bindings.Scaleform.Memory.AllocAutoHeapOverloadc1f7610e1afaa48a(ptr, size, align, info);

    /// <summary><c>Scaleform::Memory::AllocInHeap(Scaleform::MemoryHeap *, unsigned long long)</c></summary>
    public static nint AllocInHeap(MemoryHeap? heap, ulong size) =>
        Bindings.Scaleform.Memory.AllocInHeapOverload69b69eb0c61631(heap?.Handle ?? 0, size);

    /// <summary><c>Scaleform::Memory::AllocInHeap(Scaleform::MemoryHeap *, unsigned long long, const Scaleform::AllocInfo &amp;)</c></summary>
    public static nint AllocInHeap(MemoryHeap? heap, ulong size, nint info) =>
        Bindings.Scaleform.Memory.AllocInHeapOverloadc1439f2cfc26f4eb(heap?.Handle ?? 0, size, info);

    /// <summary><c>Scaleform::Memory::AllocInHeap(Scaleform::MemoryHeap *, unsigned long long, unsigned long long)</c></summary>
    public static nint AllocInHeap(MemoryHeap? heap, ulong size, ulong align) =>
        Bindings.Scaleform.Memory.AllocInHeapOverloadb07c2f1f977f742c(heap?.Handle ?? 0, size, align);

    /// <summary><c>Scaleform::Memory::AllocInHeap(Scaleform::MemoryHeap *, unsigned long long, unsigned long long, const Scaleform::AllocInfo &amp;)</c></summary>
    public static nint AllocInHeap(MemoryHeap? heap, ulong size, ulong align, nint info) =>
        Bindings.Scaleform.Memory.AllocInHeapOverloadf296c2521be26328(heap?.Handle ?? 0, size, align, info);

    /// <summary><c>Scaleform::Memory::ArenaIsEmpty(unsigned long long)</c></summary>
    public static bool ArenaIsEmpty(ulong arena) =>
        Bindings.Scaleform.Memory.ArenaIsEmpty(arena);

    /// <summary><c>Scaleform::Memory::CreateArena(unsigned long long, Scaleform::SysAllocPaged *)</c></summary>
    public static void CreateArena(ulong arena, SysAllocPaged? sysAlloc) =>
        Bindings.Scaleform.Memory.CreateArena(arena, sysAlloc?.Handle ?? 0);

    /// <summary><c>Scaleform::Memory::DestroyArena(unsigned long long)</c></summary>
    public static void DestroyArena(ulong arena) =>
        Bindings.Scaleform.Memory.DestroyArena(arena);

    /// <summary><c>Scaleform::Memory::Free(void *)</c></summary>
    public static void Free(nint ptr) =>
        Bindings.Scaleform.Memory.Free(ptr);

    /// <summary><c>Scaleform::Memory::GetGlobalHeap()</c></summary>
    public static MemoryHeap? GetGlobalHeap() =>
        MemoryHeap.FromHandle(Bindings.Scaleform.Memory.GetGlobalHeap());

    /// <summary><c>Scaleform::Memory::GetHeapByAddress(const void *)</c></summary>
    public static MemoryHeap? GetHeapByAddress(nint ptr) =>
        MemoryHeap.FromHandle(Bindings.Scaleform.Memory.GetHeapByAddress(ptr));

    /// <summary><c>Scaleform::Memory::Realloc(void *, unsigned long long)</c></summary>
    public static nint Realloc(nint ptr, ulong newSize) =>
        Bindings.Scaleform.Memory.Realloc(ptr, newSize);

    /// <summary><c>Scaleform::Memory::SetGlobalHeap(Scaleform::MemoryHeap *)</c></summary>
    public static void SetGlobalHeap(MemoryHeap? heap) =>
        Bindings.Scaleform.Memory.SetGlobalHeap(heap?.Handle ?? 0);
}
