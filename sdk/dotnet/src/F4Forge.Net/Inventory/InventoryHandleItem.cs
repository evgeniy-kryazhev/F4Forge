namespace F4Forge.Net.Inventory;

/// <summary>The inventory item an engine inventory handle refers to.</summary>
/// <param name="OwnerFormId">The reference that owns the inventory; 0 when the owner is no longer loaded.</param>
/// <param name="ItemFormId">The base item form.</param>
/// <param name="Count">The number of items in all stacks.</param>
/// <param name="StackCount">The number of stacks.</param>
public sealed record InventoryHandleItem(uint OwnerFormId, uint ItemFormId, uint Count, uint StackCount);
