namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::InventoryUserUIInterface</c>.</summary>
public sealed class InventoryUserUIInterface : CommonLibObject
{
    internal InventoryUserUIInterface(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static InventoryUserUIInterface? FromHandle(nint address) => address == 0 ? null : new InventoryUserUIInterface(address);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveInvInterfaceStateChangeEvent() =>
        Events.InvInterfaceStateChangeEvent.ObserveInventoryUserUIInterface(Handle);
}
