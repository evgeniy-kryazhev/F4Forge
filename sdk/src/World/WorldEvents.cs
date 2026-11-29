namespace F4Forge.World;

using F4Forge.Bridge;

/// <summary>World notifications delivered on the publishing thread.</summary>
public static partial class WorldEvents
{
    private static readonly Bridge.NamedEvent<Events.CellAttachDetachEvent> CellAttachDetachEventHandlers =
        new(Events.CellAttachDetachEvent.Name);

    /// <summary>Raised for <c>CellAttachDetachEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="CellAttachDetachEventSourceCellAttachDetachEventSourceSingleton.ObserveCellAttachDetachEvent"/>.</remarks>
    public static event EventHandler<Events.CellAttachDetachEvent> OnCellAttachDetach
    {
        add => CellAttachDetachEventHandlers.Add(value);
        remove => CellAttachDetachEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.LocksPickedEvent> LocksPickedEventHandlers =
        new(Events.LocksPickedEvent.Name);

    /// <summary>Raised for <c>LocksPicked::Event</c>.</summary>
    public static event EventHandler<Events.LocksPickedEvent> OnLocksPicked
    {
        add => LocksPickedEventHandlers.Add(value);
        remove => LocksPickedEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESActivateEvent> TESActivateEventHandlers =
        new(Events.TESActivateEvent.Name);

    /// <summary>Raised for <c>TESActivateEvent</c>.</summary>
    public static event EventHandler<Events.TESActivateEvent> OnActivated
    {
        add => TESActivateEventHandlers.Add(value);
        remove => TESActivateEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESCellAttachDetachEvent> TESCellAttachDetachEventHandlers =
        new(Events.TESCellAttachDetachEvent.Name);

    /// <summary>Raised for <c>TESCellAttachDetachEvent</c>.</summary>
    public static event EventHandler<Events.TESCellAttachDetachEvent> OnTESCellAttachDetach
    {
        add => TESCellAttachDetachEventHandlers.Add(value);
        remove => TESCellAttachDetachEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESHarvestEventItemHarvested> TESHarvestEventItemHarvestedHandlers =
        new(Events.TESHarvestEventItemHarvested.Name);

    /// <summary>Raised for <c>TESHarvestEvent::ItemHarvested</c>.</summary>
    public static event EventHandler<Events.TESHarvestEventItemHarvested> OnItemHarvested
    {
        add => TESHarvestEventItemHarvestedHandlers.Add(value);
        remove => TESHarvestEventItemHarvestedHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESLocationClearedEvent> TESLocationClearedEventHandlers =
        new(Events.TESLocationClearedEvent.Name);

    /// <summary>Raised for <c>TESLocationClearedEvent</c>.</summary>
    public static event EventHandler<Events.TESLocationClearedEvent> OnLocationCleared
    {
        add => TESLocationClearedEventHandlers.Add(value);
        remove => TESLocationClearedEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TerminalHackedEvent> TerminalHackedEventHandlers =
        new(Events.TerminalHackedEvent.Name);

    /// <summary>Raised for <c>TerminalHacked::Event</c>.</summary>
    public static event EventHandler<Events.TerminalHackedEvent> OnTerminalHacked
    {
        add => TerminalHackedEventHandlers.Add(value);
        remove => TerminalHackedEventHandlers.Remove(value);
    }
}
