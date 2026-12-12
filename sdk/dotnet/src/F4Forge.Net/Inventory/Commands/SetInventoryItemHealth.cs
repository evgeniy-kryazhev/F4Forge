using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Sets the condition of every stack of a base item, as reported by <see cref="InventoryItemSnapshot.HealthPercent"/>. Whole stacks change; their items are not split. Stack descriptors read before the call become invalid.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
/// <param name="Health">The condition as a fraction from 0 to 1.</param>
/// <remarks>The result is the number of stacks written; zero when the inventory does not hold the item.</remarks>
public sealed record SetInventoryItemHealth(Reference Owner, Form Item, float Health) : InventoryItemOperation(Owner, Item), ICommand<uint>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.set_all_item_health";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        ItemFormId = Item.FormId,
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
