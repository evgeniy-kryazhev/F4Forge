using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Finds the engine's inventory handle for a base item in an inventory. The engine creates
/// handles for items that menus display, such as the player's items and the items in an open barter menu.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
/// <remarks>The result is null when the engine has no handle for the item.</remarks>
public sealed record FindInventoryHandle(Reference Owner, Form Item) : InventoryItemOperation(Owner, Item), IQuery<uint?>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.find_handle";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        ItemFormId = Item.FormId
    };
}
