namespace F4Forge.Workshops;

using F4Forge.Bridge;

/// <summary>Notifications delivered synchronously by the attached native event sources.</summary>
public static class WorkshopEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.BGSOnPlayerUseWorkBenchEvent> PlayerUseWorkBenchHandlers =
        new(SourceEvents.BGSOnPlayerUseWorkBenchEvent.Name);

    /// <summary>Raised for <c>BGSOnPlayerUseWorkBenchEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerUseWorkBench"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSOnPlayerUseWorkBenchEvent> OnPlayerUseWorkBench
    {
        add => PlayerUseWorkBenchHandlers.Add(value);
        remove => PlayerUseWorkBenchHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSOnPlayerUseWorkBenchEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerUseWorkBench(nint source) =>
        SourceEvents.BGSOnPlayerUseWorkBenchEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WorkshopBuildableAreaEvent> WorkshopBuildableAreaHandlers =
        new(SourceEvents.WorkshopBuildableAreaEvent.Name);

    /// <summary>Raised for <c>Workshop::BuildableAreaEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWorkshopBuildableArea"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WorkshopBuildableAreaEvent> OnWorkshopBuildableArea
    {
        add => WorkshopBuildableAreaHandlers.Add(value);
        remove => WorkshopBuildableAreaHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::Workshop::BuildableAreaEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWorkshopBuildableArea(nint source) =>
        SourceEvents.WorkshopBuildableAreaEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WorkshopItemDestroyedEvent> WorkshopItemDestroyedHandlers =
        new(SourceEvents.WorkshopItemDestroyedEvent.Name);

    /// <summary>Raised for <c>Workshop::ItemDestroyedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWorkshopItemDestroyed"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WorkshopItemDestroyedEvent> OnWorkshopItemDestroyed
    {
        add => WorkshopItemDestroyedHandlers.Add(value);
        remove => WorkshopItemDestroyedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::Workshop::ItemDestroyedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWorkshopItemDestroyed(nint source) =>
        SourceEvents.WorkshopItemDestroyedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WorkshopItemGrabbedEvent> WorkshopItemGrabbedHandlers =
        new(SourceEvents.WorkshopItemGrabbedEvent.Name);

    /// <summary>Raised for <c>Workshop::ItemGrabbedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWorkshopItemGrabbed"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WorkshopItemGrabbedEvent> OnWorkshopItemGrabbed
    {
        add => WorkshopItemGrabbedHandlers.Add(value);
        remove => WorkshopItemGrabbedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::Workshop::ItemGrabbedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWorkshopItemGrabbed(nint source) =>
        SourceEvents.WorkshopItemGrabbedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WorkshopItemMovedEvent> WorkshopItemMovedHandlers =
        new(SourceEvents.WorkshopItemMovedEvent.Name);

    /// <summary>Raised for <c>Workshop::ItemMovedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWorkshopItemMoved"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WorkshopItemMovedEvent> OnWorkshopItemMoved
    {
        add => WorkshopItemMovedHandlers.Add(value);
        remove => WorkshopItemMovedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::Workshop::ItemMovedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWorkshopItemMoved(nint source) =>
        SourceEvents.WorkshopItemMovedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WorkshopItemPlacedEvent> WorkshopItemPlacedHandlers =
        new(SourceEvents.WorkshopItemPlacedEvent.Name);

    /// <summary>Raised for <c>Workshop::ItemPlacedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWorkshopItemPlaced"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WorkshopItemPlacedEvent> OnWorkshopItemPlaced
    {
        add => WorkshopItemPlacedHandlers.Add(value);
        remove => WorkshopItemPlacedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::Workshop::ItemPlacedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWorkshopItemPlaced(nint source) =>
        SourceEvents.WorkshopItemPlacedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WorkshopItemRepairedEvent> WorkshopItemRepairedHandlers =
        new(SourceEvents.WorkshopItemRepairedEvent.Name);

    /// <summary>Raised for <c>Workshop::ItemRepairedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWorkshopItemRepaired"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WorkshopItemRepairedEvent> OnWorkshopItemRepaired
    {
        add => WorkshopItemRepairedHandlers.Add(value);
        remove => WorkshopItemRepairedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::Workshop::ItemRepairedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWorkshopItemRepaired(nint source) =>
        SourceEvents.WorkshopItemRepairedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WorkshopPlacementStatusEvent> WorkshopPlacementStatusHandlers =
        new(SourceEvents.WorkshopPlacementStatusEvent.Name);

    /// <summary>Raised for <c>Workshop::PlacementStatusEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWorkshopPlacementStatus"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WorkshopPlacementStatusEvent> OnWorkshopPlacementStatus
    {
        add => WorkshopPlacementStatusHandlers.Add(value);
        remove => WorkshopPlacementStatusHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::Workshop::PlacementStatusEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWorkshopPlacementStatus(nint source) =>
        SourceEvents.WorkshopPlacementStatusEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WorkshopPowerOffEvent> WorkshopPowerOffHandlers =
        new(SourceEvents.WorkshopPowerOffEvent.Name);

    /// <summary>Raised for <c>Workshop::PowerOffEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWorkshopPowerOff"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WorkshopPowerOffEvent> OnWorkshopPowerOff
    {
        add => WorkshopPowerOffHandlers.Add(value);
        remove => WorkshopPowerOffHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::Workshop::PowerOffEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWorkshopPowerOff(nint source) =>
        SourceEvents.WorkshopPowerOffEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WorkshopPowerOnEvent> WorkshopPowerOnHandlers =
        new(SourceEvents.WorkshopPowerOnEvent.Name);

    /// <summary>Raised for <c>Workshop::PowerOnEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWorkshopPowerOn"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WorkshopPowerOnEvent> OnWorkshopPowerOn
    {
        add => WorkshopPowerOnHandlers.Add(value);
        remove => WorkshopPowerOnHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::Workshop::PowerOnEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWorkshopPowerOn(nint source) =>
        SourceEvents.WorkshopPowerOnEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WorkshopWorkshopModeEvent> WorkshopModeHandlers =
        new(SourceEvents.WorkshopWorkshopModeEvent.Name);

    /// <summary>Raised for <c>Workshop::WorkshopModeEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWorkshopMode"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WorkshopWorkshopModeEvent> OnWorkshopMode
    {
        add => WorkshopModeHandlers.Add(value);
        remove => WorkshopModeHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::Workshop::WorkshopModeEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWorkshopMode(nint source) =>
        SourceEvents.WorkshopWorkshopModeEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WorkshopNPCTransferEvent> WorkshopNPCTransferHandlers =
        new(SourceEvents.WorkshopNPCTransferEvent.Name);

    /// <summary>Raised for <c>WorkshopNPCTransferEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWorkshopNPCTransfer"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WorkshopNPCTransferEvent> OnWorkshopNPCTransfer
    {
        add => WorkshopNPCTransferHandlers.Add(value);
        remove => WorkshopNPCTransferHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::WorkshopNPCTransferEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWorkshopNPCTransfer(nint source) =>
        SourceEvents.WorkshopNPCTransferEvent.ObserveSource(source);
}
