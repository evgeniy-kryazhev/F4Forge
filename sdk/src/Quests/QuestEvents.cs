namespace F4Forge.Quests;

using F4Forge.Bridge;

/// <summary>Notifications delivered synchronously by the attached native event sources.</summary>
public static class QuestEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.PlayerCharacterQuestEventEvent> PlayerCharacterQuestHandlers =
        new(SourceEvents.PlayerCharacterQuestEventEvent.Name);

    /// <summary>Raised for <c>PlayerCharacterQuestEvent::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerCharacterQuest"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.PlayerCharacterQuestEventEvent> OnPlayerCharacterQuest
    {
        add => PlayerCharacterQuestHandlers.Add(value);
        remove => PlayerCharacterQuestHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::PlayerCharacterQuestEvent::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerCharacterQuest(nint source) =>
        SourceEvents.PlayerCharacterQuestEventEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESQuestEventEvent> QuestHandlers =
        new(SourceEvents.TESQuestEventEvent.Name);

    /// <summary>Raised for <c>TESQuestEvent::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveQuest"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESQuestEventEvent> OnQuest
    {
        add => QuestHandlers.Add(value);
        remove => QuestHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESQuestEvent::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveQuest(nint source) =>
        SourceEvents.TESQuestEventEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESQuestInitEvent> QuestInitHandlers =
        new(SourceEvents.TESQuestInitEvent.Name);

    /// <summary>Raised for <c>TESQuestInitEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveQuestInit"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESQuestInitEvent> OnQuestInit
    {
        add => QuestInitHandlers.Add(value);
        remove => QuestInitHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESQuestInitEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveQuestInit(nint source) =>
        SourceEvents.TESQuestInitEvent.ObserveSource(source);
}
