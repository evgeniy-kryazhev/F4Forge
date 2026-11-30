namespace F4Forge.Scripting;

using F4Forge.Bridge;

/// <summary>Scripting notifications delivered on the publishing thread.</summary>
public static class ScriptingEvents
{
    private static readonly Bridge.NamedEvent<Events.BSScriptLogEvent> BSScriptLogEventHandlers =
        new(Events.BSScriptLogEvent.Name);

    /// <summary>Raised for <c>BSScript::LogEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BSScriptErrorLogger.ObserveBSScriptLogEvent"/>.</remarks>
    public static event EventHandler<Events.BSScriptLogEvent> OnBSScriptLog
    {
        add => BSScriptLogEventHandlers.Add(value);
        remove => BSScriptLogEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.BSScriptStatsEvent> BSScriptStatsEventHandlers =
        new(Events.BSScriptStatsEvent.Name);

    /// <summary>Raised for <c>BSScript::StatsEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BSScriptInternalVirtualMachine.ObserveBSScriptStatsEvent"/>.</remarks>
    public static event EventHandler<Events.BSScriptStatsEvent> OnBSScriptStats
    {
        add => BSScriptStatsEventHandlers.Add(value);
        remove => BSScriptStatsEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.GameScriptStatsEvent> GameScriptStatsEventHandlers =
        new(Events.GameScriptStatsEvent.Name);

    /// <summary>Raised for <c>GameScript::StatsEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="GameVM.ObserveGameScriptStatsEvent"/>.</remarks>
    public static event EventHandler<Events.GameScriptStatsEvent> OnGameScriptStats
    {
        add => GameScriptStatsEventHandlers.Add(value);
        remove => GameScriptStatsEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESInitScriptEvent> TESInitScriptEventHandlers =
        new(Events.TESInitScriptEvent.Name);

    /// <summary>Raised for <c>TESInitScriptEvent</c>.</summary>
    public static event EventHandler<Events.TESInitScriptEvent> OnScriptInitialized
    {
        add => TESInitScriptEventHandlers.Add(value);
        remove => TESInitScriptEventHandlers.Remove(value);
    }
}
