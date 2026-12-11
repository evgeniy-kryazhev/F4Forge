using F4Forge.Net.Events;

namespace F4Forge.Net.Inventory.Events;

/// <summary>Items moved into, out of, or between containers.</summary>
/// <param name="OldContainerFormId">The reference that held the items, or zero when they came from the world or were created.</param>
/// <param name="NewContainerFormId">The reference that now holds the items, or zero when they were dropped or destroyed.</param>
/// <param name="ItemFormId">The base item ID.</param>
/// <param name="Count">The number of items moved.</param>
/// <param name="ReferenceFormId">The moved world reference, or zero when the items had none.</param>
public sealed record ContainerChangedEvent(
    uint OldContainerFormId,
    uint NewContainerFormId,
    uint ItemFormId,
    int Count,
    uint ReferenceFormId) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.container.changed";
}
