namespace F4Forge.Scaleform.Threading;

using F4Forge.Bridge;

/// <summary>Operations from <c>Scaleform</c>.</summary>
public static class ScaleformThreads
{
    /// <summary><c>Scaleform::GetCurrentThreadId()</c></summary>
    public static nint GetCurrentThreadId() =>
        Bindings.Scaleform.GlobalFunctions.GetCurrentThreadId();
}
