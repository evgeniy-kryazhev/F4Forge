namespace F4Forge.Net.Inventory;

/// <summary>One entry of a base form's default container contents.</summary>
/// <param name="ItemFormId">The item, or a leveled list that the engine resolves when it fills an inventory.</param>
/// <param name="Count">Number of copies, or of leveled list rolls.</param>
public sealed record ContainerEntry(uint ItemFormId, int Count);
