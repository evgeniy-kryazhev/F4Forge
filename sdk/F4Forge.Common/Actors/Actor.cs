namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.Forms;
using F4Forge.World;

/// <summary>A borrowed reference to a live Fallout 4 actor. Use it only while the game owns the actor.</summary>
public sealed partial record Actor : IGameForm<Actor>
{
    /// <summary>The CommonLibF4 record type for this form.</summary>
    public static int FormTypeId => 0x41;

    private Actor(nint handle)
    {
        Handle = handle;
    }

    /// <summary>The borrowed RE::Actor address for low-level calls.</summary>
    public nint Handle { get; }

    /// <summary>The form ID of this actor reference.</summary>
    public uint FormId => Bindings.TESForm.GetFormID(Handle);

    /// <summary>Queries item counts in this actor's live inventory.</summary>
    public ActorInventory Inventory => new(AsWorldObject());

    /// <summary>Equips and unequips inventory items on this actor.</summary>
    public ActorEquipment Equipment => new(this);

    /// <summary>Views the same live actor as its primary TESObjectREFR base.</summary>
    public WorldObject AsWorldObject() => new(Handle);

    /// <summary>Views the actor as a world reference for CommonLibF4 operations.</summary>
    public TESObjectREFR AsTESObjectREFR() => new(Handle);

    /// <summary>Enables this actor's five instance sources. ActorEvents receives events from all observed actors.</summary>
    public void ObserveEvents()
    {
        Events.ActorCPMEvent.ObserveActor(Handle);
        Events.MovementMessageUpdateRequestImmediate.ObserveActor(Handle);
        Events.PerkValueEventsPerkEntryUpdatedEvent.ObserveActor(Handle);
        Events.PerkValueEventsPerkValueChangedEvent.ObserveActor(Handle);
        // TESObjectREFR is Actor's primary base.
        Events.ActorValueEventsActorValueChangedEvent.ObserveTESObjectREFR(Handle);
    }

    /// <summary>Wraps a live RE::Actor address from the bridge. A null address returns null.</summary>
    public static Actor? FromHandle(nint handle)
    {
        return handle == 0 ? null : new Actor(handle);
    }

    /// <summary>Formats the borrowed address without querying the game.</summary>
    public override string ToString() => $"Actor(0x{Handle:X})";
}
