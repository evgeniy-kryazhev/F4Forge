namespace F4Forge.World;

using F4Forge.Bridge;

public static partial class WorldEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.BGSLocationLoadedEvent> LocationLoadedHandlers =
        new(SourceEvents.BGSLocationLoadedEvent.Name);

    /// <summary>Raised for <c>BGSLocationLoadedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveLocationLoaded"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSLocationLoadedEvent> OnLocationLoaded
    {
        add => LocationLoadedHandlers.Add(value);
        remove => LocationLoadedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSLocationLoadedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveLocationLoaded(nint source) =>
        SourceEvents.BGSLocationLoadedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.CustomMarkerUpdateEvent> CustomMarkerUpdateHandlers =
        new(SourceEvents.CustomMarkerUpdateEvent.Name);

    /// <summary>Raised for <c>CustomMarkerUpdate::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveCustomMarkerUpdate"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.CustomMarkerUpdateEvent> OnCustomMarkerUpdate
    {
        add => CustomMarkerUpdateHandlers.Add(value);
        remove => CustomMarkerUpdateHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::CustomMarkerUpdate::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveCustomMarkerUpdate(nint source) =>
        SourceEvents.CustomMarkerUpdateEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.LocalMapCameraUpdateEvent> LocalMapCameraUpdateHandlers =
        new(SourceEvents.LocalMapCameraUpdateEvent.Name);

    /// <summary>Raised for <c>LocalMapCameraUpdate::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveLocalMapCameraUpdate"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.LocalMapCameraUpdateEvent> OnLocalMapCameraUpdate
    {
        add => LocalMapCameraUpdateHandlers.Add(value);
        remove => LocalMapCameraUpdateHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::LocalMapCameraUpdate::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveLocalMapCameraUpdate(nint source) =>
        SourceEvents.LocalMapCameraUpdateEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.LocationMarkerArrayUpdateEvent> LocationMarkerArrayUpdateHandlers =
        new(SourceEvents.LocationMarkerArrayUpdateEvent.Name);

    /// <summary>Raised for <c>LocationMarkerArrayUpdate::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveLocationMarkerArrayUpdate"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.LocationMarkerArrayUpdateEvent> OnLocationMarkerArrayUpdate
    {
        add => LocationMarkerArrayUpdateHandlers.Add(value);
        remove => LocationMarkerArrayUpdateHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::LocationMarkerArrayUpdate::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveLocationMarkerArrayUpdate(nint source) =>
        SourceEvents.LocationMarkerArrayUpdateEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESDestructionStageChangedEvent> DestructionStageChangedHandlers =
        new(SourceEvents.TESDestructionStageChangedEvent.Name);

    /// <summary>Raised for <c>TESDestructionStageChangedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveDestructionStageChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESDestructionStageChangedEvent> OnDestructionStageChanged
    {
        add => DestructionStageChangedHandlers.Add(value);
        remove => DestructionStageChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESDestructionStageChangedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveDestructionStageChanged(nint source) =>
        SourceEvents.TESDestructionStageChangedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESExitFurnitureEvent> ExitFurnitureHandlers =
        new(SourceEvents.TESExitFurnitureEvent.Name);

    /// <summary>Raised for <c>TESExitFurnitureEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveExitFurniture"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESExitFurnitureEvent> OnExitFurniture
    {
        add => ExitFurnitureHandlers.Add(value);
        remove => ExitFurnitureHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESExitFurnitureEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveExitFurniture(nint source) =>
        SourceEvents.TESExitFurnitureEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESGrabReleaseEvent> GrabReleaseHandlers =
        new(SourceEvents.TESGrabReleaseEvent.Name);

    /// <summary>Raised for <c>TESGrabReleaseEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveGrabRelease"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESGrabReleaseEvent> OnGrabRelease
    {
        add => GrabReleaseHandlers.Add(value);
        remove => GrabReleaseHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESGrabReleaseEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveGrabRelease(nint source) =>
        SourceEvents.TESGrabReleaseEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESLockChangedEvent> LockChangedHandlers =
        new(SourceEvents.TESLockChangedEvent.Name);

    /// <summary>Raised for <c>TESLockChangedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveLockChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESLockChangedEvent> OnLockChanged
    {
        add => LockChangedHandlers.Add(value);
        remove => LockChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESLockChangedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveLockChanged(nint source) =>
        SourceEvents.TESLockChangedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESObjectREFRTranslationEvent> ObjectREFRTranslationHandlers =
        new(SourceEvents.TESObjectREFRTranslationEvent.Name);

    /// <summary>Raised for <c>TESObjectREFRTranslationEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveObjectREFRTranslation"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESObjectREFRTranslationEvent> OnObjectREFRTranslation
    {
        add => ObjectREFRTranslationHandlers.Add(value);
        remove => ObjectREFRTranslationHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESObjectREFRTranslationEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveObjectREFRTranslation(nint source) =>
        SourceEvents.TESObjectREFRTranslationEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESOpenCloseEvent> OpenCloseHandlers =
        new(SourceEvents.TESOpenCloseEvent.Name);

    /// <summary>Raised for <c>TESOpenCloseEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveOpenClose"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESOpenCloseEvent> OnOpenClose
    {
        add => OpenCloseHandlers.Add(value);
        remove => OpenCloseHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESOpenCloseEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveOpenClose(nint source) =>
        SourceEvents.TESOpenCloseEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESResetEvent> ResetHandlers =
        new(SourceEvents.TESResetEvent.Name);

    /// <summary>Raised for <c>TESResetEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveReset"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESResetEvent> OnReset
    {
        add => ResetHandlers.Add(value);
        remove => ResetHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESResetEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveReset(nint source) =>
        SourceEvents.TESResetEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESTriggerEnterEvent> TriggerEnterHandlers =
        new(SourceEvents.TESTriggerEnterEvent.Name);

    /// <summary>Raised for <c>TESTriggerEnterEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveTriggerEnter"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESTriggerEnterEvent> OnTriggerEnter
    {
        add => TriggerEnterHandlers.Add(value);
        remove => TriggerEnterHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESTriggerEnterEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveTriggerEnter(nint source) =>
        SourceEvents.TESTriggerEnterEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESTriggerLeaveEvent> TriggerLeaveHandlers =
        new(SourceEvents.TESTriggerLeaveEvent.Name);

    /// <summary>Raised for <c>TESTriggerLeaveEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveTriggerLeave"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESTriggerLeaveEvent> OnTriggerLeave
    {
        add => TriggerLeaveHandlers.Add(value);
        remove => TriggerLeaveHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESTriggerLeaveEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveTriggerLeave(nint source) =>
        SourceEvents.TESTriggerLeaveEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TravelMarkerStateChangeEvent> TravelMarkerStateChangeHandlers =
        new(SourceEvents.TravelMarkerStateChangeEvent.Name);

    /// <summary>Raised for <c>TravelMarkerStateChange::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveTravelMarkerStateChange"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TravelMarkerStateChangeEvent> OnTravelMarkerStateChange
    {
        add => TravelMarkerStateChangeHandlers.Add(value);
        remove => TravelMarkerStateChangeHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TravelMarkerStateChange::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveTravelMarkerStateChange(nint source) =>
        SourceEvents.TravelMarkerStateChangeEvent.ObserveSource(source);
}
