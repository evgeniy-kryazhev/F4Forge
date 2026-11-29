namespace F4Forge.Resources;

using F4Forge.Bridge;

/// <summary>Notifications delivered synchronously by the attached native event sources.</summary>
public static class ResourceEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.BSResourceArchive2ClearRegistryEvent> ResourceArchive2ClearRegistryHandlers =
        new(SourceEvents.BSResourceArchive2ClearRegistryEvent.Name);

    /// <summary>Raised for <c>BSResource::Archive2::ClearRegistryEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveResourceArchive2ClearRegistry"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BSResourceArchive2ClearRegistryEvent> OnResourceArchive2ClearRegistry
    {
        add => ResourceArchive2ClearRegistryHandlers.Add(value);
        remove => ResourceArchive2ClearRegistryHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BSResource::Archive2::ClearRegistryEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveResourceArchive2ClearRegistry(nint source) =>
        SourceEvents.BSResourceArchive2ClearRegistryEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BSResourceArchive2RegisteredEvent> ResourceArchive2RegisteredHandlers =
        new(SourceEvents.BSResourceArchive2RegisteredEvent.Name);

    /// <summary>Raised for <c>BSResource::Archive2::RegisteredEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveResourceArchive2Registered"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BSResourceArchive2RegisteredEvent> OnResourceArchive2Registered
    {
        add => ResourceArchive2RegisteredHandlers.Add(value);
        remove => ResourceArchive2RegisteredHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BSResource::Archive2::RegisteredEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveResourceArchive2Registered(nint source) =>
        SourceEvents.BSResourceArchive2RegisteredEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BSResourceArchive2StreamOpenedEvent> ResourceArchive2StreamOpenedHandlers =
        new(SourceEvents.BSResourceArchive2StreamOpenedEvent.Name);

    /// <summary>Raised for <c>BSResource::Archive2::StreamOpenedEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveResourceArchive2StreamOpened"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BSResourceArchive2StreamOpenedEvent> OnResourceArchive2StreamOpened
    {
        add => ResourceArchive2StreamOpenedHandlers.Add(value);
        remove => ResourceArchive2StreamOpenedHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BSResource::Archive2::StreamOpenedEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveResourceArchive2StreamOpened(nint source) =>
        SourceEvents.BSResourceArchive2StreamOpenedEvent.ObserveSource(source);
}
