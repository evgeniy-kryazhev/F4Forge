using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Adds copies of a base item through the engine's inventory insertion (<c>TESObjectREFR::AddInventoryItem</c>), optionally naming the container the items came from. <see cref="AddItem"/> uses the container-transfer path instead. Query the inventory to confirm the resulting count.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
/// <param name="Count">The positive number of copies to add.</param>
/// <param name="Source">The container the items came from, reported to listeners; null when they come from nowhere.</param>
public sealed record AddInventoryItem(Reference Owner, Form Item, int Count, Reference? Source = null) : InventoryItemOperation(Owner, Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.add_inventory_item";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        ItemFormId = Item.FormId,
        Count,
        SourceFormId = Source?.FormId
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
        if (Source is not null && (Source.Session != Owner.Session || !ReferenceEquals(Source.Messages, messages)))
        {
            throw new ArgumentException("The source must belong to the owner's game session and plugin scope.", nameof(Source));
        }
    }
}
