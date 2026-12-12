using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads the engine state of one stack: whether the engine reports it as equipped, its equip lock, whether it is temporary, and the display name of its extra data. Fails if the stack changed since it was read.</summary>
/// <param name="Item">The stack descriptor.</param>
public sealed record GetInventoryStackStatus(InventoryItemInstance Item) : InventoryItemInstanceOperation(Item), IQuery<InventoryStackStatus>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.stack_status";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint
    };
}
