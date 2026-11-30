namespace F4Forge.Magic;

using F4Forge.Bridge;

/// <summary>Notifications delivered synchronously by the attached native event sources.</summary>
public static class MagicEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.PlayerActiveEffectChangedEvent> PlayerActiveEffectChangedHandlers =
        new(SourceEvents.PlayerActiveEffectChangedEvent.Name);

    /// <summary>Raised for <c>PlayerActiveEffectChanged::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerActiveEffectChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.PlayerActiveEffectChangedEvent> OnPlayerActiveEffectChanged
    {
        add => PlayerActiveEffectChangedHandlers.Add(value);
        remove => PlayerActiveEffectChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::PlayerActiveEffectChanged::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerActiveEffectChanged(nint source) =>
        SourceEvents.PlayerActiveEffectChangedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESActiveEffectApplyRemoveEvent> ActiveEffectApplyRemoveHandlers =
        new(SourceEvents.TESActiveEffectApplyRemoveEvent.Name);

    /// <summary>Raised for <c>TESActiveEffectApplyRemoveEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveActiveEffectApplyRemove"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESActiveEffectApplyRemoveEvent> OnActiveEffectApplyRemove
    {
        add => ActiveEffectApplyRemoveHandlers.Add(value);
        remove => ActiveEffectApplyRemoveHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESActiveEffectApplyRemoveEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveActiveEffectApplyRemove(nint source) =>
        SourceEvents.TESActiveEffectApplyRemoveEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESSpellCastEvent> SpellCastHandlers =
        new(SourceEvents.TESSpellCastEvent.Name);

    /// <summary>Raised for <c>TESSpellCastEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveSpellCast"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESSpellCastEvent> OnSpellCast
    {
        add => SpellCastHandlers.Add(value);
        remove => SpellCastHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESSpellCastEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveSpellCast(nint source) =>
        SourceEvents.TESSpellCastEvent.ObserveSource(source);
}
