using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Adds copies of a base item to an actor and wears them, as the engine does for outfits.</summary>
/// <param name="Owner">The actor reference; other references report false.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
/// <param name="Count">The positive number of copies to add.</param>
/// <param name="ForceEquip">Whether to equip even when the actor would not normally wear the item.</param>
/// <remarks>The result is the engine's report of whether the item is worn.</remarks>
public sealed record AddWornItem(Reference Owner, Form Item, int Count, bool ForceEquip = false) : InventoryItemOperation(Owner, Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.add_worn_item";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        ItemFormId = Item.FormId,
        Count,
        ForceEquip
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
    }
}
