namespace F4Forge.Net.Inventory;

/// <summary>A damage or resistance value for one damage type.</summary>
/// <param name="TypeId">The key the engine reports for the damage type, normally the Form ID of a damage type form.</param>
/// <param name="Value">The amount for that type.</param>
public sealed record ItemTypeValue(uint TypeId, float Value);
