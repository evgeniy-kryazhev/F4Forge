namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Inventory;

/// <summary>Typed view of <c>RE::BGSKeywordForm</c>.</summary>
public sealed class BGSKeywordForm : CommonLibObject
{
    internal BGSKeywordForm(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSKeywordForm? FromHandle(nint address) => address == 0 ? null : new BGSKeywordForm(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::BGSKeywordForm::AddKeyword(RE::BGSKeyword*)</c></summary>
    public void AddKeyword(BGSKeyword? keyword) =>
        Bindings.BGSKeywordForm.AddKeyword(Handle, keyword?.Handle ?? 0);

    /// <summary><c>RE::BGSKeywordForm::AddKeywords(const std::vector&lt;RE::BGSKeyword *, std::allocator&lt;RE::BGSKeyword *&gt;&gt; &amp;)</c></summary>
    public bool AddKeywords(nint keywords) =>
        Bindings.BGSKeywordForm.AddKeywords(Handle, keywords);

    /// <summary><c>RE::BGSKeywordForm::ClearDataComponent()</c></summary>
    public void ClearDataComponent() =>
        Bindings.BGSKeywordForm.ClearDataComponent(Handle);

    /// <summary><c>RE::BGSKeywordForm::CollectAllKeywords(RE::BSTArray&lt;const RE::BGSKeyword *, RE::BSScrapArrayAllocator&gt; &amp;, const RE::TBO_InstanceData*) const</c></summary>
    public void CollectAllKeywords(nint arg0, TBOInstanceData? arg1) =>
        Bindings.BGSKeywordForm.CollectAllKeywords(Handle, arg0, arg1?.Handle ?? 0);

    /// <summary><c>RE::BGSKeywordForm::ContainsKeywordString(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;) const</c></summary>
    public bool ContainsKeywordString(nint editorID) =>
        Bindings.BGSKeywordForm.ContainsKeywordString(Handle, editorID);

    /// <summary><c>RE::BGSKeywordForm::CopyComponent(RE::BaseFormComponent*)</c></summary>
    public void CopyComponent(BaseFormComponent? arg0) =>
        Bindings.BGSKeywordForm.CopyComponent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::BGSKeywordForm::CopyKeywords(const std::vector&lt;RE::BGSKeyword *, std::allocator&lt;RE::BGSKeyword *&gt;&gt; &amp;)</c></summary>
    public void CopyKeywords(nint copiedData) =>
        Bindings.BGSKeywordForm.CopyKeywords(Handle, copiedData);

    /// <summary><c>RE::BGSKeywordForm::ForEachKeyword(std::function&lt;RE::BSContainer::ForEachResult (RE::BGSKeyword *)&gt;) const</c></summary>
    public void ForEachKeyword(nint callback) =>
        Bindings.BGSKeywordForm.ForEachKeyword(Handle, callback);

    /// <summary><c>RE::BGSKeywordForm::GetDefaultKeyword() const</c></summary>
    public BGSKeyword? GetDefaultKeyword()
    {
        var result = Bindings.BGSKeywordForm.GetDefaultKeyword(Handle);
        return ShareLifetime(BGSKeyword.FromHandle(result));
    }

    /// <summary><c>RE::BGSKeywordForm::GetKeywordAt(unsigned int) const</c></summary>
    public NativeValue GetKeywordAt(uint idx) =>
        Bindings.BGSKeywordForm.GetKeywordAt(Handle, idx);

    /// <summary><c>RE::BGSKeywordForm::GetKeywordIndex(RE::BGSKeyword*) const</c></summary>
    public NativeValue GetKeywordIndex(BGSKeyword? keyword) =>
        Bindings.BGSKeywordForm.GetKeywordIndex(Handle, keyword?.Handle ?? 0);

    /// <summary><c>RE::BGSKeywordForm::GetNumKeywords() const</c></summary>
    public uint GetNumKeywords() =>
        Bindings.BGSKeywordForm.GetNumKeywords(Handle);

    /// <summary><c>RE::BGSKeywordForm::HasKeyword(const RE::BGSKeyword*, const RE::TBO_InstanceData*) const</c></summary>
    public bool HasKeyword(BGSKeyword? keyword, TBOInstanceData? data) =>
        Bindings.BGSKeywordForm.HasKeyword(Handle, keyword?.Handle ?? 0, data?.Handle ?? 0);

    /// <summary><c>RE::BGSKeywordForm::HasKeywordID(unsigned int) const</c></summary>
    public bool HasKeywordID(uint formID) =>
        Bindings.BGSKeywordForm.HasKeywordID(Handle, formID);

    /// <summary><c>RE::BGSKeywordForm::HasKeywordString(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;) const</c></summary>
    public bool HasKeywordString(nint editorID) =>
        Bindings.BGSKeywordForm.HasKeywordString(Handle, editorID);

    /// <summary><c>RE::BGSKeywordForm::InitComponent()</c></summary>
    public void InitComponent() =>
        Bindings.BGSKeywordForm.InitComponent(Handle);

    /// <summary><c>RE::BGSKeywordForm::InitializeDataComponent()</c></summary>
    public void InitializeDataComponent() =>
        Bindings.BGSKeywordForm.InitializeDataComponent(Handle);

    /// <summary><c>RE::BGSKeywordForm::RemoveKeyword(RE::BGSKeyword*)</c></summary>
    public void RemoveKeyword(BGSKeyword? keyword) =>
        Bindings.BGSKeywordForm.RemoveKeyword(Handle, keyword?.Handle ?? 0);

    /// <summary><c>RE::BGSKeywordForm::RemoveKeywords(const std::vector&lt;RE::BGSKeyword *, std::allocator&lt;RE::BGSKeyword *&gt;&gt; &amp;)</c></summary>
    public bool RemoveKeywords(nint keywords) =>
        Bindings.BGSKeywordForm.RemoveKeywords(Handle, keywords);
}
