using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Adds an entry to the default contents of a base form, or adds the count to its existing entry for the item.</summary>
/// <param name="Container">A container or actor base form. References are rejected: the edit applies to every reference that uses the base form.</param>
/// <param name="Item">An inventory item or a leveled item list.</param>
/// <param name="Count">The positive number of copies, or of leveled list rolls.</param>
/// <remarks>The change is kept in memory only: it is not saved, and it affects inventories the engine builds afterwards, such as when a container resets.</remarks>
public sealed record AddContainerEntry(Form Container, Form Item, int Count) : FormPairOperation(Container, Item), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.add_container_entry";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Container.FormId,
        Container.Session,
        ItemFormId = Item.FormId,
        Count
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
    }
}
