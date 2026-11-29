namespace F4Forge.Runtime;

using F4Forge.Bridge;
using F4Forge.Settings;

/// <summary>Operations on <c>CommonLibF4 global functions</c>.</summary>
public static class GlobalFunctions
{
    /// <summary><c>RE::GetEntry(RE::BSStringPool::Entry *&amp;, const char *, bool)</c></summary>
    public static void GetEntryOverloadbb5652332be73865(nint result, nint @string, bool caseSensitive) =>
        Bindings.GlobalFunctions.GetEntryOverloadbb5652332be73865(result, @string, caseSensitive);

    /// <summary><c>RE::GetEntry(RE::BSStringPool::Entry *&amp;, const wchar_t *, bool)</c></summary>
    public static void GetEntryOverloadccfd7b55e530873b(nint result, nint @string, bool caseSensitive) =>
        Bindings.GlobalFunctions.GetEntryOverloadccfd7b55e530873b(result, @string, caseSensitive);

    /// <summary><c>RE::GetINISetting(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;)</c></summary>
    public static Setting? GetINISetting(nint name)
    {
        var result = Bindings.GlobalFunctions.GetINISetting(name);
        return Setting.FromHandle(result);
    }

    /// <summary><c>RE::IsPlayerInDialogue()</c></summary>
    public static bool IsPlayerInDialogue() =>
        Bindings.GlobalFunctions.IsPlayerInDialogue();

    /// <summary><c>RE::NiFree(void *)</c></summary>
    public static void NiFree(nint ptr) =>
        Bindings.GlobalFunctions.NiFree(ptr);

    /// <summary><c>RE::NiMalloc(unsigned long long)</c></summary>
    public static nint NiMalloc(ulong num) =>
        Bindings.GlobalFunctions.NiMalloc(num);

    /// <summary><c>RE::RTDynamicCast(void *, int, void *, void *, int)</c></summary>
    public static nint RTDynamicCast(nint inptr, int vfDelta, nint srcType, nint targetType, int isReference) =>
        Bindings.GlobalFunctions.RTDynamicCast(inptr, vfDelta, srcType, targetType, isReference);

    /// <summary><c>RE::aligned_alloc(unsigned long long, unsigned long long)</c></summary>
    public static nint AlignedAlloc(ulong alignment, ulong size) =>
        Bindings.GlobalFunctions.AlignedAlloc(alignment, size);

    /// <summary><c>RE::aligned_free(void *)</c></summary>
    public static void AlignedFree(nint ptr) =>
        Bindings.GlobalFunctions.AlignedFree(ptr);

    /// <summary><c>RE::aligned_realloc(void *, unsigned long long, unsigned long long)</c></summary>
    public static nint AlignedRealloc(nint ptr, ulong alignment, ulong newSize) =>
        Bindings.GlobalFunctions.AlignedRealloc(ptr, alignment, newSize);

    /// <summary><c>RE::calloc(unsigned long long, unsigned long long)</c></summary>
    public static nint Calloc(ulong num, ulong size) =>
        Bindings.GlobalFunctions.Calloc(num, size);

    /// <summary><c>RE::free(void *)</c></summary>
    public static void Free(nint ptr) =>
        Bindings.GlobalFunctions.Free(ptr);

    /// <summary><c>RE::malloc(unsigned long long)</c></summary>
    public static nint Malloc(ulong size) =>
        Bindings.GlobalFunctions.Malloc(size);

    /// <summary><c>RE::realloc(void *, unsigned long long)</c></summary>
    public static nint Realloc(nint ptr, ulong newSize) =>
        Bindings.GlobalFunctions.Realloc(ptr, newSize);
}
