namespace F4Forge.Inventory;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.UI;

/// <summary>Inventory notifications delivered on the publishing thread.</summary>
public static partial class InventoryEvents
{
    private static readonly Bridge.NamedEvent<Events.ActorEquipManagerEventEvent> ActorEquipManagerEventEventHandlers =
        new(Events.ActorEquipManagerEventEvent.Name);

    /// <summary>Raised for <c>ActorEquipManagerEvent::Event</c>.</summary>
    /// <remarks>Attach each live source with <see cref="ActorEquipManager.ObserveEquipmentChanges"/>.</remarks>
    public static event EventHandler<Events.ActorEquipManagerEventEvent> OnEquipmentChanged
    {
        add => ActorEquipManagerEventEventHandlers.Add(value);
        remove => ActorEquipManagerEventEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.ActorInventoryEvent> ActorInventoryEventHandlers =
        new(Events.ActorInventoryEvent.Name);

    /// <summary>Raised for <c>ActorInventoryEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="MiddleHighProcessData.ObserveActorInventoryEvent"/>.</remarks>
    public static event EventHandler<Events.ActorInventoryEvent> OnActorInventory
    {
        add => ActorInventoryEventHandlers.Add(value);
        remove => ActorInventoryEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.BGSInventoryListEventEvent> BGSInventoryListEventEventHandlers =
        new(Events.BGSInventoryListEventEvent.Name);

    /// <summary>Raised for <c>BGSInventoryListEvent::Event</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BGSInventoryList.ObserveInventoryChanges"/>.</remarks>
    public static event EventHandler<Events.BGSInventoryListEventEvent> OnInventoryListChanged
    {
        add => BGSInventoryListEventEventHandlers.Add(value);
        remove => BGSInventoryListEventEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.FavoriteMgrEventsComponentFavoriteEvent> FavoriteMgrEventsComponentFavoriteEventHandlers =
        new(Events.FavoriteMgrEventsComponentFavoriteEvent.Name);

    /// <summary>Raised for <c>FavoriteMgr_Events::ComponentFavoriteEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="FavoritesManager.ObserveFavoriteMgrEventsComponentFavoriteEvent"/>.</remarks>
    public static event EventHandler<Events.FavoriteMgrEventsComponentFavoriteEvent> OnComponentFavoriteChanged
    {
        add => FavoriteMgrEventsComponentFavoriteEventHandlers.Add(value);
        remove => FavoriteMgrEventsComponentFavoriteEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.InvInterfaceStateChangeEvent> InvInterfaceStateChangeEventHandlers =
        new(Events.InvInterfaceStateChangeEvent.Name);

    /// <summary>Raised for <c>InvInterfaceStateChangeEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="InventoryUserUIInterface.ObserveInvInterfaceStateChangeEvent"/>.</remarks>
    public static event EventHandler<Events.InvInterfaceStateChangeEvent> OnInvInterfaceStateChange
    {
        add => InvInterfaceStateChangeEventHandlers.Add(value);
        remove => InvInterfaceStateChangeEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.PowerArmorLightData> PowerArmorLightDataHandlers =
        new(Events.PowerArmorLightData.Name);

    /// <summary>Raised for <c>PowerArmorLightData</c>.</summary>
    public static event EventHandler<Events.PowerArmorLightData> OnPowerArmorLightData
    {
        add => PowerArmorLightDataHandlers.Add(value);
        remove => PowerArmorLightDataHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESContainerChangedEvent> TESContainerChangedEventHandlers =
        new(Events.TESContainerChangedEvent.Name);

    /// <summary>Raised for <c>TESContainerChangedEvent</c>.</summary>
    public static event EventHandler<Events.TESContainerChangedEvent> OnContainerChanged
    {
        add => TESContainerChangedEventHandlers.Add(value);
        remove => TESContainerChangedEventHandlers.Remove(value);
    }
}
