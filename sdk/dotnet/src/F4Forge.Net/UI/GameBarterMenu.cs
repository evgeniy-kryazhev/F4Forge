using System.Text.Json;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;
using F4Forge.Net.Plugins;
using F4Forge.Net.UI.Commands;
using F4Forge.Net.UI.Queries;

namespace F4Forge.Net.UI;

/// <summary>
/// Accesses the active barter menu. Call on the game thread. List indices address the current
/// lists and can change after menu operations.
/// </summary>
public sealed class GameBarterMenu
{
    private readonly IMessageChannel _messages;

    /// <summary>Creates a facade using the plugin's scoped message channel.</summary>
    public GameBarterMenu(PluginContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _messages = context.Messages;
    }

    /// <summary>Returns the active vendor and inventory reference, or null if the menu is closed.</summary>
    public BarterVendor? GetActiveBarterVendor() => _messages.Query(new GetActiveBarterVendor());

    /// <summary>Clears the current tentative trade.</summary>
    public void ClearTradingData() => _messages.Execute(new ClearTradingData());

    /// <summary>Asks the engine to complete the current trade.</summary>
    public void CompleteTrade() => _messages.Execute(new CompleteTrade());

    /// <summary>Confirms the current investment through the barter menu.</summary>
    public void ConfirmInvestment() => _messages.Execute(new ConfirmInvestment());

    /// <summary>Transfers a quantity from the current list on the selected side of the trade.</summary>
    public void DoItemTransfer(uint itemIndex, uint count, bool fromContainer) =>
        _messages.Execute(new DoItemTransfer(itemIndex, count, fromContainer));

    /// <summary>Returns the signed amount owed by the player for the current trade.</summary>
    public long GetCapsOwedByPlayer() => _messages.Query(new GetCapsOwedByPlayer());

    /// <summary>Returns whether the menu displays barter values.</summary>
    public bool GetDisplayBarterValues() => _messages.Query(new GetDisplayBarterValues());

    /// <summary>Copies the current inventory row, or returns null if the row is unavailable.</summary>
    public BarterInventoryEntry? GetInventoryItemByListIndex(bool inContainer, uint index) =>
        _messages.Query(new GetInventoryItemByListIndex(inContainer, index));

    /// <summary>Returns the barter value for the specified row.</summary>
    public uint GetItemValue(uint itemIndex, bool inContainer) =>
        _messages.Query(new GetItemValue(itemIndex, inContainer));

    /// <summary>Sends a button release by engine event name and returns whether it was handled.</summary>
    public bool OnButtonEventRelease(string eventName) => _messages.Execute(new OnButtonEventRelease(eventName));

    /// <summary>Populates a temporary Scaleform object for the row and copies its fields.</summary>
    public IReadOnlyDictionary<string, JsonElement> PopulateMenuObj(bool inContainer, uint index) =>
        _messages.Execute(new PopulateMenuObj(inContainer, index));

    /// <summary>
    /// Sends a message to the open menu and returns its result.
    /// Specify <paramref name="inContainer"/> only for an inventory update.
    /// </summary>
    public BarterMessageResult ProcessMessage(BarterMessageType messageType, bool? inContainer = null) =>
        _messages.Execute(new ProcessMessage(messageType, inContainer));

    /// <summary>Sets the menu's suppressed state.</summary>
    public void SetMenuSuppressed(bool suppressed) => _messages.Execute(new SetMenuSuppressed(suppressed));

    /// <summary>Updates the encumbrance and caps display on the selected side.</summary>
    public void UpdateEncumbranceAndCaps(bool inContainer, int capsDifferential) =>
        _messages.Execute(new UpdateEncumbranceAndCaps(inContainer, capsDifferential));

    /// <summary>Asks the engine to refresh the selected barter list.</summary>
    public void UpdateList(bool inContainer) => _messages.Execute(new UpdateList(inContainer));
}
