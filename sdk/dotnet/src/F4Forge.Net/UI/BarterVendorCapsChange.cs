namespace F4Forge.Net.UI;

/// <summary>Observed balances after adding caps to the vendor in an active trade.</summary>
/// <param name="VendorCapsBefore">The persistent vendor balance before the add.</param>
/// <param name="VendorCapsAfter">The persistent vendor balance after the add.</param>
/// <param name="TradeCapsAfter">The balance in the active trade inventory after synchronization.</param>
/// <param name="TradeRefreshed">Whether the current trade inventory was synchronized and its UI refreshed.</param>
public sealed record BarterVendorCapsChange(long VendorCapsBefore, long VendorCapsAfter, long TradeCapsAfter, bool TradeRefreshed);
