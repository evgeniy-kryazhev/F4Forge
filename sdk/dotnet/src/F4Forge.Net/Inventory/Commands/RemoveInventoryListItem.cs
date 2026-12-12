using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Removes items directly from the first stack of a base item in the owner's inventory list. The list changes directly: no container events are sent and scripts are not notified. Use <see cref="SendContainerChanged"/> to announce the change when listeners need it.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
/// <param name="Count">The positive number of items to remove, at most the first stack's count.</param>
/// <remarks>Fails when the first stack is equipped, so actors keep a consistent equipped state.</remarks>
public sealed record RemoveInventoryListItem(Reference Owner, Form Item, int Count) : InventoryItemOperation(Owner, Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.list_remove_item";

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
