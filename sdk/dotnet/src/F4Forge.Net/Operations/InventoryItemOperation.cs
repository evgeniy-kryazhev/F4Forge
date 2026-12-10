using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;

namespace F4Forge.Net.Operations;

/// <summary>Validates the shared identity of an inventory owner and an item form.</summary>
/// <param name="Owner">The reference that owns the inventory.</param>
/// <param name="Item">The base item form in the same plugin scope and session.</param>
public abstract record InventoryItemOperation(Reference Owner, Form Item) : FormOperation(Owner)
{
    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentNullException.ThrowIfNull(Owner);
        ArgumentNullException.ThrowIfNull(Item);
        if (!ReferenceEquals(Owner, Form) || Owner.Session == 0 || Owner.Session != Item.Session ||
            !ReferenceEquals(Item.Messages, messages))
        {
            throw new ArgumentException("The inventory owner and item must belong to the same game session and plugin scope.");
        }
    }
}
