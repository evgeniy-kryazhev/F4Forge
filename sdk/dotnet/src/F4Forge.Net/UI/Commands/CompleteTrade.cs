using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Asks the engine to complete the current trade.</summary>
public sealed record CompleteTrade : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.complete_trade";

    /// <inheritdoc />
    public object? Arguments => null;
}
