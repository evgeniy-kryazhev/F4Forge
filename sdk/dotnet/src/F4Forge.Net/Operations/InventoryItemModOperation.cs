using F4Forge.Net.Inventory;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;

namespace F4Forge.Net.Operations;

/// <summary>Validates an inventory stack descriptor and an object modification from the same session.</summary>
/// <param name="Item">The stack descriptor.</param>
/// <param name="Mod">The object modification.</param>
/// <param name="AttachIndex">Optional attach slot index from 0 to 127.</param>
public abstract record InventoryItemModOperation(InventoryItemInstance Item, ObjectMod Mod, int? AttachIndex)
    : InventoryItemInstanceOperation(Item)
{
    /// <summary>The largest attach slot index the engine accepts.</summary>
    public const int MaxAttachIndex = 127;

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentNullException.ThrowIfNull(Mod);
        if (!ReferenceEquals(Mod.Messages, messages) || Mod.Session != Item.Owner.Session)
        {
            throw new ArgumentException("The modification must belong to the owner's game session and plugin scope.");
        }
        if (AttachIndex is { } attachIndex)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(attachIndex);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(attachIndex, MaxAttachIndex);
        }
    }
}
