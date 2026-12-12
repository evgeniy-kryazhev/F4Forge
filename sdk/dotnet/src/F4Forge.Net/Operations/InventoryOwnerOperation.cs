using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;

namespace F4Forge.Net.Operations;

/// <summary>Validates the plugin scope of an inventory owner.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory; it is the operation's form.</param>
public abstract record InventoryOwnerOperation(Reference Owner) : FormOperation(Owner)
{
    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        // A record copy must not redirect the wire target after ownership validation.
        if (!ReferenceEquals(Owner, Form))
        {
            throw new ArgumentException("The owner must match the operation's form identity.");
        }
    }
}
