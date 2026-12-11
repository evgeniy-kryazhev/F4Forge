using F4Forge.Net.Objects;

namespace F4Forge.Net.Inventory;

/// <summary>Identifies one stack in an inventory. Stacks have no persistent ID, so the descriptor
/// stores the stack position and a fingerprint of its state; any change to the stack invalidates it.
/// Operations on a changed stack fail with "The inventory item changed. Read the inventory again."</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="ItemFormId">Base item form.</param>
/// <param name="StackIndex">Position of the stack among the stacks of the same base item.</param>
/// <param name="Fingerprint">Fingerprint read with the stack.</param>
public sealed record InventoryItemInstance(Reference Owner, uint ItemFormId, uint StackIndex, ulong Fingerprint)
{
    /// <summary>Creates a descriptor for a stack read from the owner's inventory.</summary>
    /// <param name="owner">The reference whose inventory was read.</param>
    /// <param name="item">A stack from that inventory.</param>
    /// <returns>A descriptor naming the stack.</returns>
    public static InventoryItemInstance Of(Reference owner, InventoryItemSnapshot item)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(item);
        return new InventoryItemInstance(owner, item.ItemFormId, item.StackIndex, item.Fingerprint);
    }
}
