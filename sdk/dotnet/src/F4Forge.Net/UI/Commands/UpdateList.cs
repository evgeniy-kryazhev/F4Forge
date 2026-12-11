using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>Asks the engine to refresh the selected barter list.</summary>
public sealed record UpdateList(bool InContainer) : ICommand<bool>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.update_list";

    /// <inheritdoc />
    public object Arguments => new { InContainer };
}
