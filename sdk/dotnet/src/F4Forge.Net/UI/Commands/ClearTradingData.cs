using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Clears the active menu's tentative trade.</summary>
public sealed record ClearTradingData : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.clear_trading_data";

    /// <inheritdoc />
    public object? Arguments => null;
}
