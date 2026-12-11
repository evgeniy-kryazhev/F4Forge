namespace F4Forge.Net.UI;

/// <summary>A copied entry from one of the active barter menu's inventory lists.</summary>
/// <param name="InventoryItemHandle">The engine's inventory item identifier; this is not a Form ID.</param>
/// <param name="StackIndices">The entry's inventory stack indices at the time of the query.</param>
public sealed record BarterInventoryEntry(uint InventoryItemHandle, IReadOnlyList<ushort> StackIndices);
