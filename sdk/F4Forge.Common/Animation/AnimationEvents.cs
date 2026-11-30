namespace F4Forge.Animation;

using F4Forge.Bridge;

/// <summary>Notifications delivered synchronously by the attached native event sources.</summary>
public static class AnimationEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.AnimationDataCleanupEvent> AnimationDataCleanupHandlers =
        new(SourceEvents.AnimationDataCleanupEvent.Name);

    /// <summary>Raised for <c>AnimationDataCleanupEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveAnimationDataCleanup"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.AnimationDataCleanupEvent> OnAnimationDataCleanup
    {
        add => AnimationDataCleanupHandlers.Add(value);
        remove => AnimationDataCleanupHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::AnimationDataCleanupEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveAnimationDataCleanup(nint source) =>
        SourceEvents.AnimationDataCleanupEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.AnimationDataSetupEvent> AnimationDataSetupHandlers =
        new(SourceEvents.AnimationDataSetupEvent.Name);

    /// <summary>Raised for <c>AnimationDataSetupEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveAnimationDataSetup"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.AnimationDataSetupEvent> OnAnimationDataSetup
    {
        add => AnimationDataSetupHandlers.Add(value);
        remove => AnimationDataSetupHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::AnimationDataSetupEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveAnimationDataSetup(nint source) =>
        SourceEvents.AnimationDataSetupEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BSActiveGraphIfInactiveEvent> ActiveGraphIfInactiveHandlers =
        new(SourceEvents.BSActiveGraphIfInactiveEvent.Name);

    /// <summary>Raised for <c>BSActiveGraphIfInactiveEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveActiveGraphIfInactive"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BSActiveGraphIfInactiveEvent> OnActiveGraphIfInactive
    {
        add => ActiveGraphIfInactiveHandlers.Add(value);
        remove => ActiveGraphIfInactiveHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BSActiveGraphIfInactiveEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveActiveGraphIfInactive(nint source) =>
        SourceEvents.BSActiveGraphIfInactiveEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BSAnimationGraphEvent> AnimationGraphHandlers =
        new(SourceEvents.BSAnimationGraphEvent.Name);

    /// <summary>Raised for <c>BSAnimationGraphEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveAnimationGraph"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BSAnimationGraphEvent> OnAnimationGraph
    {
        add => AnimationGraphHandlers.Add(value);
        remove => AnimationGraphHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BSAnimationGraphEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveAnimationGraph(nint source) =>
        SourceEvents.BSAnimationGraphEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BSMovementDataChangedEvent> MovementDataChangedHandlers =
        new(SourceEvents.BSMovementDataChangedEvent.Name);

    /// <summary>Raised for <c>BSMovementDataChangedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveMovementDataChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BSMovementDataChangedEvent> OnMovementDataChanged
    {
        add => MovementDataChangedHandlers.Add(value);
        remove => MovementDataChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BSMovementDataChangedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveMovementDataChanged(nint source) =>
        SourceEvents.BSMovementDataChangedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BSSubGraphActivationUpdate> SubGraphActivationUpdateHandlers =
        new(SourceEvents.BSSubGraphActivationUpdate.Name);

    /// <summary>Raised for <c>BSSubGraphActivationUpdate</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveSubGraphActivationUpdate"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BSSubGraphActivationUpdate> OnSubGraphActivationUpdate
    {
        add => SubGraphActivationUpdateHandlers.Add(value);
        remove => SubGraphActivationUpdateHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BSSubGraphActivationUpdate&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveSubGraphActivationUpdate(nint source) =>
        SourceEvents.BSSubGraphActivationUpdate.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BSTransformDeltaEvent> TransformDeltaHandlers =
        new(SourceEvents.BSTransformDeltaEvent.Name);

    /// <summary>Raised for <c>BSTransformDeltaEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveTransformDelta"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BSTransformDeltaEvent> OnTransformDelta
    {
        add => TransformDeltaHandlers.Add(value);
        remove => TransformDeltaHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BSTransformDeltaEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveTransformDelta(nint source) =>
        SourceEvents.BSTransformDeltaEvent.ObserveSource(source);
}
