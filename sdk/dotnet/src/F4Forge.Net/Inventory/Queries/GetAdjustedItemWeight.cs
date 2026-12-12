using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads the weight of one item of a stack before and after the owner's adjustments, such as perks that make items weightless. Fails if the stack changed since it was read.</summary>
/// <param name="Item">The stack descriptor.</param>
public sealed record GetAdjustedItemWeight(InventoryItemInstance Item) : InventoryItemInstanceOperation(Item), IQuery<AdjustedItemWeight>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.adjusted_item_weight";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint
    };
}
