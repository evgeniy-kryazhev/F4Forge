using F4Forge.Net.Inventory;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Drops items from one exact inventory stack of an actor into the world at the actor.
/// Returns the form ID of the dropped reference, or null if the engine created none.
/// Fails if the stack changed since it was read.</summary>
/// <param name="Item">The stack descriptor; its owner must be an actor.</param>
/// <param name="Count">The positive number of items to drop, at most the stack's count.</param>
public sealed record DropItem(InventoryItemInstance Item, int Count) : ActorItemOperation(Item), ICommand<uint?>
{
    /// <inheritdoc />
    public override string MethodName => "actors.drop_item";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        Count
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
    }
}
