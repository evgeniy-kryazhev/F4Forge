namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Inventory;

/// <summary>Typed view of <c>RE::IKeywordFormBase</c>.</summary>
public sealed class IKeywordFormBase : CommonLibObject
{
    internal IKeywordFormBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IKeywordFormBase? FromHandle(nint address) => address == 0 ? null : new IKeywordFormBase(address);

    /// <summary><c>RE::IKeywordFormBase::CollectAllKeywords(RE::BSTArray&lt;const RE::BGSKeyword *, RE::BSScrapArrayAllocator&gt; &amp;, const RE::TBO_InstanceData*) const</c></summary>
    public void CollectAllKeywords(nint outKeywords, TBOInstanceData? data) =>
        Bindings.IKeywordFormBase.CollectAllKeywords(Handle, outKeywords, data?.Handle ?? 0);

    /// <summary><c>RE::IKeywordFormBase::HasKeyword(const RE::BGSKeyword*, const RE::TBO_InstanceData*) const</c></summary>
    public bool HasKeyword(BGSKeyword? keyword, TBOInstanceData? data) =>
        Bindings.IKeywordFormBase.HasKeyword(Handle, keyword?.Handle ?? 0, data?.Handle ?? 0);
}
