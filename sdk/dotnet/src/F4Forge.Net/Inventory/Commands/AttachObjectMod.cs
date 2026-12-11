using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Attaches an object modification to one inventory stack. When the stack holds several items,
/// the engine splits off the modified one. An equipped item on an actor is re-equipped to show the change.
/// Fails if the stack changed since it was read.</summary>
/// <param name="Item">The stack descriptor.</param>
/// <param name="Mod">The modification to attach.</param>
/// <param name="AttachIndex">Attach slot index from 0 to 127; null lets the engine choose.</param>
public sealed record AttachObjectMod(InventoryItemInstance Item, ObjectMod Mod, int? AttachIndex = null)
    : InventoryItemModOperation(Item, Mod, AttachIndex), ICommand<ObjectModChange>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.attach_item_mod";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        ModFormId = Mod.FormId,
        ModSession = Mod.Session,
        AttachIndex
    };
}
