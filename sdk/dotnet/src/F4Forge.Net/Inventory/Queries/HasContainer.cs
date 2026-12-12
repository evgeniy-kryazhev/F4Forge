using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads whether a reference's base object has container contents, so the reference can hold an inventory.</summary>
/// <param name="Reference">Any live reference.</param>
public sealed record HasContainer(Reference Reference) : FormOperation(Reference), IQuery<bool>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.has_container";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Reference.FormId,
        Reference.Session
    };
}
