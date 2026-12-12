using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Removes items directly from one stack of the owner's inventory list. The list changes directly: no container events are sent and scripts are not notified. Use <see cref="SendContainerChanged"/> to announce the change when listeners need it. Fails if the stack changed since it was read.</summary>
/// <param name="Item">The stack descriptor.</param>
/// <param name="Count">The positive number of items to remove, at most the stack's count.</param>
/// <remarks>Fails when the stack is equipped, so actors keep a consistent equipped state.</remarks>
public sealed record RemoveInventoryListStack(InventoryItemInstance Item, int Count) : InventoryItemInstanceOperation(Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.list_remove_stack";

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
