using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Reads the barter value of the specified row.</summary>
public sealed record GetItemValue(uint ItemIndex, bool InContainer) : IQuery<uint>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.get_item_value";

    /// <inheritdoc />
    public object Arguments => new { ItemIndex, InContainer };
}
