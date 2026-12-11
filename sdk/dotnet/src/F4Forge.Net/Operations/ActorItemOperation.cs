using F4Forge.Net.Inventory;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;

namespace F4Forge.Net.Operations;

/// <summary>Validates an inventory stack descriptor whose owner must be an actor.</summary>
/// <param name="Item">The stack descriptor.</param>
public abstract record ActorItemOperation(InventoryItemInstance Item) : InventoryItemInstanceOperation(Item)
{
    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!Item.Owner.Is<Actor>())
        {
            throw new ArgumentException("The inventory owner must be an actor.", nameof(Item));
        }
    }
}
