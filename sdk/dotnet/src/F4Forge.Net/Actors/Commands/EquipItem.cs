using F4Forge.Net.Inventory;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Equips one exact inventory stack of an actor immediately, including its modifications.
/// Returns the engine's result. Fails if the stack changed since it was read or is already equipped.</summary>
/// <param name="Item">The stack descriptor; its owner must be an actor.</param>
/// <param name="Count">The positive number of items to equip, at most the stack's count.</param>
/// <param name="PlaySounds">Whether the engine plays equip sounds.</param>
public sealed record EquipItem(InventoryItemInstance Item, int Count = 1, bool PlaySounds = false)
    : ActorItemOperation(Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.equip_item";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        Count,
        PlaySounds
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
    }
}
