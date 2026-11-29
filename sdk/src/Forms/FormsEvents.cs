namespace F4Forge.Forms;

using F4Forge.Bridge;

/// <summary>Forms notifications delivered on the publishing thread.</summary>
public static partial class FormsEvents
{
    private static readonly Bridge.NamedEvent<Events.BGSHotloadCompletedEvent> BGSHotloadCompletedEventHandlers =
        new(Events.BGSHotloadCompletedEvent.Name);

    /// <summary>Raised for <c>BGSHotloadCompletedEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="TESDataHandler.ObserveBGSHotloadCompletedEvent"/>.</remarks>
    public static event EventHandler<Events.BGSHotloadCompletedEvent> OnBGSHotloadCompleted
    {
        add => BGSHotloadCompletedEventHandlers.Add(value);
        remove => BGSHotloadCompletedEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TESFormDeleteEvent> TESFormDeleteEventHandlers =
        new(Events.TESFormDeleteEvent.Name);

    /// <summary>Raised for <c>TESFormDeleteEvent</c>.</summary>
    public static event EventHandler<Events.TESFormDeleteEvent> OnFormDeleted
    {
        add => TESFormDeleteEventHandlers.Add(value);
        remove => TESFormDeleteEventHandlers.Remove(value);
    }
}
