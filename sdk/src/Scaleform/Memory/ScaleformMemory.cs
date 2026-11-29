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
        Bindings.Scaleform.Memory.AllocOverloadb947e8c1cbf42521(size, info);

    /// <summary><c>Scaleform::Memory::Alloc(unsigned long long, unsigned long long)</c></summary>
    public static nint Alloc(ulong size, ulong align) =>
        Bindings.Scaleform.Memory.AllocOverloadd38887b05853b51a(size, align);

    /// <summary><c>Scaleform::Memory::Alloc(unsigned long long, unsigned long long, const Scaleform::AllocInfo &amp;)</c></summary>
    public static nint Alloc(ulong size, ulong align, nint info) =>
        Bindings.Scaleform.Memory.AllocOverload9fb8b22522d5e958(size, align, info);

    /// <summary><c>Scaleform::Memory::AllocAutoHeap(const void *, unsigned long long)</c></summary>
    public static nint AllocAutoHeap(nint ptr, ulong size) =>
        Bindings.Scaleform.Memory.AllocAutoHeapOverload4f05b5a4b199923d(ptr, size);

    /// <summary><c>Scaleform::Memory::AllocAutoHeap(const void *, unsigned long long, const Scaleform::AllocInfo &amp;)</c></summary>
    public static nint AllocAutoHeap(nint ptr, ulong size, nint info) =>
        Bindings.Scaleform.Memory.AllocAutoHeapOverload6f9551f8f9f4949b(ptr, size, info);

    /// <summary><c>Scaleform::Memory::AllocAutoHeap(const void *, unsigned long long, unsigned long long)</c></summary>
    public static nint AllocAutoHeap(nint ptr, ulong size, ulong align) =>
        Bindings.Scaleform.Memory.AllocAutoHeapOverload755b2d22973bdea0(ptr, size, align);

    /// <summary><c>Scaleform::Memory::AllocAutoHeap(const void *, unsigned long long, unsigned long long, const Scaleform::AllocInfo &amp;)</c></summary>
    public static nint AllocAutoHeap(nint ptr, ulong size, ulong align, nint info) =>
        Bindings.Scaleform.Memory.AllocAutoHeapOverloadd336a1ebf43073e2(ptr, size, align, info);

    /// <summary><c>Scaleform::Memory::AllocInHeap(Scaleform::MemoryHeap *, unsigned long long)</c></summary>
    public static nint AllocInHeap(MemoryHeap? heap, ulong size) =>
        Bindings.Scaleform.Memory.AllocInHeapOverloaddebb03ff21f2346f(heap?.Handle ?? 0, size);

    /// <summary><c>Scaleform::Memory::AllocInHeap(Scaleform::MemoryHeap *, unsigned long long, const Scaleform::AllocInfo &amp;)</c></summary>
    public static nint AllocInHeap(MemoryHeap? heap, ulong size, nint info) =>
        Bindings.Scaleform.Memory.AllocInHeapOverload6e09493cc32d3219(heap?.Handle ?? 0, size, info);

    /// <summary><c>Scaleform::Memory::AllocInHeap(Scaleform::MemoryHeap *, unsigned long long, unsigned long long)</c></summary>
    public static nint AllocInHeap(MemoryHeap? heap, ulong size, ulong align) =>
        Bindings.Scaleform.Memory.AllocInHeapOverload2905082154bb0712(heap?.Handle ?? 0, size, align);

    /// <summary><c>Scaleform::Memory::AllocInHeap(Scaleform::MemoryHeap *, unsigned long long, unsigned long long, const Scaleform::AllocInfo &amp;)</c></summary>
    public static nint AllocInHeap(MemoryHeap? heap, ulong size, ulong align, nint info) =>
        Bindings.Scaleform.Memory.AllocInHeapOverload8ba2490f5ad35db0(heap?.Handle ?? 0, size, align, info);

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
