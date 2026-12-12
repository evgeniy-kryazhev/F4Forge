using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Locks or unlocks the equip state of a base item in an inventory, so the owner cannot equip or unequip it. To lock one stack, use <see cref="SetStackEquipLocked"/>.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
/// <param name="Locked">Whether to lock the item's equip state.</param>
public sealed record SetItemEquipLocked(Reference Owner, Form Item, bool Locked) : InventoryItemOperation(Owner, Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.set_equip_locked";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        ItemFormId = Item.FormId,
        Locked
    };
}
