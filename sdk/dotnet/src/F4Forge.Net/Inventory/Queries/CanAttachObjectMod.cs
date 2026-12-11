using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Checks whether an object modification targets the stack's item type and fits one of its
/// attach slots, including slots provided by attached modifications.</summary>
/// <param name="Item">The stack descriptor.</param>
/// <param name="Mod">The modification to check.</param>
public sealed record CanAttachObjectMod(InventoryItemInstance Item, ObjectMod Mod)
    : InventoryItemModOperation(Item, Mod, null), IQuery<ObjectModAttachCheck>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.can_attach_item_mod";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        ModFormId = Mod.FormId,
        ModSession = Mod.Session
    };
}
