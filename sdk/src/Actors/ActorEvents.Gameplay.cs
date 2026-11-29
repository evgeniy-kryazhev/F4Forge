namespace F4Forge.Actors;

using F4Forge.Bridge;

public static partial class ActorEvents
{
    private static readonly Bridge.NamedEvent<Events.ActorCPMEvent> ActorCPMHandlers = new(Events.ActorCPMEvent.Name);

    /// <summary>Receives ActorCPMEvent notifications from observed instances on the publishing thread.</summary>
    public static event EventHandler<Events.ActorCPMEvent> OnActorCPM
    {
        add => ActorCPMHandlers.Add(value);
        remove => ActorCPMHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.ActorValueEventsActorValueChangedEvent> ActorValueChangedHandlers = new(Events.ActorValueEventsActorValueChangedEvent.Name);

    /// <summary>Receives ActorValueEventsActorValueChangedEvent notifications from observed instances on the publishing thread.</summary>
    public static event EventHandler<Events.ActorValueEventsActorValueChangedEvent> OnActorValueChanged
    {
        add => ActorValueChangedHandlers.Add(value);
        remove => ActorValueChangedHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.MovementMessageUpdateRequestImmediate> MovementUpdateRequestedHandlers = new(Events.MovementMessageUpdateRequestImmediate.Name);

    /// <summary>Receives MovementMessageUpdateRequestImmediate notifications from observed instances on the publishing thread.</summary>
    public static event EventHandler<Events.MovementMessageUpdateRequestImmediate> OnMovementUpdateRequested
    {
        add => MovementUpdateRequestedHandlers.Add(value);
        remove => MovementUpdateRequestedHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.PerkValueEventsPerkEntryUpdatedEvent> PerkEntryUpdatedHandlers = new(Events.PerkValueEventsPerkEntryUpdatedEvent.Name);

    /// <summary>Receives PerkValueEventsPerkEntryUpdatedEvent notifications from observed instances on the publishing thread.</summary>
    public static event EventHandler<Events.PerkValueEventsPerkEntryUpdatedEvent> OnPerkEntryUpdated
    {
        add => PerkEntryUpdatedHandlers.Add(value);
        remove => PerkEntryUpdatedHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.PerkValueEventsPerkValueChangedEvent> PerkValueChangedHandlers = new(Events.PerkValueEventsPerkValueChangedEvent.Name);

    /// <summary>Receives PerkValueEventsPerkValueChangedEvent notifications from observed instances on the publishing thread.</summary>
    public static event EventHandler<Events.PerkValueEventsPerkValueChangedEvent> OnPerkValueChanged
    {
        add => PerkValueChangedHandlers.Add(value);
        remove => PerkValueChangedHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.BGSActorCellEvent> PlayerActorCellHandlers = new(Events.BGSActorCellEvent.Name);

    /// <summary>Receives BGSActorCellEvent notifications from observed instances on the publishing thread.</summary>
    public static event EventHandler<Events.BGSActorCellEvent> OnPlayerActorCell
    {
        add => PlayerActorCellHandlers.Add(value);
        remove => PlayerActorCellHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.BGSActorDeathEvent> PlayerActorDeathHandlers = new(Events.BGSActorDeathEvent.Name);

    /// <summary>Receives BGSActorDeathEvent notifications from observed instances on the publishing thread.</summary>
    public static event EventHandler<Events.BGSActorDeathEvent> OnPlayerActorDeath
    {
        add => PlayerActorDeathHandlers.Add(value);
        remove => PlayerActorDeathHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.PickRefUpdateEvent> PickReferenceUpdatedHandlers = new(Events.PickRefUpdateEvent.Name);

    /// <summary>Receives PickRefUpdateEvent notifications from observed instances on the publishing thread.</summary>
    public static event EventHandler<Events.PickRefUpdateEvent> OnPickReferenceUpdated
    {
        add => PickReferenceUpdatedHandlers.Add(value);
        remove => PickReferenceUpdatedHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.PositionPlayerEvent> PlayerPositionHandlers = new(Events.PositionPlayerEvent.Name);

    /// <summary>Receives PositionPlayerEvent notifications from observed instances on the publishing thread.</summary>
    public static event EventHandler<Events.PositionPlayerEvent> OnPlayerPosition
    {
        add => PlayerPositionHandlers.Add(value);
        remove => PlayerPositionHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESDeathEvent> DeathPhaseChangedHandlers = new(Events.TESDeathEvent.Name);

    /// <summary>Receives TESDeathEvent notifications from the game on the publishing thread.</summary>
    public static event EventHandler<Events.TESDeathEvent> OnDeathPhaseChanged
    {
        add => DeathPhaseChangedHandlers.Add(value);
        remove => DeathPhaseChangedHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESEnterSneakingEvent> EnterSneakingHandlers = new(Events.TESEnterSneakingEvent.Name);

    /// <summary>Receives TESEnterSneakingEvent notifications from the game on the publishing thread.</summary>
    public static event EventHandler<Events.TESEnterSneakingEvent> OnEnterSneaking
    {
        add => EnterSneakingHandlers.Add(value);
        remove => EnterSneakingHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESSwitchRaceCompleteEvent> RaceSwitchCompletedHandlers = new(Events.TESSwitchRaceCompleteEvent.Name);

    /// <summary>Receives TESSwitchRaceCompleteEvent notifications from the game on the publishing thread.</summary>
    public static event EventHandler<Events.TESSwitchRaceCompleteEvent> OnRaceSwitchCompleted
    {
        add => RaceSwitchCompletedHandlers.Add(value);
        remove => RaceSwitchCompletedHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESHitEvent> HitHandlers = new(Events.TESHitEvent.Name);

    /// <summary>Receives TESHitEvent notifications from the game on the publishing thread.</summary>
    public static event EventHandler<Events.TESHitEvent> OnHit
    {
        add => HitHandlers.Add(value);
        remove => HitHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESMagicEffectApplyEvent> MagicEffectAppliedHandlers = new(Events.TESMagicEffectApplyEvent.Name);

    /// <summary>Receives TESMagicEffectApplyEvent notifications from the game on the publishing thread.</summary>
    public static event EventHandler<Events.TESMagicEffectApplyEvent> OnMagicEffectApplied
    {
        add => MagicEffectAppliedHandlers.Add(value);
        remove => MagicEffectAppliedHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESFurnitureEvent> FurnitureHandlers = new(Events.TESFurnitureEvent.Name);

    /// <summary>Receives TESFurnitureEvent notifications from the game on the publishing thread.</summary>
    public static event EventHandler<Events.TESFurnitureEvent> OnFurniture
    {
        add => FurnitureHandlers.Add(value);
        remove => FurnitureHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.LevelIncreaseEvent> LevelIncreasedHandlers = new(Events.LevelIncreaseEvent.Name);

    /// <summary>Receives LevelIncreaseEvent notifications from the game on the publishing thread.</summary>
    public static event EventHandler<Events.LevelIncreaseEvent> OnLevelIncreased
    {
        add => LevelIncreasedHandlers.Add(value);
        remove => LevelIncreasedHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.PerkPointIncreaseEvent> PerkPointsIncreasedHandlers = new(Events.PerkPointIncreaseEvent.Name);

    /// <summary>Receives PerkPointIncreaseEvent notifications from the game on the publishing thread.</summary>
    public static event EventHandler<Events.PerkPointIncreaseEvent> OnPerkPointsIncreased
    {
        add => PerkPointsIncreasedHandlers.Add(value);
        remove => PerkPointsIncreasedHandlers.Remove(value);
    }
}
