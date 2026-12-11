using F4Forge.Net.Events;

namespace F4Forge.Net.Inventory.Events;

/// <summary>The player's inventory changed. Other inventories are not reported.</summary>
/// <param name="OwnerFormId">The inventory owner reference ID.</param>
/// <param name="ChangeType">One of the <see cref="InventoryChangeType"/> values.</param>
/// <param name="ItemFormId">The affected base item ID, or zero when the change has no item.</param>
/// <param name="Count">The count reported by the engine for this change.</param>
/// <param name="StackIndex">The affected stack position, as reported by the engine.</param>
public sealed record InventoryChangedEvent(
    uint OwnerFormId,
    string ChangeType,
    uint ItemFormId,
    uint Count,
    uint StackIndex) : IGameEvent
{
    /// <inheritdoc />
    public static string EventName => "game.inventory.changed";
}
