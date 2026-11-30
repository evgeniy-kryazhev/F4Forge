namespace F4Forge.UI;

using F4Forge.Bridge;

public static partial class UIEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.CurrentRadsDisplayMagnitude> CurrentRadsDisplayMagnitudeHandlers =
        new(SourceEvents.CurrentRadsDisplayMagnitude.Name);

    /// <summary>Raised for <c>CurrentRadsDisplayMagnitude</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveCurrentRadsDisplayMagnitude"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.CurrentRadsDisplayMagnitude> OnCurrentRadsDisplayMagnitude
    {
        add => CurrentRadsDisplayMagnitudeHandlers.Add(value);
        remove => CurrentRadsDisplayMagnitudeHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::CurrentRadsDisplayMagnitude&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveCurrentRadsDisplayMagnitude(nint source) =>
        SourceEvents.CurrentRadsDisplayMagnitude.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.CurrentRadsPercentOfLethal> CurrentRadsPercentOfLethalHandlers =
        new(SourceEvents.CurrentRadsPercentOfLethal.Name);

    /// <summary>Raised for <c>CurrentRadsPercentOfLethal</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveCurrentRadsPercentOfLethal"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.CurrentRadsPercentOfLethal> OnCurrentRadsPercentOfLethal
    {
        add => CurrentRadsPercentOfLethalHandlers.Add(value);
        remove => CurrentRadsPercentOfLethalHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::CurrentRadsPercentOfLethal&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveCurrentRadsPercentOfLethal(nint source) =>
        SourceEvents.CurrentRadsPercentOfLethal.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.HUDPerkVaultBoySwfDisplayEvent> HUDPerkVaultBoySwfDisplayHandlers =
        new(SourceEvents.HUDPerkVaultBoySwfDisplayEvent.Name);

    /// <summary>Raised for <c>HUDPerkVaultBoySwfDisplayEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveHUDPerkVaultBoySwfDisplay"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.HUDPerkVaultBoySwfDisplayEvent> OnHUDPerkVaultBoySwfDisplay
    {
        add => HUDPerkVaultBoySwfDisplayHandlers.Add(value);
        remove => HUDPerkVaultBoySwfDisplayHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::HUDPerkVaultBoySwfDisplayEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveHUDPerkVaultBoySwfDisplay(nint source) =>
        SourceEvents.HUDPerkVaultBoySwfDisplayEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.PlayerAmmoCountEvent> PlayerAmmoCountHandlers =
        new(SourceEvents.PlayerAmmoCountEvent.Name);

    /// <summary>Raised for <c>PlayerAmmoCountEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerAmmoCount"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.PlayerAmmoCountEvent> OnPlayerAmmoCount
    {
        add => PlayerAmmoCountHandlers.Add(value);
        remove => PlayerAmmoCountHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::PlayerAmmoCountEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerAmmoCount(nint source) =>
        SourceEvents.PlayerAmmoCountEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.PlayerWeaponReloadEvent> PlayerWeaponReloadHandlers =
        new(SourceEvents.PlayerWeaponReloadEvent.Name);

    /// <summary>Raised for <c>PlayerWeaponReloadEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerWeaponReload"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.PlayerWeaponReloadEvent> OnPlayerWeaponReload
    {
        add => PlayerWeaponReloadHandlers.Add(value);
        remove => PlayerWeaponReloadHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::PlayerWeaponReloadEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerWeaponReload(nint source) =>
        SourceEvents.PlayerWeaponReloadEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.ChargenCharacterUpdateEvent> ChargenCharacterUpdateHandlers =
        new(SourceEvents.ChargenCharacterUpdateEvent.Name);

    /// <summary>Raised for <c>ChargenCharacterUpdateEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveChargenCharacterUpdate"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.ChargenCharacterUpdateEvent> OnChargenCharacterUpdate
    {
        add => ChargenCharacterUpdateHandlers.Add(value);
        remove => ChargenCharacterUpdateHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::ChargenCharacterUpdateEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveChargenCharacterUpdate(nint source) =>
        SourceEvents.ChargenCharacterUpdateEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.QueueSurvivalBumpDownMessage> QueueSurvivalBumpDownMessageHandlers =
        new(SourceEvents.QueueSurvivalBumpDownMessage.Name);

    /// <summary>Raised for <c>QueueSurvivalBumpDownMessage</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveQueueSurvivalBumpDownMessage"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.QueueSurvivalBumpDownMessage> OnQueueSurvivalBumpDownMessage
    {
        add => QueueSurvivalBumpDownMessageHandlers.Add(value);
        remove => QueueSurvivalBumpDownMessageHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::QueueSurvivalBumpDownMessage&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveQueueSurvivalBumpDownMessage(nint source) =>
        SourceEvents.QueueSurvivalBumpDownMessage.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.RequestHUDModesEvent> RequestHUDModesHandlers =
        new(SourceEvents.RequestHUDModesEvent.Name);

    /// <summary>Raised for <c>RequestHUDModesEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveRequestHUDModes"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.RequestHUDModesEvent> OnRequestHUDModes
    {
        add => RequestHUDModesHandlers.Add(value);
        remove => RequestHUDModesHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::RequestHUDModesEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveRequestHUDModes(nint source) =>
        SourceEvents.RequestHUDModesEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.SPECIALMenuEventNameChangedEvent> SPECIALMenuNameChangedHandlers =
        new(SourceEvents.SPECIALMenuEventNameChangedEvent.Name);

    /// <summary>Raised for <c>SPECIALMenuEvent::NameChangedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveSPECIALMenuNameChanged"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.SPECIALMenuEventNameChangedEvent> OnSPECIALMenuNameChanged
    {
        add => SPECIALMenuNameChangedHandlers.Add(value);
        remove => SPECIALMenuNameChangedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::SPECIALMenuEvent::NameChangedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveSPECIALMenuNameChanged(nint source) =>
        SourceEvents.SPECIALMenuEventNameChangedEvent.ObserveSource(source);
}
