namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;

/// <summary>Typed view of <c>RE::GameScript::ObjectBindPolicy</c>.</summary>
public sealed class GameScriptObjectBindPolicy : CommonLibObject
{
    internal GameScriptObjectBindPolicy(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameScriptObjectBindPolicy? FromHandle(nint address) => address == 0 ? null : new GameScriptObjectBindPolicy(address);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::AddBoundInfoImpl(unsigned long long)</c></summary>
    public void AddBoundInfoImpl(ulong objHandle) =>
        Bindings.GameScriptObjectBindPolicy.AddBoundInfoImpl(Handle, objHandle);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::ClearAllBoundInfoImpl()</c></summary>
    public void ClearAllBoundInfoImpl() =>
        Bindings.GameScriptObjectBindPolicy.ClearAllBoundInfoImpl(Handle);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::ClearBoundInfoImpl(unsigned long long)</c></summary>
    public void ClearBoundInfoImpl(ulong objHandle) =>
        Bindings.GameScriptObjectBindPolicy.ClearBoundInfoImpl(Handle, objHandle);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::ClearDiskLoadedBoundInfoImpl(unsigned long long)</c></summary>
    public void ClearDiskLoadedBoundInfoImpl(ulong objHandle) =>
        Bindings.GameScriptObjectBindPolicy.ClearDiskLoadedBoundInfoImpl(Handle, objHandle);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::ConvertProperties(unsigned long long, const RE::BSScript::MergedBoundScript &amp;, bool, RE::BSTScatterTable&lt;RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, std::equal_to&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, RE::BSTScatterTableTraits&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSScript::Variable&gt;, RE::BSTScatterTableScrapAllocator&gt; &amp;, unsigned int &amp;) const</c></summary>
    public unsafe void ConvertPropertiesOverloade670e0cf5836e838(
        ulong objTarget,
        nint mergedScript,
        bool constOnly,
        nint properties,
        ref uint nonConvertedProperties)
    {
        fixed (uint* nonConvertedPropertiesPointer = &nonConvertedProperties)
        {
            Bindings.GameScriptObjectBindPolicy.ConvertPropertiesOverloade670e0cf5836e838(
                Handle,
                objTarget,
                mergedScript,
                constOnly,
                properties,
                (nint)nonConvertedPropertiesPointer);
        }
    }

    /// <summary><c>RE::GameScript::ObjectBindPolicy::ConvertProperties(unsigned long long, const RE::BSTSmartPointer&lt;RE::BSScript::BoundScript, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, bool, RE::BSTScatterTable&lt;RE::BSCRC32&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, std::equal_to&lt;RE::detail::BSFixedString&lt;char, false&gt;&gt;, RE::BSTScatterTableTraits&lt;RE::detail::BSFixedString&lt;char, false&gt;, RE::BSScript::Variable&gt;, RE::BSTScatterTableScrapAllocator&gt; &amp;, unsigned int &amp;) const</c></summary>
    public unsafe void ConvertPropertiesOverload1822e2b6520adcc3(
        ulong objTarget,
        nint boundScript,
        bool constOnly,
        nint properties,
        ref uint nonConvertedProperties)
    {
        fixed (uint* nonConvertedPropertiesPointer = &nonConvertedProperties)
        {
            Bindings.GameScriptObjectBindPolicy.ConvertPropertiesOverload1822e2b6520adcc3(
                Handle,
                objTarget,
                boundScript,
                constOnly,
                properties,
                (nint)nonConvertedPropertiesPointer);
        }
    }

    /// <summary><c>RE::GameScript::ObjectBindPolicy::EndSaveLoad()</c></summary>
    public void EndSaveLoad() =>
        Bindings.GameScriptObjectBindPolicy.EndSaveLoad(Handle);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::EnsureBaseDataLoaded(unsigned long long)</c></summary>
    public void EnsureBaseDataLoaded(ulong objHandle) =>
        Bindings.GameScriptObjectBindPolicy.EnsureBaseDataLoaded(Handle, objHandle);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::GetExtraInfoSize(unsigned long long) const</c></summary>
    public uint GetExtraInfoSize(ulong arg0) =>
        Bindings.GameScriptObjectBindPolicy.GetExtraInfoSize(Handle, arg0);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::IsIgnoringClear() const</c></summary>
    public bool IsIgnoringClear() =>
        Bindings.GameScriptObjectBindPolicy.IsIgnoringClear(Handle);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::ObjectNoLongerNeeded(unsigned long long)</c></summary>
    public void ObjectNoLongerNeeded(ulong objHandle) =>
        Bindings.GameScriptObjectBindPolicy.ObjectNoLongerNeeded(Handle, objHandle);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::PostBindObject(unsigned long long)</c></summary>
    public void PostBindObject(ulong objHandle) =>
        Bindings.GameScriptObjectBindPolicy.PostBindObject(Handle, objHandle);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::ReadExtraInfo(unsigned long long, unsigned short, const RE::BSScript::IHandleReaderWriter &amp;, const RE::BSStorage&amp;)</c></summary>
    public void ReadExtraInfo(
        ulong objHandle,
        ushort handleVersion,
        BSScriptIHandleReaderWriter handleReaderWriter,
        BSStorage storage)
    {
        ArgumentNullException.ThrowIfNull(handleReaderWriter);
        ArgumentNullException.ThrowIfNull(storage);

        Bindings.GameScriptObjectBindPolicy.ReadExtraInfo(Handle, objHandle, handleVersion, handleReaderWriter.Handle, storage.Handle);
    }

    /// <summary><c>RE::GameScript::ObjectBindPolicy::ResolveProperties(unsigned long long, const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::BSScript::MergedBoundScript &amp;, bool)</c></summary>
    public void ResolvePropertiesOverloada5af472333557763(
        ulong objTarget,
        nint @object,
        nint boundScript,
        bool postSaveConstOnly) =>
        Bindings.GameScriptObjectBindPolicy.ResolvePropertiesOverloada5af472333557763(
            Handle,
            objTarget,
            @object,
            boundScript,
            postSaveConstOnly);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::ResolveProperties(unsigned long long, const RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, const RE::BSTSmartPointer&lt;RE::BSScript::BoundScript, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, bool)</c></summary>
    public void ResolvePropertiesOverloaddc225db4b10f3d0c(
        ulong objTarget,
        nint @object,
        nint boundScript,
        bool postSaveConstOnly) =>
        Bindings.GameScriptObjectBindPolicy.ResolvePropertiesOverloaddc225db4b10f3d0c(
            Handle,
            objTarget,
            @object,
            boundScript,
            postSaveConstOnly);

    /// <summary><c>RE::GameScript::ObjectBindPolicy::WriteExtraInfo(unsigned long long, const RE::BSScript::IHandleReaderWriter &amp;, RE::BSStorage&amp;) const</c></summary>
    public void WriteExtraInfo(ulong arg0, BSScriptIHandleReaderWriter arg1, BSStorage arg2)
    {
        ArgumentNullException.ThrowIfNull(arg1);
        ArgumentNullException.ThrowIfNull(arg2);

        Bindings.GameScriptObjectBindPolicy.WriteExtraInfo(Handle, arg0, arg1.Handle, arg2.Handle);
    }
}
