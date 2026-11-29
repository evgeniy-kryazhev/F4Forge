namespace F4Forge.Physics;

using F4Forge.Bridge;

/// <summary>Physics notifications delivered on the publishing thread.</summary>
public static class PhysicsEvents
{
    private static readonly Bridge.NamedEvent<Events.BhkCharacterMoveFinishEvent> BhkCharacterMoveFinishEventHandlers =
        new(Events.BhkCharacterMoveFinishEvent.Name);

    /// <summary>Raised for <c>bhkCharacterMoveFinishEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BhkCharacterController.ObserveBhkCharacterMoveFinishEvent"/>.</remarks>
    public static event EventHandler<Events.BhkCharacterMoveFinishEvent> OnBhkCharacterMoveFinish
    {
        add => BhkCharacterMoveFinishEventHandlers.Add(value);
        remove => BhkCharacterMoveFinishEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.BhkCharacterStateChangeEvent> BhkCharacterStateChangeEventHandlers =
        new(Events.BhkCharacterStateChangeEvent.Name);

    /// <summary>Raised for <c>bhkCharacterStateChangeEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BhkCharacterController.ObserveBhkCharacterStateChangeEvent"/>.</remarks>
    public static event EventHandler<Events.BhkCharacterStateChangeEvent> OnBhkCharacterStateChange
    {
        add => BhkCharacterStateChangeEventHandlers.Add(value);
        remove => BhkCharacterStateChangeEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.BhkNonSupportContactEvent> BhkNonSupportContactEventHandlers =
        new(Events.BhkNonSupportContactEvent.Name);

    /// <summary>Raised for <c>bhkNonSupportContactEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BhkCharacterController.ObserveBhkNonSupportContactEvent"/>.</remarks>
    public static event EventHandler<Events.BhkNonSupportContactEvent> OnBhkNonSupportContact
    {
        add => BhkNonSupportContactEventHandlers.Add(value);
        remove => BhkNonSupportContactEventHandlers.Remove(value);
    }
}
