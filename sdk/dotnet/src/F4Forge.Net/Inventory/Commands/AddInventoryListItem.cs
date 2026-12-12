using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Adds copies of a base item directly to the owner's inventory list as a new stack. The list changes directly: no container events are sent and scripts are not notified. Use <see cref="SendContainerChanged"/> to announce the change when listeners need it.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
/// <param name="Count">The positive number of copies to add.</param>
/// <remarks>Fails when the owner has no inventory list; see <see cref="CreateInventoryList"/>.</remarks>
public sealed record AddInventoryListItem(Reference Owner, Form Item, int Count) : InventoryItemOperation(Owner, Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.list_add_item";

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
