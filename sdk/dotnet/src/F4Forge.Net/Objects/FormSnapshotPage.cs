namespace F4Forge.Net.Objects;

/// <summary>One page of copied form descriptions.</summary>
/// <param name="Items">Descriptions on this page; forms that no longer exist are omitted.</param>
/// <param name="NextOffset">Offset of the next page, or null when this is the last page.</param>
public sealed record FormSnapshotPage(IReadOnlyList<FormSnapshot> Items, int? NextOffset);
