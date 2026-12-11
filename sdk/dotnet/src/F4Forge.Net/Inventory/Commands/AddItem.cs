using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Adds copies of a base item to an inventory on the game thread.
/// The response acknowledges the engine call; query the inventory to confirm the resulting count.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
/// <param name="Count">The positive number of copies to add.</param>
public sealed record AddItem(Reference Owner, Form Item, int Count) : InventoryItemOperation(Owner, Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.add_item";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        ItemFormId = Item.FormId,
        Count
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
    }
}
