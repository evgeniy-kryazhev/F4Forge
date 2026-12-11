using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Refreshes the cursor state. Requires the game thread.</summary>
public sealed record RefreshCursor : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.refresh_cursor";

    /// <inheritdoc />
    public object? Arguments => null;
}
