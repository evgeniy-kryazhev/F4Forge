namespace F4Forge.Net.Inventory;

/// <summary>One object modification attached to an inventory item instance.</summary>
/// <param name="ModFormId">The attached object modification (OMOD).</param>
/// <param name="AttachIndex">Attach slot index assigned by the engine.</param>
/// <param name="Rank">Modification rank.</param>
/// <param name="Disabled">Whether the modification is attached but disabled.</param>
public sealed record ObjectModSlot(uint ModFormId, int AttachIndex, int Rank, bool Disabled);
