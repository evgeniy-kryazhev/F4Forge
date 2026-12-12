using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Adds the default contents of a container or actor base form to the owner's inventory list, as the engine does when it builds an inventory. The list changes directly: no container events are sent and scripts are not notified. Use <see cref="SendContainerChanged"/> to announce the change when listeners need it.</summary>
/// <param name="Owner">The container or actor reference that owns the inventory.</param>
/// <param name="Source">A container or actor base form, or a reference whose base object's contents are used.</param>
public sealed record FillInventoryList(Reference Owner, Form Source) : InventoryOwnerOperation(Owner), ICommand<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.list_fill";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Owner.FormId,
        Owner.Session,
        SourceFormId = Source.FormId
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentNullException.ThrowIfNull(Source);
        if (Source.Session != Owner.Session || !ReferenceEquals(Source.Messages, messages))
        {
            throw new ArgumentException("The source must belong to the owner's game session and plugin scope.", nameof(Source));
        }
    }
}
