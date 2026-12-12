namespace F4Forge.Net.Inventory;

/// <summary>Totals over every stack of one base item in an inventory. All values are zero when the
/// inventory does not hold the item.</summary>
/// <param name="Count">Number of items in all stacks.</param>
/// <param name="StackCount">Number of stacks.</param>
/// <param name="TotalWeight">Weight of all items, including the weight of their modifications.</param>
/// <param name="QuestItemCount">Number of items marked as quest items.</param>
public sealed record InventoryItemTotals(uint Count, uint StackCount, float TotalWeight, uint QuestItemCount);
