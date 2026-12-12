using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Sets the condition of one stack, as reported by <see cref="InventoryItemSnapshot.HealthPercent"/>.
/// When the stack holds several items, the engine can split off the changed stack. Fails if the stack
/// changed since it was read; read the inventory again afterwards.</summary>
/// <param name="Item">The stack descriptor.</param>
/// <param name="Health">The condition as a fraction from 0 to 1.</param>
public sealed record SetItemHealth(InventoryItemInstance Item, float Health) : InventoryItemInstanceOperation(Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.set_item_health";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        Health
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        if (!float.IsFinite(Health) || Health < 0 || Health > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(Health), Health, "The health must be a fraction from 0 to 1.");
        }
    }
}
