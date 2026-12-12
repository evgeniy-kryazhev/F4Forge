using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Destroys a container's inventory list, dropping its items without container events. The engine builds a new list from the default contents when the container is used again.</summary>
/// <param name="Owner">A container reference that is not open in the container menu. Actors are rejected.</param>
/// <remarks>The result is false when the owner had no inventory list.</remarks>
public sealed record DestroyInventoryList(Reference Owner) : InventoryOwnerOperation(Owner), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.list_destroy";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session
    };
}
