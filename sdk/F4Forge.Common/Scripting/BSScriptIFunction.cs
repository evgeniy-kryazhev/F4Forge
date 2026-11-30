namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::IFunction</c>.</summary>
public sealed class BSScriptIFunction : CommonLibObject
{
    internal BSScriptIFunction(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIFunction? FromHandle(nint address) => address == 0 ? null : new BSScriptIFunction(address);

    /// <summary><c>RE::BSScript::IFunction::Call(const RE::BSTSmartPointer&lt;RE::BSScript::Stack, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, RE::BSScript::ErrorLogger &amp;, RE::BSScript::Internal::VirtualMachine &amp;, bool) const</c></summary>
    public int Call(nint stack, BSScriptErrorLogger errorLogger, BSScriptInternalVirtualMachine vm, bool inScriptTasklet)
    {
        ArgumentNullException.ThrowIfNull(errorLogger);
        ArgumentNullException.ThrowIfNull(vm);

        return Bindings.BSScriptIFunction.Call(Handle, stack, errorLogger.Handle, vm.Handle, inScriptTasklet);
    }

    /// <summary><c>RE::BSScript::IFunction::CanBeCalledFromTasklets() const</c></summary>
    public bool CanBeCalledFromTasklets() =>
        Bindings.BSScriptIFunction.CanBeCalledFromTasklets(Handle);

    /// <summary><c>RE::BSScript::IFunction::GetDocString() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetDocString()
    {
        var result = Bindings.BSScriptIFunction.GetDocString(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::IFunction::GetFunctionType() const</c></summary>
    public int GetFunctionType() =>
        Bindings.BSScriptIFunction.GetFunctionType(Handle);

    /// <summary><c>RE::BSScript::IFunction::GetIsEmpty() const</c></summary>
    public bool GetIsEmpty() =>
        Bindings.BSScriptIFunction.GetIsEmpty(Handle);

    /// <summary><c>RE::BSScript::IFunction::GetIsNative() const</c></summary>
    public bool GetIsNative() =>
        Bindings.BSScriptIFunction.GetIsNative(Handle);

    /// <summary><c>RE::BSScript::IFunction::GetIsStatic() const</c></summary>
    public bool GetIsStatic() =>
        Bindings.BSScriptIFunction.GetIsStatic(Handle);

    /// <summary><c>RE::BSScript::IFunction::GetName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetName()
    {
        var result = Bindings.BSScriptIFunction.GetName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::IFunction::GetObjectTypeName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetObjectTypeName()
    {
        var result = Bindings.BSScriptIFunction.GetObjectTypeName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::IFunction::GetParam(unsigned int, RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::BSScript::TypeInfo &amp;) const</c></summary>
    public void GetParam(uint param, DetailBSFixedStringOfCharAndFalse paramName, BSScriptTypeInfo paramType)
    {
        ArgumentNullException.ThrowIfNull(paramName);
        ArgumentNullException.ThrowIfNull(paramType);

        Bindings.BSScriptIFunction.GetParam(Handle, param, paramName.Handle, paramType.Handle);
    }

    /// <summary><c>RE::BSScript::IFunction::GetParamCount() const</c></summary>
    public uint GetParamCount() =>
        Bindings.BSScriptIFunction.GetParamCount(Handle);

    /// <summary><c>RE::BSScript::IFunction::GetReturnType() const</c></summary>
    public OwnedValue<BSScriptTypeInfo> GetReturnType()
    {
        var result = Bindings.BSScriptIFunction.GetReturnType(Handle);
        return OwnedValue<BSScriptTypeInfo>.Create(result, static address => new BSScriptTypeInfo(address));
    }

    /// <summary><c>RE::BSScript::IFunction::GetSourceFilename() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetSourceFilename()
    {
        var result = Bindings.BSScriptIFunction.GetSourceFilename(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::IFunction::GetStackFrameSize() const</c></summary>
    public uint GetStackFrameSize() =>
        Bindings.BSScriptIFunction.GetStackFrameSize(Handle);

    /// <summary><c>RE::BSScript::IFunction::GetStateName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetStateName()
    {
        var result = Bindings.BSScriptIFunction.GetStateName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BSScript::IFunction::GetUserFlags() const</c></summary>
    public uint GetUserFlags() =>
        Bindings.BSScriptIFunction.GetUserFlags(Handle);

    /// <summary><c>RE::BSScript::IFunction::GetVarNameForStackIndex(unsigned int, RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool GetVarNameForStackIndex(uint index, DetailBSFixedStringOfCharAndFalse variableName)
    {
        ArgumentNullException.ThrowIfNull(variableName);

        return Bindings.BSScriptIFunction.GetVarNameForStackIndex(Handle, index, variableName.Handle);
    }

    /// <summary><c>RE::BSScript::IFunction::InsertLocals(RE::BSScript::StackFrame &amp;) const</c></summary>
    public void InsertLocals(BSScriptStackFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);

        Bindings.BSScriptIFunction.InsertLocals(Handle, frame.Handle);
    }

    /// <summary><c>RE::BSScript::IFunction::SetCallableFromTasklets(bool)</c></summary>
    public void SetCallableFromTasklets(bool taskletCallable) =>
        Bindings.BSScriptIFunction.SetCallableFromTasklets(Handle, taskletCallable);

    /// <summary><c>RE::BSScript::IFunction::TranslateIPToLineNumber(unsigned int, unsigned int &amp;) const</c></summary>
    public unsafe bool TranslateIPToLineNumber(uint ip, ref uint lineNumber)
    {
        fixed (uint* lineNumberPointer = &lineNumber)
        {
            return Bindings.BSScriptIFunction.TranslateIPToLineNumber(Handle, ip, (nint)lineNumberPointer);
        }
    }

    /// <summary><c>RE::BSScript::IFunction::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BSScriptIFunction.OperatorDeleteOverloadb918fc9bc4911641(ptr);

    /// <summary><c>RE::BSScript::IFunction::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload80228b68c52c3b36(nint ptr, ulong arg1) =>
        Bindings.BSScriptIFunction.OperatorDeleteOverloada51ec7600f618dae(ptr, arg1);

    /// <summary><c>RE::BSScript::IFunction::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload9a40a13a86c15ff4(nint ptr, ulong arg1) =>
        Bindings.BSScriptIFunction.OperatorDeleteOverload2c3c55d609cd9bfc(ptr, arg1);

    /// <summary><c>RE::BSScript::IFunction::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSScriptIFunction.OperatorDeleteOverloadd5952bb10cf94203(ptr, arg1, arg2);

    /// <summary><c>RE::BSScript::IFunction::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BSScriptIFunction.OperatorDeleteOverload14af3099d61a7275(arg0, arg1);

    /// <summary><c>RE::BSScript::IFunction::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BSScriptIFunction.OperatorDeleteArrayOverload4bedb54f59a449c9(ptr);

    /// <summary><c>RE::BSScript::IFunction::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload9ae9c8d847b64a9e(nint ptr, ulong arg1) =>
        Bindings.BSScriptIFunction.OperatorDeleteArrayOverload8cfa6aa2a54afa66(ptr, arg1);

    /// <summary><c>RE::BSScript::IFunction::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload46fcc8b670c6d3ec(nint ptr, ulong arg1) =>
        Bindings.BSScriptIFunction.OperatorDeleteArrayOverloadb849f69ec85b6d64(ptr, arg1);

    /// <summary><c>RE::BSScript::IFunction::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadb44d61ab60390f3(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSScriptIFunction.OperatorDeleteArrayOverloada545903e71ea12fb(ptr, arg1, arg2);

    /// <summary><c>RE::BSScript::IFunction::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BSScriptIFunction.OperatorDeleteArrayOverload6c228b01a960640d(arg0, arg1);

    /// <summary><c>RE::BSScript::IFunction::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BSScriptIFunction.OperatorNewOverloadbe8eba6f404a4ec7(count);

    /// <summary><c>RE::BSScript::IFunction::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BSScriptIFunction.OperatorNewOverload70289f3e3992752c(count, alignment);

    /// <summary><c>RE::BSScript::IFunction::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSScriptIFunction.OperatorNewOverloadc845524a96cb2afe(arg0, arg1, ptr);

    /// <summary><c>RE::BSScript::IFunction::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BSScriptIFunction.OperatorNewOverloadf81ebeca12556af3(arg0, ptr);

    /// <summary><c>RE::BSScript::IFunction::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BSScriptIFunction.OperatorNewArrayOverload5a894f4560aec147(count);

    /// <summary><c>RE::BSScript::IFunction::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BSScriptIFunction.OperatorNewArrayOverload197239d1ec41ebac(count, alignment);

    /// <summary><c>RE::BSScript::IFunction::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArrayOverload3f1af5fceb1c5c8(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSScriptIFunction.OperatorNewArrayOverload33d4e3558d9a8a7e(arg0, arg1, ptr);

    /// <summary><c>RE::BSScript::IFunction::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BSScriptIFunction.OperatorNewArrayOverload48796c8f0db05e73(arg0, ptr);
}
