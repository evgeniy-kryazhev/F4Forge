namespace F4Forge.Resources;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSResource::EntryDBBaseUtil</c>.</summary>
public static class BSResourceEntryDBBaseUtil
{
    /// <summary><c>RE::BSResource::EntryDBBaseUtil::ReleaseEntryAction(RE::BSResource::EntryBase *)</c></summary>
    public static bool ReleaseEntryAction(nint entry) =>
        Bindings.BSResourceEntryDBBaseUtil.ReleaseEntryAction(entry);
}
