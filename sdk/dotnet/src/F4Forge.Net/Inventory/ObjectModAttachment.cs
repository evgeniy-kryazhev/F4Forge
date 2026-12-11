using F4Forge.Net.Objects;

namespace F4Forge.Net.Inventory;

/// <summary>An object modification to build into items added to an inventory.</summary>
/// <param name="Mod">The object modification (OMOD), resolved in the owner's game session.</param>
/// <param name="AttachIndex">Attach slot index from 0 to 127; null uses slot 0.</param>
/// <param name="Rank">Modification rank from 1 to 255.</param>
public sealed record ObjectModAttachment(ObjectMod Mod, int? AttachIndex = null, int Rank = 1);
