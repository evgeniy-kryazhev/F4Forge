namespace F4Forge.Net.Inventory;

/// <summary>Whether an object modification fits an inventory stack. Only the target record type and
/// attach slots are compared; the engine can still refuse a change for other reasons.</summary>
/// <param name="CanAttach">Whether the type and slot checks passed.</param>
/// <param name="Reason">Why the modification does not fit; empty when it does.</param>
public sealed record ObjectModAttachCheck(bool CanAttach, string Reason);
