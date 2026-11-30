namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;

/// <summary>Typed view of <c>RE::BSScript::ObjectBindPolicy</c>.</summary>
public sealed class BSScriptObjectBindPolicy : CommonLibObject
{
    internal BSScriptObjectBindPolicy(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptObjectBindPolicy? FromHandle(nint address) => address == 0 ? null : new BSScriptObjectBindPolicy(address);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::AddBoundInfoImpl(unsigned long long)</c></summary>
    public void AddBoundInfoImpl(ulong objHandle) =>
        Bindings.BSScriptObjectBindPolicy.AddBoundInfoImpl(Handle, objHandle);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::BindObject(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, unsigned long long)</c></summary>
    public void BindObject(nint obj, ulong objHandle) =>
        Bindings.BSScriptObjectBindPolicy.BindObject(Handle, obj, objHandle);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::ClearAllBoundInfoImpl()</c></summary>
    public void ClearAllBoundInfoImpl() =>
        Bindings.BSScriptObjectBindPolicy.ClearAllBoundInfoImpl(Handle);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::ClearBoundInfoImpl(unsigned long long)</c></summary>
    public void ClearBoundInfoImpl(ulong objHandle) =>
        Bindings.BSScriptObjectBindPolicy.ClearBoundInfoImpl(Handle, objHandle);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::ClearDiskLoadedBoundInfoImpl(unsigned long long)</c></summary>
    public void ClearDiskLoadedBoundInfoImpl(ulong objHandle) =>
        Bindings.BSScriptObjectBindPolicy.ClearDiskLoadedBoundInfoImpl(Handle, objHandle);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::ConvertProperties(unsigned long long, const RE::BSScript::MergedBoundScript &amp;, bool, RE::BSTScatterTable&lt;RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, std::equal_to&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, RE::BSTScatterTableTraits&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSScript::Variable&gt;, RE::BSTScatterTableScrapAllocator&gt; &amp;, unsigned int &amp;) const</c></summary>
    public unsafe void ConvertPropertiesOverload5781904a48c178f3(
        ulong objTarget,
        nint mergedScript,
        bool constOnly,
        nint properties,
        ref uint nonConvertedProperties)
    {
        fixed (uint* nonConvertedPropertiesPointer = &nonConvertedProperties)
        {
            Bindings.BSScriptObjectBindPolicy.ConvertPropertiesOverloadf58ab67cf5224bf7(
                Handle,
                objTarget,
                mergedScript,
                constOnly,
                properties,
                (nint)nonConvertedPropertiesPointer);
        }
    }

    /// <summary><c>RE::BSScript::ObjectBindPolicy::ConvertProperties(unsigned long long, const RE::BSTSmartPointer&lt;RE::BSScript::BoundScript, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, bool, RE::BSTScatterTable&lt;RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, std::equal_to&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, RE::BSTScatterTableTraits&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSScript::Variable&gt;, RE::BSTScatterTableScrapAllocator&gt; &amp;, unsigned int &amp;) const</c></summary>
    public unsafe void ConvertPropertiesOverload9136cd0a1f7092ae(
        ulong objTarget,
        nint boundScript,
        bool constOnly,
        nint properties,
        ref uint nonConvertedProperties)
    {
        fixed (uint* nonConvertedPropertiesPointer = &nonConvertedProperties)
        {
            Bindings.BSScriptObjectBindPolicy.ConvertPropertiesOverload75f14fd1052acad1(
                Handle,
                objTarget,
                boundScript,
                constOnly,
                properties,
                (nint)nonConvertedPropertiesPointer);
        }
    }

    /// <summary><c>RE::BSScript::ObjectBindPolicy::EnsureBaseDataLoaded(unsigned long long)</c></summary>
    public void EnsureBaseDataLoaded(ulong objHandle) =>
        Bindings.BSScriptObjectBindPolicy.EnsureBaseDataLoaded(Handle, objHandle);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::GetExtraInfoSize(unsigned long long) const</c></summary>
    public uint GetExtraInfoSize(ulong arg0) =>
        Bindings.BSScriptObjectBindPolicy.GetExtraInfoSize(Handle, arg0);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::IsIgnoringClear() const</c></summary>
    public bool IsIgnoringClear() =>
        Bindings.BSScriptObjectBindPolicy.IsIgnoringClear(Handle);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::ObjectNoLongerNeeded(unsigned long long)</c></summary>
    public void ObjectNoLongerNeeded(ulong objHandle) =>
        Bindings.BSScriptObjectBindPolicy.ObjectNoLongerNeeded(Handle, objHandle);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::PostBindObject(unsigned long long)</c></summary>
    public void PostBindObject(ulong objHandle) =>
        Bindings.BSScriptObjectBindPolicy.PostBindObject(Handle, objHandle);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::ReadExtraInfo(unsigned long long, unsigned short, const RE::BSScript::IHandleReaderWriter &amp;, const RE::BSStorage&amp;)</c></summary>
    public void ReadExtraInfo(
        ulong objHandle,
        ushort handleVersion,
        BSScriptIHandleReaderWriter handleReaderWriter,
        BSStorage storage)
    {
        ArgumentNullException.ThrowIfNull(handleReaderWriter);
        ArgumentNullException.ThrowIfNull(storage);

        Bindings.BSScriptObjectBindPolicy.ReadExtraInfo(Handle, objHandle, handleVersion, handleReaderWriter.Handle, storage.Handle);
    }

    /// <summary><c>RE::BSScript::ObjectBindPolicy::ResolveProperties(unsigned long long, const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::BSScript::MergedBoundScript &amp;, bool)</c></summary>
    public void ResolvePropertiesOverload8f1a5df7c968b370(
        ulong objTarget,
        nint @object,
        nint boundScript,
        bool postSaveConstOnly) =>
        Bindings.BSScriptObjectBindPolicy.ResolvePropertiesOverloadf46f08497c12d829(
            Handle,
            objTarget,
            @object,
            boundScript,
            postSaveConstOnly);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::ResolveProperties(unsigned long long, const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::BoundScript, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, bool)</c></summary>
    public void ResolvePropertiesOverloadb8cbeba6b737967d(
        ulong objTarget,
        nint @object,
        nint boundScript,
        bool postSaveConstOnly) =>
        Bindings.BSScriptObjectBindPolicy.ResolvePropertiesOverload3043014dc3f71693(
            Handle,
            objTarget,
            @object,
            boundScript,
            postSaveConstOnly);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::UnbindObject(const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void UnbindObject(nint obj) =>
        Bindings.BSScriptObjectBindPolicy.UnbindObject(Handle, obj);

    /// <summary><c>RE::BSScript::ObjectBindPolicy::WriteExtraInfo(unsigned long long, const RE::BSScript::IHandleReaderWriter &amp;, RE::BSStorage&amp;) const</c></summary>
    public void WriteExtraInfo(ulong arg0, BSScriptIHandleReaderWriter arg1, BSStorage arg2)
    {
        ArgumentNullException.ThrowIfNull(arg1);
        ArgumentNullException.ThrowIfNull(arg2);

        Bindings.BSScriptObjectBindPolicy.WriteExtraInfo(Handle, arg0, arg1.Handle, arg2.Handle);
    }
}
