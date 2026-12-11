using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads one stack again; fails if the stack changed since it was read.</summary>
/// <param name="Item">The stack descriptor.</param>
public sealed record GetInventoryItem(InventoryItemInstance Item) : InventoryItemInstanceOperation(Item), IQuery<InventoryItemSnapshot>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.item";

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
