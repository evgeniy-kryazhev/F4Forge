using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads the amount of the game's currency (caps) in an inventory.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
public sealed record GetGoldAmount(Reference Owner) : InventoryOwnerOperation(Owner), IQuery<long>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.gold_amount";

    /// <inheritdoc />
    public override object Arguments => new { Owner.FormId, Owner.Session };
}
