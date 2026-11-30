namespace F4Forge.Actors;

using F4Forge.Bridge;

public static partial class ActorEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.BGSOnPlayerCompanionDismiss> PlayerCompanionDismissHandlers =
        new(SourceEvents.BGSOnPlayerCompanionDismiss.Name);

    /// <summary>Raised for <c>BGSOnPlayerCompanionDismiss</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerCompanionDismiss"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSOnPlayerCompanionDismiss> OnPlayerCompanionDismiss
    {
        add => PlayerCompanionDismissHandlers.Add(value);
        remove => PlayerCompanionDismissHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSOnPlayerCompanionDismiss&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerCompanionDismiss(nint source) =>
        SourceEvents.BGSOnPlayerCompanionDismiss.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BGSOnPlayerCreateRobotEvent> PlayerCreateRobotHandlers =
        new(SourceEvents.BGSOnPlayerCreateRobotEvent.Name);

    /// <summary>Raised for <c>BGSOnPlayerCreateRobotEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerCreateRobot"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSOnPlayerCreateRobotEvent> OnPlayerCreateRobot
    {
        add => PlayerCreateRobotHandlers.Add(value);
        remove => PlayerCreateRobotHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSOnPlayerCreateRobotEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerCreateRobot(nint source) =>
        SourceEvents.BGSOnPlayerCreateRobotEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BGSOnPlayerEnterVertibirdEvent> PlayerEnterVertibirdHandlers =
        new(SourceEvents.BGSOnPlayerEnterVertibirdEvent.Name);

    /// <summary>Raised for <c>BGSOnPlayerEnterVertibirdEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerEnterVertibird"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSOnPlayerEnterVertibirdEvent> OnPlayerEnterVertibird
    {
        add => PlayerEnterVertibirdHandlers.Add(value);
        remove => PlayerEnterVertibirdHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSOnPlayerEnterVertibirdEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerEnterVertibird(nint source) =>
        SourceEvents.BGSOnPlayerEnterVertibirdEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BGSOnPlayerFallLongDistances> PlayerFallLongDistancesHandlers =
        new(SourceEvents.BGSOnPlayerFallLongDistances.Name);

    /// <summary>Raised for <c>BGSOnPlayerFallLongDistances</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerFallLongDistances"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSOnPlayerFallLongDistances> OnPlayerFallLongDistances
    {
        add => PlayerFallLongDistancesHandlers.Add(value);
        remove => PlayerFallLongDistancesHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSOnPlayerFallLongDistances&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerFallLongDistances(nint source) =>
        SourceEvents.BGSOnPlayerFallLongDistances.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BGSOnPlayerHealTeammateEvent> PlayerHealTeammateHandlers =
        new(SourceEvents.BGSOnPlayerHealTeammateEvent.Name);

    /// <summary>Raised for <c>BGSOnPlayerHealTeammateEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerHealTeammate"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSOnPlayerHealTeammateEvent> OnPlayerHealTeammate
    {
        add => PlayerHealTeammateHandlers.Add(value);
        remove => PlayerHealTeammateHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSOnPlayerHealTeammateEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerHealTeammate(nint source) =>
        SourceEvents.BGSOnPlayerHealTeammateEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BGSOnPlayerModRobotEvent> PlayerModRobotHandlers =
        new(SourceEvents.BGSOnPlayerModRobotEvent.Name);

    /// <summary>Raised for <c>BGSOnPlayerModRobotEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerModRobot"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSOnPlayerModRobotEvent> OnPlayerModRobot
    {
        add => PlayerModRobotHandlers.Add(value);
        remove => PlayerModRobotHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSOnPlayerModRobotEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerModRobot(nint source) =>
        SourceEvents.BGSOnPlayerModRobotEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BGSOnPlayerSwimmingEvent> PlayerSwimmingHandlers =
        new(SourceEvents.BGSOnPlayerSwimmingEvent.Name);

    /// <summary>Raised for <c>BGSOnPlayerSwimmingEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerSwimming"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSOnPlayerSwimmingEvent> OnPlayerSwimming
    {
        add => PlayerSwimmingHandlers.Add(value);
        remove => PlayerSwimmingHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSOnPlayerSwimmingEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerSwimming(nint source) =>
        SourceEvents.BGSOnPlayerSwimmingEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.PlayerLifeStateChangedEvent> PlayerLifeStateChangedHandlers =
        new(SourceEvents.PlayerLifeStateChangedEvent.Name);

    /// <summary>Raised for <c>PlayerLifeStateChanged::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerLifeStateChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.PlayerLifeStateChangedEvent> OnPlayerLifeStateChanged
    {
        add => PlayerLifeStateChangedHandlers.Add(value);
        remove => PlayerLifeStateChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::PlayerLifeStateChanged::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerLifeStateChanged(nint source) =>
        SourceEvents.PlayerLifeStateChangedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.PlayerUpdateEvent> PlayerUpdateHandlers =
        new(SourceEvents.PlayerUpdateEvent.Name);

    /// <summary>Raised for <c>PlayerUpdateEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerUpdate"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.PlayerUpdateEvent> OnPlayerUpdate
    {
        add => PlayerUpdateHandlers.Add(value);
        remove => PlayerUpdateHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::PlayerUpdateEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerUpdate(nint source) =>
        SourceEvents.PlayerUpdateEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.RevertPlayerCharacterEvent> RevertPlayerCharacterHandlers =
        new(SourceEvents.RevertPlayerCharacterEvent.Name);

    /// <summary>Raised for <c>RevertPlayerCharacterEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveRevertPlayerCharacter"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.RevertPlayerCharacterEvent> OnRevertPlayerCharacter
    {
        add => RevertPlayerCharacterHandlers.Add(value);
        remove => RevertPlayerCharacterHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::RevertPlayerCharacterEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveRevertPlayerCharacter(nint source) =>
        SourceEvents.RevertPlayerCharacterEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESActorLocationChangeEvent> ActorLocationChangeHandlers =
        new(SourceEvents.TESActorLocationChangeEvent.Name);

    /// <summary>Raised for <c>TESActorLocationChangeEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveActorLocationChange"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESActorLocationChangeEvent> OnActorLocationChange
    {
        add => ActorLocationChangeHandlers.Add(value);
        remove => ActorLocationChangeHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESActorLocationChangeEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveActorLocationChange(nint source) =>
        SourceEvents.TESActorLocationChangeEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESCommandModeCompleteCommandEvent> CommandModeCompleteCommandHandlers =
        new(SourceEvents.TESCommandModeCompleteCommandEvent.Name);

    /// <summary>Raised for <c>TESCommandModeCompleteCommandEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveCommandModeCompleteCommand"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESCommandModeCompleteCommandEvent> OnCommandModeCompleteCommand
    {
        add => CommandModeCompleteCommandHandlers.Add(value);
        remove => CommandModeCompleteCommandHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESCommandModeCompleteCommandEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveCommandModeCompleteCommand(nint source) =>
        SourceEvents.TESCommandModeCompleteCommandEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESCommandModeEnterEvent> CommandModeEnterHandlers =
        new(SourceEvents.TESCommandModeEnterEvent.Name);

    /// <summary>Raised for <c>TESCommandModeEnterEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveCommandModeEnter"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESCommandModeEnterEvent> OnCommandModeEnter
    {
        add => CommandModeEnterHandlers.Add(value);
        remove => CommandModeEnterHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESCommandModeEnterEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveCommandModeEnter(nint source) =>
        SourceEvents.TESCommandModeEnterEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESCommandModeExitEvent> CommandModeExitHandlers =
        new(SourceEvents.TESCommandModeExitEvent.Name);

    /// <summary>Raised for <c>TESCommandModeExitEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveCommandModeExit"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESCommandModeExitEvent> OnCommandModeExit
    {
        add => CommandModeExitHandlers.Add(value);
        remove => CommandModeExitHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESCommandModeExitEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveCommandModeExit(nint source) =>
        SourceEvents.TESCommandModeExitEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESCommandModeGiveCommandEvent> CommandModeGiveCommandHandlers =
        new(SourceEvents.TESCommandModeGiveCommandEvent.Name);

    /// <summary>Raised for <c>TESCommandModeGiveCommandEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveCommandModeGiveCommand"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESCommandModeGiveCommandEvent> OnCommandModeGiveCommand
    {
        add => CommandModeGiveCommandHandlers.Add(value);
        remove => CommandModeGiveCommandHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESCommandModeGiveCommandEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveCommandModeGiveCommand(nint source) =>
        SourceEvents.TESCommandModeGiveCommandEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESConsciousnessEvent> ConsciousnessHandlers =
        new(SourceEvents.TESConsciousnessEvent.Name);

    /// <summary>Raised for <c>TESConsciousnessEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveConsciousness"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESConsciousnessEvent> OnConsciousness
    {
        add => ConsciousnessHandlers.Add(value);
        remove => ConsciousnessHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESConsciousnessEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveConsciousness(nint source) =>
        SourceEvents.TESConsciousnessEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESDeferredKillEvent> DeferredKillHandlers =
        new(SourceEvents.TESDeferredKillEvent.Name);

    /// <summary>Raised for <c>TESDeferredKillEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveDeferredKill"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESDeferredKillEvent> OnDeferredKill
    {
        add => DeferredKillHandlers.Add(value);
        remove => DeferredKillHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESDeferredKillEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveDeferredKill(nint source) =>
        SourceEvents.TESDeferredKillEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESEnterBleedoutEvent> EnterBleedoutHandlers =
        new(SourceEvents.TESEnterBleedoutEvent.Name);

    /// <summary>Raised for <c>TESEnterBleedoutEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveEnterBleedout"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESEnterBleedoutEvent> OnEnterBleedout
    {
        add => EnterBleedoutHandlers.Add(value);
        remove => EnterBleedoutHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESEnterBleedoutEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveEnterBleedout(nint source) =>
        SourceEvents.TESEnterBleedoutEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESEscortWaitStartEvent> EscortWaitStartHandlers =
        new(SourceEvents.TESEscortWaitStartEvent.Name);

    /// <summary>Raised for <c>TESEscortWaitStartEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveEscortWaitStart"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESEscortWaitStartEvent> OnEscortWaitStart
    {
        add => EscortWaitStartHandlers.Add(value);
        remove => EscortWaitStartHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESEscortWaitStartEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveEscortWaitStart(nint source) =>
        SourceEvents.TESEscortWaitStartEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESEscortWaitStopEvent> EscortWaitStopHandlers =
        new(SourceEvents.TESEscortWaitStopEvent.Name);

    /// <summary>Raised for <c>TESEscortWaitStopEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveEscortWaitStop"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESEscortWaitStopEvent> OnEscortWaitStop
    {
        add => EscortWaitStopHandlers.Add(value);
        remove => EscortWaitStopHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESEscortWaitStopEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveEscortWaitStop(nint source) =>
        SourceEvents.TESEscortWaitStopEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESResolveNPCTemplatesEvent> ResolveNPCTemplatesHandlers =
        new(SourceEvents.TESResolveNPCTemplatesEvent.Name);

    /// <summary>Raised for <c>TESResolveNPCTemplatesEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveResolveNPCTemplates"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESResolveNPCTemplatesEvent> OnResolveNPCTemplates
    {
        add => ResolveNPCTemplatesHandlers.Add(value);
        remove => ResolveNPCTemplatesHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESResolveNPCTemplatesEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveResolveNPCTemplates(nint source) =>
        SourceEvents.TESResolveNPCTemplatesEvent.ObserveSource(source);
}
