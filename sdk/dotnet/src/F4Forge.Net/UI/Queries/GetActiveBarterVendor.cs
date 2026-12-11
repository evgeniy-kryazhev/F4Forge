using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Queries;

/// <summary>Reads the active vendor and inventory reference, or null if the menu is closed.</summary>
public sealed record GetActiveBarterVendor : IQuery<BarterVendor?>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.get_active_vendor";

    /// <inheritdoc />
    public object? Arguments => null;
}
