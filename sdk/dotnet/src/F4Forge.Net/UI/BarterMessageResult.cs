namespace F4Forge.Net.UI;

/// <summary>The result returned by the game's barter menu message handler.</summary>
public enum BarterMessageResult
{
    /// <summary>The handler handled the message.</summary>
    Handled = 0,

    /// <summary>The handler ignored the message.</summary>
    Ignore = 1,

    /// <summary>The handler passed the message on.</summary>
    PassOn = 2
}
