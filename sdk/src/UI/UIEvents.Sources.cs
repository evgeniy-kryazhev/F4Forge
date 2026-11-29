namespace F4Forge.UI;

using F4Forge.Bridge;

public static partial class UIEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.ChargenCharacterUpdateEvent> ChargenCharacterUpdateHandlers =
        new(SourceEvents.ChargenCharacterUpdateEvent.Name);

    /// <summary>Raised for <c>ChargenCharacterUpdateEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveChargenCharacterUpdate"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.ChargenCharacterUpdateEvent> OnChargenCharacterUpdate
    {
        add => ChargenCharacterUpdateHandlers.Add(value);
        remove => ChargenCharacterUpdateHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::ChargenCharacterUpdateEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveChargenCharacterUpdate(nint source) =>
        SourceEvents.ChargenCharacterUpdateEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.QueueSurvivalBumpDownMessage> QueueSurvivalBumpDownMessageHandlers =
        new(SourceEvents.QueueSurvivalBumpDownMessage.Name);

    /// <summary>Raised for <c>QueueSurvivalBumpDownMessage</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveQueueSurvivalBumpDownMessage"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.QueueSurvivalBumpDownMessage> OnQueueSurvivalBumpDownMessage
    {
        add => QueueSurvivalBumpDownMessageHandlers.Add(value);
        remove => QueueSurvivalBumpDownMessageHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::QueueSurvivalBumpDownMessage&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveQueueSurvivalBumpDownMessage(nint source) =>
        SourceEvents.QueueSurvivalBumpDownMessage.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.RequestHUDModesEvent> RequestHUDModesHandlers =
        new(SourceEvents.RequestHUDModesEvent.Name);

    /// <summary>Raised for <c>RequestHUDModesEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveRequestHUDModes"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.RequestHUDModesEvent> OnRequestHUDModes
    {
        add => RequestHUDModesHandlers.Add(value);
        remove => RequestHUDModesHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::RequestHUDModesEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveRequestHUDModes(nint source) =>
        SourceEvents.RequestHUDModesEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.SPECIALMenuEventNameChangedEvent> SPECIALMenuNameChangedHandlers =
        new(SourceEvents.SPECIALMenuEventNameChangedEvent.Name);

    /// <summary>Raised for <c>SPECIALMenuEvent::NameChangedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveSPECIALMenuNameChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.SPECIALMenuEventNameChangedEvent> OnSPECIALMenuNameChanged
    {
        add => SPECIALMenuNameChangedHandlers.Add(value);
        remove => SPECIALMenuNameChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::SPECIALMenuEvent::NameChangedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveSPECIALMenuNameChanged(nint source) =>
        SourceEvents.SPECIALMenuEventNameChangedEvent.ObserveSource(source);
}
