using F4Forge.Net.Objects;

namespace F4Forge.Net.Inventory;

/// <summary>An entry to add to the default contents of a base form.</summary>
/// <param name="Item">An inventory item or a leveled item list.</param>
/// <param name="Count">The positive number of copies, or of leveled list rolls.</param>
public sealed record NewContainerEntry(Form Item, int Count);
