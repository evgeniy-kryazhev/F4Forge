namespace F4Forge.Net.UI;

/// <summary>Messages that can be sent directly to an open barter menu.</summary>
public enum BarterMessageType
{
    /// <summary>A UI update message without a payload.</summary>
    Update = 0,

    /// <summary>A full inventory update for the specified list.</summary>
    InventoryUpdate = 7,

    /// <summary>Refreshes controller-dependent UI state.</summary>
    UpdateController = 11
}
