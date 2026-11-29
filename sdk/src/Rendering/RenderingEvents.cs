namespace F4Forge.Rendering;

using F4Forge.Bridge;

/// <summary>Notifications delivered synchronously by the attached native event sources.</summary>
public static class RenderingEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.BSProceduralGeomEvent> ProceduralGeomHandlers =
        new(SourceEvents.BSProceduralGeomEvent.Name);

    /// <summary>Raised for <c>BSProceduralGeomEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveProceduralGeom"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BSProceduralGeomEvent> OnProceduralGeom
    {
        add => ProceduralGeomHandlers.Add(value);
        remove => ProceduralGeomHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BSProceduralGeomEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveProceduralGeom(nint source) =>
        SourceEvents.BSProceduralGeomEvent.ObserveSource(source);
}
