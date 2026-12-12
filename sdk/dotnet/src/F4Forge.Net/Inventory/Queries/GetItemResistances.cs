using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads the resistance per damage type of one stack, as the Pip-Boy item card computes it, including the stack's modifications. Items without resistances report an empty list. Fails if the stack changed since it was read.</summary>
/// <param name="Item">The stack descriptor.</param>
/// <param name="Scale">A multiplier the engine applies to the values, from 0 to 1000; 1 reports them unchanged.</param>
public sealed record GetItemResistances(InventoryItemInstance Item, float Scale = 1) : InventoryItemInstanceOperation(Item), IQuery<IReadOnlyList<ItemTypeValue>>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.item_resistances";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        Scale
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!float.IsFinite(Scale) || Scale < 0 || Scale > 1000)
        {
            throw new ArgumentOutOfRangeException(nameof(Scale), Scale, "The scale must be a finite number from 0 to 1000.");
        }
    }
}
