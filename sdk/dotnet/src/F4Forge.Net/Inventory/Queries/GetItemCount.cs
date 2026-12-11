using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads the number of copies of a base item in an inventory on the game thread.
/// A null result means the engine could not report a count.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
public sealed record GetItemCount(Reference Owner, Form Item) : InventoryItemOperation(Owner, Item), IQuery<uint?>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.item_count";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        ItemFormId = Item.FormId
    };
}
