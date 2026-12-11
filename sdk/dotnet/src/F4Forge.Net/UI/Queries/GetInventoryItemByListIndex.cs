using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Copies a row by its current position in the player or container list.</summary>
public sealed record GetInventoryItemByListIndex(bool InContainer, uint Index) : IQuery<BarterInventoryEntry?>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.get_inventory_item_by_list_index";

    /// <inheritdoc />
    public object Arguments => new { InContainer, Index };
}
