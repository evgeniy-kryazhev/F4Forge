using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads the default contents of a container or actor base form, as defined by its plugins.
/// A reference reports its base object's contents, not its current inventory.</summary>
/// <param name="Form">A container or actor base form, or a reference to one.</param>
public sealed record GetContainerEntries(Form Form) : FormOperation(Form), IQuery<IReadOnlyList<ContainerEntry>>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.container_entries";

    /// <inheritdoc />
    public override object Arguments => new { Form.FormId, Form.Session };
}
