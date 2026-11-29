namespace F4Forge.F4SE.Memory;

using F4Forge.Bridge;

/// <summary>Operations from <c>F4SE</c>.</summary>
public static class Trampolines
{
    /// <summary><c>F4SE::AllocTrampoline(unsigned long long)</c></summary>
    public static void AllocTrampoline(ulong size) =>
        Bindings.F4SE.GlobalFunctions.AllocTrampoline(size);

    /// <summary><c>F4SE::GetTrampoline()</c></summary>
    public static nint GetTrampoline() =>
        Bindings.F4SE.GlobalFunctions.GetTrampoline();
}
