using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Adds copies of a base item to an inventory on the game thread.
/// The response acknowledges the engine call; query the inventory to confirm the resulting count.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Item">A concrete inventory item form. Lists and placed references are not supported.</param>
/// <param name="Count">The positive number of copies to add.</param>
/// <param name="Mods">Optional object modifications; the added copies share one instance built with them.
/// Each modification must target the item's record type and belong to the owner's game session.</param>
public sealed record AddItem(Reference Owner, Form Item, int Count, IReadOnlyList<ObjectModAttachment>? Mods = null)
    : InventoryItemOperation(Owner, Item), ICommand<bool>
{
    /// <summary>The largest number of modifications accepted in one call.</summary>
    public const int MaxMods = 64;

    /// <inheritdoc />
    public override string MethodName => "inventory.add_item";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        ItemFormId = Item.FormId,
        Count,
        Mods = Mods is { Count: > 0 }
            ? Mods.Select(mod => new { ModFormId = mod.Mod.FormId, ModSession = mod.Mod.Session, mod.AttachIndex, mod.Rank }).ToArray()
            : null
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
        if (Mods is null)
        {
            return;
        }
        ArgumentOutOfRangeException.ThrowIfGreaterThan(Mods.Count, MaxMods, nameof(Mods));
        foreach (var mod in Mods)
        {
            ArgumentNullException.ThrowIfNull(mod, nameof(Mods));
            ArgumentNullException.ThrowIfNull(mod.Mod, nameof(Mods));
            if (!ReferenceEquals(mod.Mod.Messages, messages) || mod.Mod.Session != Owner.Session)
            {
                throw new ArgumentException("Each modification must belong to the owner's game session and plugin scope.", nameof(Mods));
            }
            if (mod.AttachIndex is { } attachIndex)
            {
                ArgumentOutOfRangeException.ThrowIfNegative(attachIndex, nameof(Mods));
                ArgumentOutOfRangeException.ThrowIfGreaterThan(attachIndex, InventoryItemModOperation.MaxAttachIndex, nameof(Mods));
            }
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mod.Rank, nameof(Mods));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(mod.Rank, byte.MaxValue, nameof(Mods));
        }
    }
}
