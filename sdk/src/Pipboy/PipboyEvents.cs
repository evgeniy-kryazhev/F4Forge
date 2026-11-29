namespace F4Forge.Pipboy;

using F4Forge.Bridge;

/// <summary>Pipboy notifications delivered on the publishing thread.</summary>
public static partial class PipboyEvents
{
    private static readonly Bridge.NamedEvent<Events.PipboyLightEvent> PipboyLightEventHandlers =
        new(Events.PipboyLightEvent.Name);

    /// <summary>Raised for <c>PipboyLightEvent</c>.</summary>
    public static event EventHandler<Events.PipboyLightEvent> OnPipboyLight
    {
        add => PipboyLightEventHandlers.Add(value);
        remove => PipboyLightEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.PipboyValueChangedEvent> PipboyValueChangedEventHandlers =
        new(Events.PipboyValueChangedEvent.Name);

    /// <summary>Raised for <c>PipboyValueChangedEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="PipboyDataGroup.ObservePipboyValueChangedEvent"/>.</remarks>
    public static event EventHandler<Events.PipboyValueChangedEvent> OnPipboyValueChanged
    {
        add => PipboyValueChangedEventHandlers.Add(value);
        remove => PipboyValueChangedEventHandlers.Remove(value);
    }
}
