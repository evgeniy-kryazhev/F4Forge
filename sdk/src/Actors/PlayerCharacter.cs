namespace F4Forge.Actors;

using F4Forge.Bridge;

/// <summary>The current player with access to both player-specific and shared actor operations.</summary>
public sealed partial class PlayerCharacter
{
    private PlayerCharacter(Actor actor)
    {
        Actor = actor;
    }

    /// <summary>The player as a borrowed actor reference.</summary>
    public Actor Actor { get; }

    /// <summary>Enables the player's actor sources and all four player-specific event sources.</summary>
    public void ObserveEvents()
    {
        Actor.ObserveEvents();
        Events.BGSActorCellEvent.ObservePlayerCharacter(Actor.Handle);
        Events.BGSActorDeathEvent.ObservePlayerCharacter(Actor.Handle);
        Events.PickRefUpdateEvent.ObservePlayerCharacter(Actor.Handle);
        Events.PositionPlayerEvent.ObservePlayerCharacter(Actor.Handle);
    }

    /// <summary>Gets the current player if the game has created one.</summary>
    public static PlayerCharacter? GetSingleton()
    {
        var actor = Player.GetSingleton();
        return actor is null ? null : new PlayerCharacter(actor);
    }

    /// <summary>Checks line of sight and reports whether the engine performed a pick.</summary>
    public unsafe bool HasLineOfSightTo(Actor? target, out bool pickPerformed)
    {
        byte picked = 0;
        var visible = Bindings.PlayerCharacter.HasLOSToTarget(Actor.Handle, target?.Handle ?? 0, (nint)(&picked));
        pickPerformed = picked != 0;
        return visible;
    }
}
