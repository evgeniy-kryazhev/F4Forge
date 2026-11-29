namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::Internal::ScriptFunction</c>.</summary>
public sealed class BSScriptInternalScriptFunction : CommonLibObject
{
    internal BSScriptInternalScriptFunction(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptInternalScriptFunction? FromHandle(nint address) => address == 0 ? null : new BSScriptInternalScriptFunction(address);

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::Call(const RE::BSTSmartPointer&lt;RE::BSScript::Stack, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, RE::BSScript::ErrorLogger &amp;, RE::BSScript::Internal::VirtualMachine &amp;, bool) const</c></summary>
    public int Call(nint stack, BSScriptErrorLogger errorLogger, BSScriptInternalVirtualMachine vm, bool inScriptTasklet)
    {
        ArgumentNullException.ThrowIfNull(errorLogger);
        ArgumentNullException.ThrowIfNull(vm);

        return Bindings.BSScriptInternalScriptFunction.Call(Handle, stack, errorLogger.Handle, vm.Handle, inScriptTasklet);
    }

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::CanBeCalledFromTasklets() const</c></summary>
    public bool CanBeCalledFromTasklets() =>
        Bindings.BSScriptInternalScriptFunction.CanBeCalledFromTasklets(Handle);

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetDocString() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetDocString()
    {
        var result = Bindings.BSScriptInternalScriptFunction.GetDocString(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetFunctionType() const</c></summary>
    public int GetFunctionType() =>
        Bindings.BSScriptInternalScriptFunction.GetFunctionType(Handle);

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetIsEmpty() const</c></summary>
    public bool GetIsEmpty() =>
        Bindings.BSScriptInternalScriptFunction.GetIsEmpty(Handle);

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetIsNative() const</c></summary>
    public bool GetIsNative() =>
        Bindings.BSScriptInternalScriptFunction.GetIsNative(Handle);

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetIsStatic() const</c></summary>
    public bool GetIsStatic() =>
        Bindings.BSScriptInternalScriptFunction.GetIsStatic(Handle);

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetName()
    {
        var result = Bindings.BSScriptInternalScriptFunction.GetName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetObjectTypeName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetObjectTypeName()
    {
        var result = Bindings.BSScriptInternalScriptFunction.GetObjectTypeName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetParam(unsigned int, RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSScript::TypeInfo &amp;) const</c></summary>
    public void GetParam(uint param, DetailBSFixedStringOfCharAndFalse paramName, BSScriptTypeInfo paramType)
    {
        ArgumentNullException.ThrowIfNull(paramName);
        ArgumentNullException.ThrowIfNull(paramType);

        Bindings.BSScriptInternalScriptFunction.GetParam(Handle, param, paramName.Handle, paramType.Handle);
    }

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetParamCount() const</c></summary>
    public uint GetParamCount() =>
        Bindings.BSScriptInternalScriptFunction.GetParamCount(Handle);

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetReturnType() const</c></summary>
    public OwnedValue<BSScriptTypeInfo> GetReturnType()
    {
        var result = Bindings.BSScriptInternalScriptFunction.GetReturnType(Handle);
        return OwnedValue<BSScriptTypeInfo>.Create(result, static address => new BSScriptTypeInfo(address));
    }

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetSourceFilename() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetSourceFilename()
    {
        var result = Bindings.BSScriptInternalScriptFunction.GetSourceFilename(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetStackFrameSize() const</c></summary>
    public uint GetStackFrameSize() =>
        Bindings.BSScriptInternalScriptFunction.GetStackFrameSize(Handle);

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetStateName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetStateName()
    {
        var result = Bindings.BSScriptInternalScriptFunction.GetStateName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetUserFlags() const</c></summary>
    public uint GetUserFlags() =>
        Bindings.BSScriptInternalScriptFunction.GetUserFlags(Handle);

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::GetVarNameForStackIndex(unsigned int, RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool GetVarNameForStackIndex(uint idx, DetailBSFixedStringOfCharAndFalse @out)
    {
        ArgumentNullException.ThrowIfNull(@out);

        return Bindings.BSScriptInternalScriptFunction.GetVarNameForStackIndex(Handle, idx, @out.Handle);
    }

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::InsertLocals(RE::BSScript::StackFrame &amp;) const</c></summary>
    public void InsertLocals(BSScriptStackFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);

        Bindings.BSScriptInternalScriptFunction.InsertLocals(Handle, frame.Handle);
    }

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::SetCallableFromTasklets(bool)</c></summary>
    public void SetCallableFromTasklets(bool taskletCallable) =>
        Bindings.BSScriptInternalScriptFunction.SetCallableFromTasklets(Handle, taskletCallable);

    /// <summary><c>RE::BSScript::Internal::ScriptFunction::TranslateIPToLineNumber(unsigned int, unsigned int &amp;) const</c></summary>
    public unsafe bool TranslateIPToLineNumber(uint ip, ref uint lineNumber)
    {
        fixed (uint* lineNumberPointer = &lineNumber)
        {
            return Bindings.BSScriptInternalScriptFunction.TranslateIPToLineNumber(Handle, ip, (nint)lineNumberPointer);
        }
    }
}
