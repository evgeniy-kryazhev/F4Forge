using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Removes every item from a container's inventory list. The list changes directly: no container events are sent and scripts are not notified. Use <see cref="SendContainerChanged"/> to announce the change when listeners need it.</summary>
/// <param name="Owner">A container reference that is not open in the container menu. Actors are rejected; use <see cref="ResetInventory"/> for them.</param>
public sealed record ClearInventoryList(Reference Owner) : InventoryOwnerOperation(Owner), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.list_clear";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session
    };
}
