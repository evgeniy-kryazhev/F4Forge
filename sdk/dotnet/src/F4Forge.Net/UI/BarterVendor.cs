namespace F4Forge.Net.UI;

/// <summary>References exposed by the active barter menu. Either reference can be unavailable.</summary>
/// <param name="VendorActorFormId">The vendor actor's reference Form ID, if available.</param>
/// <param name="VendorContainerFormId">The vendor inventory reference Form ID, which can be the vendor actor itself.</param>
public sealed record BarterVendor(uint? VendorActorFormId, uint? VendorContainerFormId);
