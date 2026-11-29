namespace F4Forge.Forms;

using F4Forge.Bridge;

public static partial class FormsEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.TESFormIDRemapEvent> FormIDRemapHandlers =
        new(SourceEvents.TESFormIDRemapEvent.Name);

    /// <summary>Raised for <c>TESFormIDRemapEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveFormIDRemap"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESFormIDRemapEvent> OnFormIDRemap
    {
        add => FormIDRemapHandlers.Add(value);
        remove => FormIDRemapHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESFormIDRemapEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveFormIDRemap(nint source) =>
        SourceEvents.TESFormIDRemapEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESUniqueIDChangeEvent> UniqueIDChangeHandlers =
        new(SourceEvents.TESUniqueIDChangeEvent.Name);

    /// <summary>Raised for <c>TESUniqueIDChangeEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveUniqueIDChange"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESUniqueIDChangeEvent> OnUniqueIDChange
    {
        add => UniqueIDChangeHandlers.Add(value);
        remove => UniqueIDChangeHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESUniqueIDChangeEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveUniqueIDChange(nint source) =>
        SourceEvents.TESUniqueIDChangeEvent.ObserveSource(source);
}
