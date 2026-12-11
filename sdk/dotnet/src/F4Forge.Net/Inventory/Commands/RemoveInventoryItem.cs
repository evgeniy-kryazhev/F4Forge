using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Removes items from one stack; fails if the stack changed since it was read.</summary>
/// <param name="Item">The stack descriptor.</param>
/// <param name="Count">The positive number of items to remove, at most the stack's count.</param>
public sealed record RemoveInventoryItem(InventoryItemInstance Item, int Count) : InventoryItemInstanceOperation(Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.remove_item";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        Count
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
    }
}
