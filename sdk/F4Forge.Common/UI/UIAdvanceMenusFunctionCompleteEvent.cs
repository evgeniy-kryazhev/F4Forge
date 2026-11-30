namespace F4Forge.UI;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::UIAdvanceMenusFunctionCompleteEvent</c>.</summary>
public static class UIAdvanceMenusFunctionCompleteEvent
{
    /// <summary><c>RE::UIAdvanceMenusFunctionCompleteEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.UIAdvanceMenusFunctionCompleteEvent.GetEventSource();
}
