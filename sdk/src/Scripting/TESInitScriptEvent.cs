namespace F4Forge.Scripting;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TESInitScriptEvent</c>.</summary>
public static class TESInitScriptEvent
{
    /// <summary><c>RE::TESInitScriptEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESInitScriptEvent.GetEventSource();
}
