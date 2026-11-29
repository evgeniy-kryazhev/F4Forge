namespace F4Forge.Actors;

using F4Forge.Bridge;

public static partial class ActorEvents
{
    private static readonly Bridge.NamedEvent<Events.CharGenCharacterUpdateEvent> CharGenCharacterUpdateEventHandlers =
        new(Events.CharGenCharacterUpdateEvent.Name);

    /// <summary>Raised for <c>CharGenCharacterUpdateEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BGSChargenUtils.ObserveCharGenCharacterUpdateEvent"/>.</remarks>
    public static event EventHandler<Events.CharGenCharacterUpdateEvent> OnCharGenCharacterUpdate
    {
        add => CharGenCharacterUpdateEventHandlers.Add(value);
        remove => CharGenCharacterUpdateEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.CurrentRadiationSourceCount> CurrentRadiationSourceCountHandlers =
        new(Events.CurrentRadiationSourceCount.Name);

    /// <summary>Raised for <c>CurrentRadiationSourceCount</c>.</summary>
    public static event EventHandler<Events.CurrentRadiationSourceCount> OnCurrentRadiationSourceCount
    {
        add => CurrentRadiationSourceCountHandlers.Add(value);
        remove => CurrentRadiationSourceCountHandlers.Remove(value);
    }
}
