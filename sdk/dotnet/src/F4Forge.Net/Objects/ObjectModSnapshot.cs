namespace F4Forge.Net.Objects;

/// <summary>Copied fields of an object modification (OMOD); absent forms use ID zero.</summary>
/// <param name="AttachPointKeywordFormId">Keyword naming the slot this modification attaches to.</param>
/// <param name="AttachParentKeywordFormIds">Slots this modification provides for child modifications.</param>
/// <param name="FilterKeywordFormIds">Instantiation filter keywords.</param>
/// <param name="TargetFormType">Record type the modification applies to, such as WEAP or ARMO.</param>
/// <param name="MaxRank">Highest rank the modification supports.</param>
/// <param name="Priority">Application priority relative to other modifications.</param>
/// <param name="Optional">Whether the modification is optional.</param>
/// <param name="ChildrenExclusive">Whether child modifications are exclusive.</param>
/// <param name="LooseModFormId">Inventory item representing the detached modification.</param>
/// <param name="AttachmentCount">Number of modifications this one attaches.</param>
/// <param name="PropertyModCount">Number of property changes this modification applies.</param>
public sealed record ObjectModSnapshot(
    uint AttachPointKeywordFormId,
    IReadOnlyList<uint> AttachParentKeywordFormIds,
    IReadOnlyList<uint> FilterKeywordFormIds,
    string TargetFormType,
    int MaxRank,
    int Priority,
    bool Optional,
    bool ChildrenExclusive,
    uint LooseModFormId,
    uint AttachmentCount,
    uint PropertyModCount);
