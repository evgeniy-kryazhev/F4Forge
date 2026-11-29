namespace F4Forge.Scaleform.Memory;

using F4Forge.Bridge;

/// <summary>Operations from <c>Scaleform</c>.</summary>
public static class ScaleformAllocator
{
    /// <summary><c>Scaleform::aligned_alloc(unsigned long long, unsigned long long)</c></summary>
    public static nint AlignedAlloc(ulong alignment, ulong size) =>
        Bindings.Scaleform.GlobalFunctions.AlignedAlloc(alignment, size);

    /// <summary><c>Scaleform::calloc(unsigned long long, unsigned long long)</c></summary>
    public static nint Calloc(ulong num, ulong size) =>
        Bindings.Scaleform.GlobalFunctions.Calloc(num, size);

    /// <summary><c>Scaleform::free(void *)</c></summary>
    public static void Free(nint ptr) =>
        Bindings.Scaleform.GlobalFunctions.Free(ptr);

    /// <summary><c>Scaleform::malloc(unsigned long long)</c></summary>
    public static nint Malloc(ulong size) =>
        Bindings.Scaleform.GlobalFunctions.Malloc(size);

    /// <summary><c>Scaleform::realloc(void *, unsigned long long)</c></summary>
    public static nint Realloc(nint ptr, ulong newSize) =>
        Bindings.Scaleform.GlobalFunctions.Realloc(ptr, newSize);
}
