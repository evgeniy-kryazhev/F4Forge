namespace F4Forge.Magic;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::TESMagicEffectApplyEvent</c>.</summary>
public static class TESMagicEffectApplyEvent
{
    /// <summary><c>RE::TESMagicEffectApplyEvent::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.TESMagicEffectApplyEvent.GetEventSource();
}
