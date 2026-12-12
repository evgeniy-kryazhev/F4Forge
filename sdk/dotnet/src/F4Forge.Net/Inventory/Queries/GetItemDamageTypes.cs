using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads the damage per damage type of one stack, as the Pip-Boy item card computes it, including the stack's modifications. Items that deal no damage report an empty list. Fails if the stack changed since it was read.</summary>
/// <param name="Item">The stack descriptor.</param>
public sealed record GetItemDamageTypes(InventoryItemInstance Item) : InventoryItemInstanceOperation(Item), IQuery<IReadOnlyList<ItemTypeValue>>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.item_damage_types";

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
