using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads the inventory item that an engine inventory handle refers to, such as
/// <see cref="UI.BarterInventoryEntry.InventoryItemHandle"/> or a handle from <see cref="FindInventoryHandle"/>.</summary>
/// <param name="Handle">The engine's inventory handle; this is not a Form ID.</param>
/// <remarks>The result is null when the engine no longer knows the handle.</remarks>
public sealed record GetInventoryHandleItem(uint Handle) : IQuery<InventoryHandleItem?>
{
    /// <inheritdoc />
    public string MethodName => "inventory.handle_item";

    /// <inheritdoc />
    public object Arguments => new { Handle };
}
