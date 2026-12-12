using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Removes every entry for an item from the default contents of a base form.</summary>
/// <param name="Container">A container or actor base form. References are rejected: the edit applies to every reference that uses the base form.</param>
/// <param name="Item">An inventory item or a leveled item list.</param>
/// <remarks>The change is kept in memory only: it is not saved, and it affects inventories the engine builds afterwards, such as when a container resets. The result is false when the base form had no entry for the item.</remarks>
public sealed record RemoveContainerEntry(Form Container, Form Item) : FormPairOperation(Container, Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.remove_container_entry";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Container.FormId,
        Container.Session,
        ItemFormId = Item.FormId
    };
}
