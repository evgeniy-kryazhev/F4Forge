namespace F4Forge.Inventory;

using F4Forge.Bridge;

public static partial class InventoryEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.ActorItemEquippedEvent> ActorItemEquippedHandlers =
        new(SourceEvents.ActorItemEquippedEvent.Name);

    /// <summary>Raised for <c>ActorItemEquipped::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveActorItemEquipped"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.ActorItemEquippedEvent> OnActorItemEquipped
    {
        add => ActorItemEquippedHandlers.Add(value);
        remove => ActorItemEquippedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::ActorItemEquipped::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveActorItemEquipped(nint source) =>
        SourceEvents.ActorItemEquippedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BGSInventoryItemEventEvent> InventoryItemHandlers =
        new(SourceEvents.BGSInventoryItemEventEvent.Name);

    /// <summary>Raised for <c>BGSInventoryItemEvent::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveInventoryItem"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSInventoryItemEventEvent> OnInventoryItem
    {
        add => InventoryItemHandlers.Add(value);
        remove => InventoryItemHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSInventoryItemEvent::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveInventoryItem(nint source) =>
        SourceEvents.BGSInventoryItemEventEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BGSOnPlayerModArmorWeaponEvent> PlayerModArmorWeaponHandlers =
        new(SourceEvents.BGSOnPlayerModArmorWeaponEvent.Name);

    /// <summary>Raised for <c>BGSOnPlayerModArmorWeaponEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerModArmorWeapon"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSOnPlayerModArmorWeaponEvent> OnPlayerModArmorWeapon
    {
        add => PlayerModArmorWeaponHandlers.Add(value);
        remove => PlayerModArmorWeaponHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSOnPlayerModArmorWeaponEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerModArmorWeapon(nint source) =>
        SourceEvents.BGSOnPlayerModArmorWeaponEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.ExitPowerArmorEvent> ExitPowerArmorHandlers =
        new(SourceEvents.ExitPowerArmorEvent.Name);

    /// <summary>Raised for <c>ExitPowerArmor::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveExitPowerArmor"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.ExitPowerArmorEvent> OnExitPowerArmor
    {
        add => ExitPowerArmorHandlers.Add(value);
        remove => ExitPowerArmorHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::ExitPowerArmor::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveExitPowerArmor(nint source) =>
        SourceEvents.ExitPowerArmorEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.InventoryInterfaceFavoriteChangedEvent> InventoryInterfaceFavoriteChangedHandlers =
        new(SourceEvents.InventoryInterfaceFavoriteChangedEvent.Name);

    /// <summary>Raised for <c>InventoryInterface::FavoriteChangedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveInventoryInterfaceFavoriteChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.InventoryInterfaceFavoriteChangedEvent> OnInventoryInterfaceFavoriteChanged
    {
        add => InventoryInterfaceFavoriteChangedHandlers.Add(value);
        remove => InventoryInterfaceFavoriteChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::InventoryInterface::FavoriteChangedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveInventoryInterfaceFavoriteChanged(nint source) =>
        SourceEvents.InventoryInterfaceFavoriteChangedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.PreloadPowerArmorEvent> PreloadPowerArmorHandlers =
        new(SourceEvents.PreloadPowerArmorEvent.Name);

    /// <summary>Raised for <c>PreloadPowerArmor::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePreloadPowerArmor"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.PreloadPowerArmorEvent> OnPreloadPowerArmor
    {
        add => PreloadPowerArmorHandlers.Add(value);
        remove => PreloadPowerArmorHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::PreloadPowerArmor::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePreloadPowerArmor(nint source) =>
        SourceEvents.PreloadPowerArmorEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.QuickContainerStateEvent> QuickContainerStateHandlers =
        new(SourceEvents.QuickContainerStateEvent.Name);

    /// <summary>Raised for <c>QuickContainerStateEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveQuickContainerState"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.QuickContainerStateEvent> OnQuickContainerState
    {
        add => QuickContainerStateHandlers.Add(value);
        remove => QuickContainerStateHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::QuickContainerStateEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveQuickContainerState(nint source) =>
        SourceEvents.QuickContainerStateEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESBookReadEvent> BookReadHandlers =
        new(SourceEvents.TESBookReadEvent.Name);

    /// <summary>Raised for <c>TESBookReadEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveBookRead"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESBookReadEvent> OnBookRead
    {
        add => BookReadHandlers.Add(value);
        remove => BookReadHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESBookReadEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveBookRead(nint source) =>
        SourceEvents.TESBookReadEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESPickpocketFailedEvent> PickpocketFailedHandlers =
        new(SourceEvents.TESPickpocketFailedEvent.Name);

    /// <summary>Raised for <c>TESPickpocketFailedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePickpocketFailed"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESPickpocketFailedEvent> OnPickpocketFailed
    {
        add => PickpocketFailedHandlers.Add(value);
        remove => PickpocketFailedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESPickpocketFailedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePickpocketFailed(nint source) =>
        SourceEvents.TESPickpocketFailedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESSellEvent> SellHandlers =
        new(SourceEvents.TESSellEvent.Name);

    /// <summary>Raised for <c>TESSellEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveSell"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESSellEvent> OnSell
    {
        add => SellHandlers.Add(value);
        remove => SellHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESSellEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveSell(nint source) =>
        SourceEvents.TESSellEvent.ObserveSource(source);
}
