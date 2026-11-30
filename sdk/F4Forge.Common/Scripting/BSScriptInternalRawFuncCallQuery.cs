namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::Internal::RawFuncCallQuery</c>.</summary>
public sealed class BSScriptInternalRawFuncCallQuery : CommonLibObject
{
    internal BSScriptInternalRawFuncCallQuery(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptInternalRawFuncCallQuery? FromHandle(nint address) => address == 0 ? null : new BSScriptInternalRawFuncCallQuery(address);

    /// <summary><c>RE::BSScript::Internal::RawFuncCallQuery::GetFunctionCallInfo(RE::BSScript::Internal::IFuncCallQuery::CallType &amp;, RE::BSTSmartPointer&lt;RE::BSScript::ObjectTypeInfo, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSScript::Variable &amp;, RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;) const</c></summary>
    public bool GetFunctionCallInfo(
        nint callType,
        nint objectTypeInfo,
        DetailBSFixedStringOfCharAndFalse name,
        BSScriptVariable self2,
        nint args)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(self2);

        return Bindings.BSScriptInternalRawFuncCallQuery.GetFunctionCallInfo(
            Handle,
            callType,
            objectTypeInfo,
            name.Handle,
            self2.Handle,
            args);
    }
}
