namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::IEntryDB</c>.</summary>
public sealed class BSResourceIEntryDB : CommonLibObject
{
    internal BSResourceIEntryDB(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceIEntryDB? FromHandle(nint address) => address == 0 ? null : new BSResourceIEntryDB(address);

    /// <summary><c>RE::BSResource::IEntryDB::CancelLoads()</c></summary>
    public void CancelLoads() =>
        Bindings.BSResourceIEntryDB.CancelLoads(Handle);

    /// <summary><c>RE::BSResource::IEntryDB::DoLoadIfSameOrBetter(unsigned int)</c></summary>
    public bool DoLoadIfSameOrBetter(uint priority) =>
        Bindings.BSResourceIEntryDB.DoLoadIfSameOrBetter(Handle, priority);

    /// <summary><c>RE::BSResource::IEntryDB::DoMergeLoadsFromTo(unsigned int, unsigned int)</c></summary>
    public void DoMergeLoadsFromTo(uint from, uint to) =>
        Bindings.BSResourceIEntryDB.DoMergeLoadsFromTo(Handle, from, to);

    /// <summary><c>RE::BSResource::IEntryDB::FlushReleases()</c></summary>
    public void FlushReleases() =>
        Bindings.BSResourceIEntryDB.FlushReleases(Handle);

    /// <summary><c>RE::BSResource::IEntryDB::UserFlush(RE::BSResource::IEntryDB::NotifyLoadDone *, unsigned int)</c></summary>
    public uint UserFlush(BSResourceIEntryDBNotifyLoadDone? notify, uint maxPriority) =>
        Bindings.BSResourceIEntryDB.UserFlush(Handle, notify?.Handle ?? 0, maxPriority);
}
