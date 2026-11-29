namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::ObjectTypeInfo</c>.</summary>
public sealed class BSScriptObjectTypeInfo : CommonLibObject
{
    internal BSScriptObjectTypeInfo(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptObjectTypeInfo? FromHandle(nint address) => address == 0 ? null : new BSScriptObjectTypeInfo(address);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetGlobalFuncIter()</c></summary>
    public nint GetGlobalFuncIter() =>
        Bindings.BSScriptObjectTypeInfo.GetGlobalFuncIterOverloadca2de0e880962931(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetGlobalFuncIter() const</c></summary>
    public nint GetGlobalFuncIterReadOnly() =>
        Bindings.BSScriptObjectTypeInfo.GetGlobalFuncIterOverload495d641cbbd5a7ee(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetInitialState() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse? GetInitialState()
    {
        var result = Bindings.BSScriptObjectTypeInfo.GetInitialState(Handle);
        return ShareLifetime(DetailBSFixedStringOfCharAndFalse.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetInitialValueIter()</c></summary>
    public nint GetInitialValueIter() =>
        Bindings.BSScriptObjectTypeInfo.GetInitialValueIterOverload60c0e1ce1bd8e099(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetInitialValueIter() const</c></summary>
    public nint GetInitialValueIterReadOnly() =>
        Bindings.BSScriptObjectTypeInfo.GetInitialValueIterOverloadd81251facc172916(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetMemberFuncIter()</c></summary>
    public nint GetMemberFuncIter() =>
        Bindings.BSScriptObjectTypeInfo.GetMemberFuncIterOverload9523644881ed47a8(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetMemberFuncIter() const</c></summary>
    public nint GetMemberFuncIterReadOnly() =>
        Bindings.BSScriptObjectTypeInfo.GetMemberFuncIterOverload889fd1c4e833419b(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetName() const</c></summary>
    public nint GetName() =>
        Bindings.BSScriptObjectTypeInfo.GetName(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetNamedStateIter()</c></summary>
    public BSScriptObjectTypeInfoNamedStateInfo? GetNamedStateIter()
    {
        var result = Bindings.BSScriptObjectTypeInfo.GetNamedStateIterOverloadde94fc0dd1377dbe(Handle);
        return ShareLifetime(BSScriptObjectTypeInfoNamedStateInfo.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetNamedStateIter() const</c></summary>
    public BSScriptObjectTypeInfoNamedStateInfo? GetNamedStateIterOverload90df1d2d6602651()
    {
        var result = Bindings.BSScriptObjectTypeInfo.GetNamedStateIterOverload90df1d2d6602651(Handle);
        return ShareLifetime(BSScriptObjectTypeInfoNamedStateInfo.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetNumGlobalFuncs() const</c></summary>
    public uint GetNumGlobalFuncs() =>
        Bindings.BSScriptObjectTypeInfo.GetNumGlobalFuncs(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetNumInitalValues() const</c></summary>
    public uint GetNumInitalValues() =>
        Bindings.BSScriptObjectTypeInfo.GetNumInitalValues(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetNumMemberFuncs() const</c></summary>
    public uint GetNumMemberFuncs() =>
        Bindings.BSScriptObjectTypeInfo.GetNumMemberFuncs(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetNumNamedStates() const</c></summary>
    public uint GetNumNamedStates() =>
        Bindings.BSScriptObjectTypeInfo.GetNumNamedStates(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetNumProperties() const</c></summary>
    public uint GetNumProperties() =>
        Bindings.BSScriptObjectTypeInfo.GetNumProperties(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetNumUserFlags() const</c></summary>
    public uint GetNumUserFlags() =>
        Bindings.BSScriptObjectTypeInfo.GetNumUserFlags(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetNumVariables() const</c></summary>
    public uint GetNumVariables() =>
        Bindings.BSScriptObjectTypeInfo.GetNumVariables(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetParent()</c></summary>
    public BSScriptObjectTypeInfo? GetParent()
    {
        var result = Bindings.BSScriptObjectTypeInfo.GetParentOverload93acc37f817a33fa(Handle);
        return ShareLifetime(BSScriptObjectTypeInfo.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetParent() const</c></summary>
    public BSScriptObjectTypeInfo? GetParentReadOnly()
    {
        var result = Bindings.BSScriptObjectTypeInfo.GetParentOverloadd5770835492a6565(Handle);
        return ShareLifetime(BSScriptObjectTypeInfo.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetPropertyIndex(const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public uint GetPropertyIndex(DetailBSFixedStringOfCharAndFalse name)
    {
        ArgumentNullException.ThrowIfNull(name);

        return Bindings.BSScriptObjectTypeInfo.GetPropertyIndex(Handle, name.Handle);
    }

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetPropertyIter()</c></summary>
    public nint GetPropertyIter() =>
        Bindings.BSScriptObjectTypeInfo.GetPropertyIterOverload1e3d668306c58171(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetPropertyIter() const</c></summary>
    public nint GetPropertyIterReadOnly() =>
        Bindings.BSScriptObjectTypeInfo.GetPropertyIterOverload47229c23a92a1cae(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetRawType() const</c></summary>
    public uint GetRawType() =>
        Bindings.BSScriptObjectTypeInfo.GetRawType(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetTotalNumVariables() const</c></summary>
    public uint GetTotalNumVariables() =>
        Bindings.BSScriptObjectTypeInfo.GetTotalNumVariables(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetUnlinkedFunctionIter()</c></summary>
    public nint GetUnlinkedFunctionIter() =>
        Bindings.BSScriptObjectTypeInfo.GetUnlinkedFunctionIterOverload7eae7b0069e3cea6(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetUnlinkedFunctionIter() const</c></summary>
    public nint GetUnlinkedFunctionIterReadOnly() =>
        Bindings.BSScriptObjectTypeInfo.GetUnlinkedFunctionIterOverload9cc4104cf56e7979(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetUserFlagIter()</c></summary>
    public BSScriptObjectTypeInfoUserFlagInfo? GetUserFlagIter()
    {
        var result = Bindings.BSScriptObjectTypeInfo.GetUserFlagIterOverloadc4af89a3991d37d5(Handle);
        return ShareLifetime(BSScriptObjectTypeInfoUserFlagInfo.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetUserFlagIter() const</c></summary>
    public BSScriptObjectTypeInfoUserFlagInfo? GetUserFlagIterReadOnly()
    {
        var result = Bindings.BSScriptObjectTypeInfo.GetUserFlagIterOverload9ba7d965bdd6d12a(Handle);
        return ShareLifetime(BSScriptObjectTypeInfoUserFlagInfo.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetVariableCount() const</c></summary>
    public uint GetVariableCount() =>
        Bindings.BSScriptObjectTypeInfo.GetVariableCount(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetVariableIter()</c></summary>
    public nint GetVariableIter() =>
        Bindings.BSScriptObjectTypeInfo.GetVariableIterOverloada94ac2703e59d284(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::GetVariableIter() const</c></summary>
    public nint GetVariableIterReadOnly() =>
        Bindings.BSScriptObjectTypeInfo.GetVariableIterOverloadf1a1714e1cf6836f(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::IsLinked() const</c></summary>
    public bool IsLinked() =>
        Bindings.BSScriptObjectTypeInfo.IsLinked(Handle);

    /// <summary><c>RE::BSScript::ObjectTypeInfo::Valid() const</c></summary>
    public bool Valid() =>
        Bindings.BSScriptObjectTypeInfo.Valid(Handle);
}
