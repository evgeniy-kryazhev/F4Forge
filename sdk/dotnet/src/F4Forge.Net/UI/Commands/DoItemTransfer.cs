using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Transfers a quantity from the current list on the selected side of the trade.</summary>
/// <param name="ItemIndex">The row's current index in the source list.</param>
/// <param name="Count">A quantity between 1 and <see cref="int.MaxValue"/>.</param>
/// <param name="FromContainer">True for the container list; false for the player list.</param>
public sealed record DoItemTransfer(uint ItemIndex, uint Count, bool FromContainer) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.do_item_transfer";

    /// <inheritdoc />
    public object Arguments => new { ItemIndex, Count, FromContainer };
}
