namespace F4Forge.Net.Objects;

/// <summary>One page of scoped forms.</summary>
/// <typeparam name="TForm">The form type of every item.</typeparam>
/// <param name="Items">Forms on this page.</param>
/// <param name="NextOffset">Offset of the next page, or null when this is the last page.</param>
public sealed record FormPage<TForm>(IReadOnlyList<TForm> Items, int? NextOffset) where TForm : Form;
