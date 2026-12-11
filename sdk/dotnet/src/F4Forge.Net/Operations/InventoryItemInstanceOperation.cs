using F4Forge.Net.Inventory;
using F4Forge.Net.Messaging;

namespace F4Forge.Net.Operations;

/// <summary>Validates the owner scope and session of an inventory stack descriptor.</summary>
/// <param name="Item">The stack descriptor; its owner is the operation's form.</param>
public abstract record InventoryItemInstanceOperation(InventoryItemInstance Item) : FormOperation(Item?.Owner!)
{
    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        ArgumentNullException.ThrowIfNull(Item);
        base.Validate(messages);
        // A record copy must not redirect the wire target after ownership validation.
        if (!ReferenceEquals(Item.Owner, Form) || Item.Owner.Session == 0 || Item.ItemFormId == 0)
        {
            throw new ArgumentException("The item must name a base item in the owner's game session and plugin scope.");
        }
    }
}
