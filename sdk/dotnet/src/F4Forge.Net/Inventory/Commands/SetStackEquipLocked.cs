using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Locks or unlocks the equip state of one stack, so the owner cannot equip or unequip it, for example through the Pip-Boy. Fails if the stack changed since it was read.</summary>
/// <param name="Item">The stack descriptor.</param>
/// <param name="Locked">Whether to lock the stack's equip state.</param>
public sealed record SetStackEquipLocked(InventoryItemInstance Item, bool Locked) : InventoryItemInstanceOperation(Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.set_stack_equip_locked";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        Locked
    };
}
