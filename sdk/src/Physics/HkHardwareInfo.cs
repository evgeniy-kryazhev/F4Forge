namespace F4Forge.Physics;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::hkHardwareInfo</c>.</summary>
public static class HkHardwareInfo
{
    /// <summary><c>RE::hkHardwareInfo::CalcNumHardwareThreads()</c></summary>
    public static int CalcNumHardwareThreads() =>
        Bindings.HkHardwareInfo.CalcNumHardwareThreads();
}
