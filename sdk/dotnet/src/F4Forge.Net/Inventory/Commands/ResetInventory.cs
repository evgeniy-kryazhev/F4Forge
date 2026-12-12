using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Resets an inventory to the default contents of the owner's base form.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="LeveledOnly">Whether to reset only the items that came from leveled lists.</param>
public sealed record ResetInventory(Reference Owner, bool LeveledOnly = false) : InventoryOwnerOperation(Owner), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.reset";

    /// <inheritdoc />
    public override object Arguments => new { Owner.FormId, Owner.Session, LeveledOnly };
}
