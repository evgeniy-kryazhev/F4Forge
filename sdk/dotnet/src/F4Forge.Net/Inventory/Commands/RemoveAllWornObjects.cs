using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Removes every object from the reference's worn state through the engine. Read the inventory again afterwards to see the resulting equipped state.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
public sealed record RemoveAllWornObjects(Reference Owner) : InventoryOwnerOperation(Owner), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.remove_all_worn";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session
    };
}
