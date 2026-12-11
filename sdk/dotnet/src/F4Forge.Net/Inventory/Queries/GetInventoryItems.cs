using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads one page of the stacks in an inventory, with modifications and names.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Offset">Index of the first stack to return.</param>
/// <param name="Limit">Maximum number of stacks, from 1 to <see cref="FormPaging.MaxLimit"/>.</param>
public sealed record GetInventoryItems(Reference Owner, int Offset = 0, int Limit = FormPaging.DefaultLimit)
    : FormOperation(Owner), IQuery<InventoryItemPage>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.items";

    /// <inheritdoc />
    public override object Arguments => new { Owner.FormId, Owner.Session, Offset, Limit };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        // A record copy must not redirect the wire target after ownership validation.
        if (!ReferenceEquals(Owner, Form))
        {
            throw new ArgumentException("The owner must match the operation's form identity.");
        }
        FormPaging.Validate(Offset, Limit);
    }
}
