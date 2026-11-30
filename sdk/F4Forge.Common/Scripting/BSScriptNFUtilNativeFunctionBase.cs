namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::NF_util::NativeFunctionBase</c>.</summary>
public sealed class BSScriptNFUtilNativeFunctionBase : CommonLibObject
{
    internal BSScriptNFUtilNativeFunctionBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptNFUtilNativeFunctionBase? FromHandle(nint address) => address == 0 ? null : new BSScriptNFUtilNativeFunctionBase(address);

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::Call(const RE::BSTSmartPointer&lt;RE::BSScript::Stack, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, RE::BSScript::ErrorLogger &amp;, RE::BSScript::Internal::VirtualMachine &amp;, bool) const</c></summary>
    public int Call(nint stack, BSScriptErrorLogger errorLogger, BSScriptInternalVirtualMachine vm, bool inScriptTasklet)
    {
        ArgumentNullException.ThrowIfNull(errorLogger);
        ArgumentNullException.ThrowIfNull(vm);

        return Bindings.BSScriptNFUtilNativeFunctionBase.Call(Handle, stack, errorLogger.Handle, vm.Handle, inScriptTasklet);
    }

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::CanBeCalledFromTasklets() const</c></summary>
    public bool CanBeCalledFromTasklets() =>
        Bindings.BSScriptNFUtilNativeFunctionBase.CanBeCalledFromTasklets(Handle);

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetDocString() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetDocString()
    {
        var result = Bindings.BSScriptNFUtilNativeFunctionBase.GetDocString(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetFunctionType() const</c></summary>
    public int GetFunctionType() =>
        Bindings.BSScriptNFUtilNativeFunctionBase.GetFunctionType(Handle);

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetIsEmpty() const</c></summary>
    public bool GetIsEmpty() =>
        Bindings.BSScriptNFUtilNativeFunctionBase.GetIsEmpty(Handle);

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetIsNative() const</c></summary>
    public bool GetIsNative() =>
        Bindings.BSScriptNFUtilNativeFunctionBase.GetIsNative(Handle);

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetIsStatic() const</c></summary>
    public bool GetIsStatic() =>
        Bindings.BSScriptNFUtilNativeFunctionBase.GetIsStatic(Handle);

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetName()
    {
        var result = Bindings.BSScriptNFUtilNativeFunctionBase.GetName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetObjectTypeName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetObjectTypeName()
    {
        var result = Bindings.BSScriptNFUtilNativeFunctionBase.GetObjectTypeName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetParam(unsigned int, RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSScript::TypeInfo &amp;) const</c></summary>
    public void GetParam(uint param, DetailBSFixedStringOfCharAndFalse paramName, BSScriptTypeInfo paramType)
    {
        ArgumentNullException.ThrowIfNull(paramName);
        ArgumentNullException.ThrowIfNull(paramType);

        Bindings.BSScriptNFUtilNativeFunctionBase.GetParam(Handle, param, paramName.Handle, paramType.Handle);
    }

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetParamCount() const</c></summary>
    public uint GetParamCount() =>
        Bindings.BSScriptNFUtilNativeFunctionBase.GetParamCount(Handle);

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetReturnType() const</c></summary>
    public OwnedValue<BSScriptTypeInfo> GetReturnType()
    {
        var result = Bindings.BSScriptNFUtilNativeFunctionBase.GetReturnType(Handle);
        return OwnedValue<BSScriptTypeInfo>.Create(result, static address => new BSScriptTypeInfo(address));
    }

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetSourceFilename() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetSourceFilename()
    {
        var result = Bindings.BSScriptNFUtilNativeFunctionBase.GetSourceFilename(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetStackFrameSize() const</c></summary>
    public uint GetStackFrameSize() =>
        Bindings.BSScriptNFUtilNativeFunctionBase.GetStackFrameSize(Handle);

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetStateName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetStateName()
    {
        var result = Bindings.BSScriptNFUtilNativeFunctionBase.GetStateName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetUserFlags() const</c></summary>
    public uint GetUserFlags() =>
        Bindings.BSScriptNFUtilNativeFunctionBase.GetUserFlags(Handle);

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::GetVarNameForStackIndex(unsigned int, RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool GetVarNameForStackIndex(uint index, DetailBSFixedStringOfCharAndFalse variableName)
    {
        ArgumentNullException.ThrowIfNull(variableName);

        return Bindings.BSScriptNFUtilNativeFunctionBase.GetVarNameForStackIndex(Handle, index, variableName.Handle);
    }

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::HasStub() const</c></summary>
    public bool HasStub() =>
        Bindings.BSScriptNFUtilNativeFunctionBase.HasStub(Handle);

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::InsertLocals(RE::BSScript::StackFrame &amp;) const</c></summary>
    public void InsertLocals(BSScriptStackFrame arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        Bindings.BSScriptNFUtilNativeFunctionBase.InsertLocals(Handle, arg0.Handle);
    }

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::MarshallAndDispatch(RE::BSScript::Variable &amp;, RE::BSScript::Internal::VirtualMachine &amp;, unsigned int, RE::BSScript::Variable &amp;, const RE::BSScript::StackFrame &amp;) const</c></summary>
    public bool MarshallAndDispatch(
        BSScriptVariable self2,
        BSScriptInternalVirtualMachine vm,
        uint stackID,
        BSScriptVariable retVal,
        BSScriptStackFrame stackFrame)
    {
        ArgumentNullException.ThrowIfNull(self2);
        ArgumentNullException.ThrowIfNull(vm);
        ArgumentNullException.ThrowIfNull(retVal);
        ArgumentNullException.ThrowIfNull(stackFrame);

        return Bindings.BSScriptNFUtilNativeFunctionBase.MarshallAndDispatch(
            Handle,
            self2.Handle,
            vm.Handle,
            stackID,
            retVal.Handle,
            stackFrame.Handle);
    }

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::SetCallableFromTasklets(bool)</c></summary>
    public void SetCallableFromTasklets(bool taskletCallable) =>
        Bindings.BSScriptNFUtilNativeFunctionBase.SetCallableFromTasklets(Handle, taskletCallable);

    /// <summary><c>RE::BSScript::NF_util::NativeFunctionBase::TranslateIPToLineNumber(unsigned int, unsigned int &amp;) const</c></summary>
    public unsafe bool TranslateIPToLineNumber(uint arg0, ref uint lineNumber)
    {
        fixed (uint* lineNumberPointer = &lineNumber)
        {
            return Bindings.BSScriptNFUtilNativeFunctionBase.TranslateIPToLineNumber(Handle, arg0, (nint)lineNumberPointer);
        }
    }
}
