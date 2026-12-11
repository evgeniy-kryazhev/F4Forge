using F4Forge.Net.Events;

namespace F4Forge.Net.UI.Events;

/// <summary>An item was modified at a workbench or inspect menu.</summary>
/// <param name="OwnerFormId">The reference whose inventory holds the item.</param>
/// <param name="ItemFormId">The base item ID.</param>
/// <param name="AddedModFormIds">Object mods added to the item; empty when the result could not be read.</param>
/// <param name="RemovedModFormIds">Object mods removed from the item; empty when the result could not be read.</param>
public sealed record ItemModdedEvent(
    uint OwnerFormId,
    uint ItemFormId,
    IReadOnlyList<uint> AddedModFormIds,
    IReadOnlyList<uint> RemovedModFormIds) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.item.modded";
}
