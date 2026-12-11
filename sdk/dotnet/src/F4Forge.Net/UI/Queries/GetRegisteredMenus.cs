using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Reads all registered menu names in ordinal order, or an empty list if the UI is unavailable.</summary>
public sealed record GetRegisteredMenus : IQuery<string[]>
{
    /// <inheritdoc />
    public string MethodName => "ui.get_registered_menus";

    /// <inheritdoc />
    public object? Arguments => null;
}
