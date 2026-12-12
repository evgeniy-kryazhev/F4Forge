using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Sends the engine's container changed notification without moving any items, so scripts and
/// plugins that listen for container changes, including <see cref="Events.ContainerChangedEvent"/>, learn
/// about a change made by other means, such as <see cref="AddInventoryListItem"/>.</summary>
/// <param name="Item">The base item that moved. It is the operation's form.</param>
/// <param name="Count">The positive number of items that moved.</param>
/// <param name="OldContainer">The container the items left; null when they came from the world.</param>
/// <param name="NewContainer">The container that received the items; null when they left to the world.</param>
/// <remarks>At least one container is required, and the two must differ.</remarks>
public sealed record SendContainerChanged(Form Item, int Count, Reference? OldContainer, Reference? NewContainer)
    : FormOperation(Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.send_container_changed";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Session,
        ItemFormId = Item.FormId,
        Count,
        OldContainerFormId = OldContainer?.FormId,
        NewContainerFormId = NewContainer?.FormId
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
        if (OldContainer is null && NewContainer is null)
        {
            throw new ArgumentException("Name the old container, the new container, or both.");
        }
        if (OldContainer is not null && NewContainer is not null && OldContainer.FormId == NewContainer.FormId)
        {
            throw new ArgumentException("The old and new containers must differ.");
        }
        foreach (var container in new[] { OldContainer, NewContainer })
        {
            if (container is not null && (container.Session != Item.Session || !ReferenceEquals(container.Messages, messages)))
            {
                throw new ArgumentException("Each container must belong to the item's game session and plugin scope.");
            }
        }
    }
}
