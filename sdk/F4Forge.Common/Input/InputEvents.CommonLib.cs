namespace F4Forge.Input;

using F4Forge.Bridge;

public static partial class InputEvents
{
    private static readonly Bridge.NamedEvent<Events.DeviceConnectEvent> DeviceConnectEventHandlers =
        new(Events.DeviceConnectEvent.Name);

    /// <summary>Raised for <c>DeviceConnectEvent</c>.</summary>
    public static event EventHandler<Events.DeviceConnectEvent> OnDeviceConnect
    {
        add => DeviceConnectEventHandlers.Add(value);
        remove => DeviceConnectEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.IdleInputEvent> IdleInputEventHandlers =
        new(Events.IdleInputEvent.Name);

    /// <summary>Raised for <c>IdleInputEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BSIdleInputWatcher.ObserveIdleInputEvent"/>.</remarks>
    public static event EventHandler<Events.IdleInputEvent> OnIdleInput
    {
        add => IdleInputEventHandlers.Add(value);
        remove => IdleInputEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.InputEnableLayerDestroyedEvent> InputEnableLayerDestroyedEventHandlers =
        new(Events.InputEnableLayerDestroyedEvent.Name);

    /// <summary>Raised for <c>InputEnableLayerDestroyedEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BSInputEnableManager.ObserveInputEnableLayerDestroyedEvent"/>.</remarks>
    public static event EventHandler<Events.InputEnableLayerDestroyedEvent> OnInputEnableLayerDestroyed
    {
        add => InputEnableLayerDestroyedEventHandlers.Add(value);
        remove => InputEnableLayerDestroyedEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.KinectEvent> KinectEventHandlers =
        new(Events.KinectEvent.Name);

    /// <summary>Raised for <c>KinectEvent</c>.</summary>
    public static event EventHandler<Events.KinectEvent> OnKinect
    {
        add => KinectEventHandlers.Add(value);
        remove => KinectEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.OtherEventEnabledEvent> OtherEventEnabledEventHandlers =
        new(Events.OtherEventEnabledEvent.Name);

    /// <summary>Raised for <c>OtherEventEnabledEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BSInputEnableManager.ObserveOtherEventEnabledEvent"/>.</remarks>
    public static event EventHandler<Events.OtherEventEnabledEvent> OnOtherEventEnabled
    {
        add => OtherEventEnabledEventHandlers.Add(value);
        remove => OtherEventEnabledEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.ThumbstickEvent> ThumbstickEventHandlers =
        new(Events.ThumbstickEvent.Name);

    /// <summary>Raised for <c>ThumbstickEvent</c>.</summary>
    public static event EventHandler<Events.ThumbstickEvent> OnThumbstick
    {
        add => ThumbstickEventHandlers.Add(value);
        remove => ThumbstickEventHandlers.Remove(value);
    }

    private static readonly Bridge.NamedEvent<Events.UserEventEnabledEvent> UserEventEnabledEventHandlers =
        new(Events.UserEventEnabledEvent.Name);

    /// <summary>Raised for <c>UserEventEnabledEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BSInputEnableManager.ObserveUserEventEnabledEvent"/>.</remarks>
    public static event EventHandler<Events.UserEventEnabledEvent> OnUserEventEnabled
    {
        add => UserEventEnabledEventHandlers.Add(value);
        remove => UserEventEnabledEventHandlers.Remove(value);
    }
}
