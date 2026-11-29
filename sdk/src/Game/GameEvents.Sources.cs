namespace F4Forge.Game;

using F4Forge.Bridge;

public static partial class GameEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.HourPassedEvent> HourPassedHandlers =
        new(SourceEvents.HourPassedEvent.Name);

    /// <summary>Raised for <c>HourPassed::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveHourPassed"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.HourPassedEvent> OnHourPassed
    {
        add => HourPassedHandlers.Add(value);
        remove => HourPassedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::HourPassed::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveHourPassed(nint source) =>
        SourceEvents.HourPassedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.LoadingStatusChangedEvent> LoadingStatusChangedHandlers =
        new(SourceEvents.LoadingStatusChangedEvent.Name);

    /// <summary>Raised for <c>LoadingStatusChanged::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveLoadingStatusChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.LoadingStatusChangedEvent> OnLoadingStatusChanged
    {
        add => LoadingStatusChangedHandlers.Add(value);
        remove => LoadingStatusChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::LoadingStatusChanged::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveLoadingStatusChanged(nint source) =>
        SourceEvents.LoadingStatusChangedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.PlayerDifficultySettingChangedEvent> PlayerDifficultySettingChangedHandlers =
        new(SourceEvents.PlayerDifficultySettingChangedEvent.Name);

    /// <summary>Raised for <c>PlayerDifficultySettingChanged::Event</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerDifficultySettingChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.PlayerDifficultySettingChangedEvent> OnPlayerDifficultySettingChanged
    {
        add => PlayerDifficultySettingChangedHandlers.Add(value);
        remove => PlayerDifficultySettingChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::PlayerDifficultySettingChanged::Event&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerDifficultySettingChanged(nint source) =>
        SourceEvents.PlayerDifficultySettingChangedEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESTrackedStatsEvent> TrackedStatsHandlers =
        new(SourceEvents.TESTrackedStatsEvent.Name);

    /// <summary>Raised for <c>TESTrackedStatsEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveTrackedStats"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESTrackedStatsEvent> OnTrackedStats
    {
        add => TrackedStatsHandlers.Add(value);
        remove => TrackedStatsHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESTrackedStatsEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveTrackedStats(nint source) =>
        SourceEvents.TESTrackedStatsEvent.ObserveSource(source);
}
