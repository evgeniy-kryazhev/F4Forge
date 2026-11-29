namespace F4Forge.Actors;

using F4Forge.Bridge;

/// <summary>A borrowed reference to a live Fallout 4 actor. Use it only while the game owns the actor.</summary>
public sealed partial record Actor
{
    private Actor(nint handle)
    {
        Handle = handle;
    }

    /// <summary>The borrowed RE::Actor address for low-level calls.</summary>
    public nint Handle { get; }

    /// <summary>The form ID of this actor reference.</summary>
    public uint FormId => Bindings.TESForm.GetFormID(Handle);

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
