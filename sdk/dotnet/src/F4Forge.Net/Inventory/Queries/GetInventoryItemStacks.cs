using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads every stack of one base item in an inventory, without paging through the whole inventory. Use <see cref="InventoryItemInstance.Of"/> to name a returned stack.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
/// <remarks>The list is empty when the inventory does not hold the item.</remarks>
public sealed record GetInventoryItemStacks(Reference Owner, Form Item) : InventoryItemOperation(Owner, Item), IQuery<IReadOnlyList<InventoryItemSnapshot>>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.item_stacks";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        ItemFormId = Item.FormId
    };
}
