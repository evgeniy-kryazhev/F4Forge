using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Confirms the current investment through the barter menu.</summary>
public sealed record ConfirmInvestment : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.confirm_investment";

    /// <inheritdoc />
    public object? Arguments => null;
}
