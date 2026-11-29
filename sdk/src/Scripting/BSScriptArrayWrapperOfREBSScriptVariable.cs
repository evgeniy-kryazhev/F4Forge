namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;</c>.</summary>
public sealed class BSScriptArrayWrapperOfREBSScriptVariable : CommonLibObject
{
    internal BSScriptArrayWrapperOfREBSScriptVariable(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptArrayWrapperOfREBSScriptVariable? FromHandle(nint address) => address == 0 ? null : new BSScriptArrayWrapperOfREBSScriptVariable(address);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::ArrayWrapper(RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;, RE::BSScript::IVirtualMachine &amp;)</c></summary>
    public static OwnedValue<BSScriptArrayWrapperOfREBSScriptVariable> Create(nint copy, BSScriptIVirtualMachine vm)
    {
        ArgumentNullException.ThrowIfNull(vm);

        var result = Bindings.BSScriptArrayWrapperOfREBSScriptVariable.Create(copy, vm.Handle);
        return OwnedValue<BSScriptArrayWrapperOfREBSScriptVariable>.Create(result, static address => new BSScriptArrayWrapperOfREBSScriptVariable(address));
    }

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::ReplaceArray(RE::BSTArray&lt;RE::BSScript::Variable, RE::BSScrapArrayAllocator&gt; &amp;, RE::BSScript::IVirtualMachine &amp;)</c></summary>
    public void ReplaceArray(nint copy, BSScriptIVirtualMachine vm)
    {
        ArgumentNullException.ThrowIfNull(vm);

        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.ReplaceArray(Handle, copy, vm.Handle);
    }

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorDeleteOverloadfc99190df726a1e7(ptr);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadf648a3cc9cedf54c(nint ptr, ulong arg1) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorDeleteOverloadf648a3cc9cedf54c(ptr, arg1);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload5e4d2e8ff6af740a(nint ptr, ulong arg1) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorDeleteOverload5e4d2e8ff6af740a(ptr, arg1);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorDeleteOverloadf92b6e43c5ffb5f1(ptr, arg1, arg2);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorDeleteOverload58a7cd765f5eb147(arg0, arg1);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorDeleteArrayOverload45be3e45dfd81a93(ptr);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadc4bdc0733e171da0(nint ptr, ulong arg1) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorDeleteArrayOverloadc4bdc0733e171da0(ptr, arg1);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadc0205515c92be3be(nint ptr, ulong arg1) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorDeleteArrayOverloadc0205515c92be3be(ptr, arg1);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorDeleteArrayOverloadac7639981747700d(ptr, arg1, arg2);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorDeleteArrayOverloadbb7d8761af9fb9a3(arg0, arg1);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorNewOverload357fdb6bf509dae5(count);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorNewOverload623aed0423c2924a(count, alignment);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorNewOverload604ffc335517b1fa(arg0, arg1, ptr);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorNewOverload255825be511e7969(arg0, ptr);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorNewArrayOverloadec335a8f635a9e41(count);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorNewArrayOverload8c63349c03b255ae(count, alignment);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorNewArrayOverload233876a04cce153e(arg0, arg1, ptr);

    /// <summary><c>RE::BSScript::ArrayWrapper&lt;RE::BSScript::Variable&gt;::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BSScriptArrayWrapperOfREBSScriptVariable.OperatorNewArrayOverload66e4c92a4ea31b55(arg0, ptr);
}
