namespace F4Forge.World;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TerminalHacked</c>.</summary>
public static class TerminalHacked
{
    /// <summary><c>RE::TerminalHacked::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TerminalHacked.GetEventSource();
}
