namespace F4Forge.Net.Inventory;

/// <summary>One page of an inventory's stacks.</summary>
/// <param name="Items">Stacks on this page.</param>
/// <param name="NextOffset">Offset of the next page, or null when this is the last page.</param>
public sealed record InventoryItemPage(IReadOnlyList<InventoryItemSnapshot> Items, int? NextOffset);
