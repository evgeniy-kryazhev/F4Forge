namespace F4Forge.UI;

using F4Forge.Bridge;

/// <summary>UI notifications delivered on the publishing thread.</summary>
public static partial class UIEvents
{
    private static readonly Bridge.NamedEvent<Events.ApplyColorUpdateEvent> ApplyColorUpdateEventHandlers =
        new(Events.ApplyColorUpdateEvent.Name);

    /// <summary>Raised for <c>ApplyColorUpdateEvent</c>.</summary>
    public static event EventHandler<Events.ApplyColorUpdateEvent> OnApplyColorUpdate
    {
        add => ApplyColorUpdateEventHandlers.Add(value);
        remove => ApplyColorUpdateEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.CanDisplayNextHUDMessage> CanDisplayNextHUDMessageHandlers =
        new(Events.CanDisplayNextHUDMessage.Name);

    /// <summary>Raised for <c>CanDisplayNextHUDMessage</c>.</summary>
    public static event EventHandler<Events.CanDisplayNextHUDMessage> OnCanDisplayNextHUDMessage
    {
        add => CanDisplayNextHUDMessageHandlers.Add(value);
        remove => CanDisplayNextHUDMessageHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.ColorUpdateEvent> ColorUpdateEventHandlers =
        new(Events.ColorUpdateEvent.Name);

    /// <summary>Raised for <c>ColorUpdateEvent</c>.</summary>
    public static event EventHandler<Events.ColorUpdateEvent> OnColorUpdate
    {
        add => ColorUpdateEventHandlers.Add(value);
        remove => ColorUpdateEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.HUDModeEvent> HUDModeEventHandlers =
        new(Events.HUDModeEvent.Name);

    /// <summary>Raised for <c>HUDModeEvent</c>.</summary>
    public static event EventHandler<Events.HUDModeEvent> OnHUDMode
    {
        add => HUDModeEventHandlers.Add(value);
        remove => HUDModeEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.MenuModeChangeEvent> MenuModeChangeEventHandlers =
        new(Events.MenuModeChangeEvent.Name);

    /// <summary>Raised for <c>MenuModeChangeEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="GameUI.ObserveMenuModeChangeEvent"/>.</remarks>
    public static event EventHandler<Events.MenuModeChangeEvent> OnMenuModeChange
    {
        add => MenuModeChangeEventHandlers.Add(value);
        remove => MenuModeChangeEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.MenuModeCounterChangedEvent> MenuModeCounterChangedEventHandlers =
        new(Events.MenuModeCounterChangedEvent.Name);

    /// <summary>Raised for <c>MenuModeCounterChangedEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="GameUI.ObserveMenuModeCounterChangedEvent"/>.</remarks>
    public static event EventHandler<Events.MenuModeCounterChangedEvent> OnMenuModeCounterChanged
    {
        add => MenuModeCounterChangedEventHandlers.Add(value);
        remove => MenuModeCounterChangedEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.PlayerCrosshairModeEvent> PlayerCrosshairModeEventHandlers =
        new(Events.PlayerCrosshairModeEvent.Name);

    /// <summary>Raised for <c>PlayerCrosshairModeEvent</c>.</summary>
    public static event EventHandler<Events.PlayerCrosshairModeEvent> OnPlayerCrosshairMode
    {
        add => PlayerCrosshairModeEventHandlers.Add(value);
        remove => PlayerCrosshairModeEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.SFRendererInitializedEvent> SFRendererInitializedEventHandlers =
        new(Events.SFRendererInitializedEvent.Name);

    /// <summary>Raised for <c>SFRendererInitializedEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BSScaleformRenderer.ObserveSFRendererInitializedEvent"/>.</remarks>
    public static event EventHandler<Events.SFRendererInitializedEvent> OnSFRendererInitialized
    {
        add => SFRendererInitializedEventHandlers.Add(value);
        remove => SFRendererInitializedEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.TutorialEvent> TutorialEventHandlers =
        new(Events.TutorialEvent.Name);

    /// <summary>Raised for <c>TutorialEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="GameUI.ObserveTutorialEvent"/>.</remarks>
    public static event EventHandler<Events.TutorialEvent> OnTutorial
    {
        add => TutorialEventHandlers.Add(value);
        remove => TutorialEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.UIAdvanceMenusFunctionCompleteEvent> UIAdvanceMenusFunctionCompleteEventHandlers =
        new(Events.UIAdvanceMenusFunctionCompleteEvent.Name);

    /// <summary>Raised for <c>UIAdvanceMenusFunctionCompleteEvent</c>.</summary>
    public static event EventHandler<Events.UIAdvanceMenusFunctionCompleteEvent> OnUIAdvanceMenusFunctionComplete
    {
        add => UIAdvanceMenusFunctionCompleteEventHandlers.Add(value);
        remove => UIAdvanceMenusFunctionCompleteEventHandlers.Remove(value);
    }
}
