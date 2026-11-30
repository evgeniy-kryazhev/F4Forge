namespace F4Forge.Pipboy;

using F4Forge.Bridge;

public static partial class PipboyEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.ConditionBoyEvent> ConditionBoyHandlers =
        new(SourceEvents.ConditionBoyEvent.Name);

    /// <summary>Raised for <c>ConditionBoyEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveConditionBoy"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.ConditionBoyEvent> OnConditionBoy
    {
        add => ConditionBoyHandlers.Add(value);
        remove => ConditionBoyHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::ConditionBoyEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveConditionBoy(nint source) =>
        SourceEvents.ConditionBoyEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.HolotapeStateChangedEvent> HolotapeStateChangedHandlers =
        new(SourceEvents.HolotapeStateChangedEvent.Name);

    /// <summary>Raised for <c>HolotapeStateChanged::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveHolotapeStateChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.HolotapeStateChangedEvent> OnHolotapeStateChanged
    {
        add => HolotapeStateChangedHandlers.Add(value);
        remove => HolotapeStateChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::HolotapeStateChanged::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveHolotapeStateChanged(nint source) =>
        SourceEvents.HolotapeStateChangedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.RadioManagerPipboyFrequencyDetectionEvent> FrequencyDetectionHandlers =
        new(SourceEvents.RadioManagerPipboyFrequencyDetectionEvent.Name);

    /// <summary>Raised for <c>RadioManager::PipboyFrequencyDetectionEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveFrequencyDetection"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.RadioManagerPipboyFrequencyDetectionEvent> OnFrequencyDetection
    {
        add => FrequencyDetectionHandlers.Add(value);
        remove => FrequencyDetectionHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::RadioManager::PipboyFrequencyDetectionEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveFrequencyDetection(nint source) =>
        SourceEvents.RadioManagerPipboyFrequencyDetectionEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.RadioManagerPipboyRadioTuningEvent> RadioTuningHandlers =
        new(SourceEvents.RadioManagerPipboyRadioTuningEvent.Name);

    /// <summary>Raised for <c>RadioManager::PipboyRadioTuningEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveRadioTuning"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.RadioManagerPipboyRadioTuningEvent> OnRadioTuning
    {
        add => RadioTuningHandlers.Add(value);
        remove => RadioTuningHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::RadioManager::PipboyRadioTuningEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveRadioTuning(nint source) =>
        SourceEvents.RadioManagerPipboyRadioTuningEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.RadioManagerPipboyTransmitterDetectionEvent> TransmitterDetectionHandlers =
        new(SourceEvents.RadioManagerPipboyTransmitterDetectionEvent.Name);

    /// <summary>Raised for <c>RadioManager::PipboyTransmitterDetectionEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveTransmitterDetection"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.RadioManagerPipboyTransmitterDetectionEvent> OnTransmitterDetection
    {
        add => TransmitterDetectionHandlers.Add(value);
        remove => TransmitterDetectionHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::RadioManager::PipboyTransmitterDetectionEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveTransmitterDetection(nint source) =>
        SourceEvents.RadioManagerPipboyTransmitterDetectionEvent.ObserveSource(source);
}
