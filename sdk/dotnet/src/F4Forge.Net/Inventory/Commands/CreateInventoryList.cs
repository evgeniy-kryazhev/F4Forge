using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Creates the owner's inventory list from its base form's default contents if the owner has none yet. The engine creates lists lazily, so a container that was never opened or changed may have none.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <remarks>The result is false when the owner already had an inventory list.</remarks>
public sealed record CreateInventoryList(Reference Owner) : InventoryOwnerOperation(Owner), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.list_create";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session
    };
}
