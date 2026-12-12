using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Queries;

/// <summary>Reads the weight a placed reference would have as an inventory item.</summary>
/// <param name="Reference">Any live reference.</param>
public sealed record GetWeightInContainer(Reference Reference) : FormOperation(Reference), IQuery<float>
{
    /// <inheritdoc />
    public override string MethodName => "inventory.weight_in_container";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Reference.FormId,
        Reference.Session
    };
}
