namespace F4Forge.SaveGames;

using F4Forge.Bridge;

/// <summary>Notifications delivered synchronously by the attached native event sources.</summary>
public static class SaveGameEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.SaveLoadMessageTypeEvent> SaveLoadMessageTypeHandlers =
        new(SourceEvents.SaveLoadMessageTypeEvent.Name);

    /// <summary>Raised for <c>SaveLoadMessageTypeEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveSaveLoadMessageType"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.SaveLoadMessageTypeEvent> OnSaveLoadMessageType
    {
        add => SaveLoadMessageTypeHandlers.Add(value);
        remove => SaveLoadMessageTypeHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::SaveLoadMessageTypeEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveSaveLoadMessageType(nint source) =>
        SourceEvents.SaveLoadMessageTypeEvent.ObserveSource(source);
}
