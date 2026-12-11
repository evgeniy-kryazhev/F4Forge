using System.Text;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Gives one stack a custom name. When the stack holds several items, the engine splits off
/// the renamed stack. Fails if the stack changed since it was read; read the inventory again afterwards.</summary>
/// <param name="Item">The stack descriptor.</param>
/// <param name="Name">The new name: non-empty, without NUL characters, at most <see cref="MaxNameBytes"/> UTF-8 bytes.</param>
public sealed record SetItemDisplayName(InventoryItemInstance Item, string Name) : InventoryItemInstanceOperation(Item), ICommand<bool>
{
    /// <summary>The longest accepted name in UTF-8 bytes.</summary>
    public const int MaxNameBytes = 256;

    /// <inheritdoc />
    public override string MethodName => "inventory.set_item_name";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Item.Owner.FormId,
        Item.Owner.Session,
        Item.ItemFormId,
        Item.StackIndex,
        Item.Fingerprint,
        Name
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentException.ThrowIfNullOrEmpty(Name);
        if (Name.Contains('\0') || Encoding.UTF8.GetByteCount(Name) > MaxNameBytes)
        {
            throw new ArgumentException($"The name must have at most {MaxNameBytes} UTF-8 bytes and no NUL characters.", nameof(Name));
        }
    }
}
