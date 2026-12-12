using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads the count, stack count, total weight and quest item count of a base item in an inventory.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
public sealed record GetInventoryItemTotals(Reference Owner, Form Item)
    : InventoryItemOperation(Owner, Item), IQuery<InventoryItemTotals>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.item_totals";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        ItemFormId = Item.FormId
    };
}
