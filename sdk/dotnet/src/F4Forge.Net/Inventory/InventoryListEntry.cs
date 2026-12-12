namespace F4Forge.Net.Inventory;

/// <summary>Where a base item sits in an inventory list and how many copies are counted.</summary>
/// <param name="Index">The item's position in the owner's inventory list; null when the list does not hold it.</param>
/// <param name="ListCount">The number of copies counted by the inventory list.</param>
/// <param name="ObjectCount">The number of copies the owner reference reports for the item.</param>
public sealed record InventoryListEntry(uint? Index, uint ListCount, uint ObjectCount);
