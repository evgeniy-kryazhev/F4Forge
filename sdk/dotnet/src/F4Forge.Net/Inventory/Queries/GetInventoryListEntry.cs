using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads where a base item sits in the owner's inventory list and how many copies the list and the owner report.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
public sealed record GetInventoryListEntry(Reference Owner, Form Item) : InventoryItemOperation(Owner, Item), IQuery<InventoryListEntry>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.list_entry";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        ItemFormId = Item.FormId
    };
}
