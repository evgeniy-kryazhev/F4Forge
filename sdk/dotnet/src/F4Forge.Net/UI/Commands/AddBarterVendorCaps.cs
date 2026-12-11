using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.UI.Commands;

/// <summary>
/// Adds caps to the specified vendor in the open barter menu and synchronizes its trade inventory.
/// Returns null if the active trade does not match or is not ready. Requires the game thread.
/// </summary>
/// <param name="VendorContainerFormId">The expected persistent vendor inventory reference.</param>
/// <param name="Count">The positive number of caps to add.</param>
public sealed record AddBarterVendorCaps(uint VendorContainerFormId, int Count) : ICommand<BarterVendorCapsChange?>
{
    /// <inheritdoc />
    public string MethodName => "ui.barter.add_vendor_caps";

    /// <inheritdoc />
    public object Arguments => new { VendorContainerFormId, Count };

    /// <inheritdoc />
    public void Validate(IMessageChannel messages)
    {
        ArgumentOutOfRangeException.ThrowIfZero(VendorContainerFormId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Count);
    }
}
