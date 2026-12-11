using F4Forge.Net.Inventory;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Actors.Commands;

/// <summary>Unequips one exact inventory stack of an actor immediately. Returns the engine's result.
/// Fails if the stack changed since it was read or is not equipped.</summary>
/// <param name="Item">The stack descriptor; its owner must be an actor.</param>
/// <param name="PlaySounds">Whether the engine plays unequip sounds.</param>
public sealed record UnequipItem(InventoryItemInstance Item, bool PlaySounds = false) : ActorItemOperation(Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "actors.unequip_item";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        PlaySounds
    };
}
