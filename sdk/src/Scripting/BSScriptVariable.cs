namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::Variable</c>.</summary>
public sealed class BSScriptVariable : CommonLibObject
{
    internal BSScriptVariable(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptVariable? FromHandle(nint address) => address == 0 ? null : new BSScriptVariable(address);

    /// <summary><c>RE::BSScript::Variable::GetType() const</c></summary>
    public OwnedValue<BSScriptTypeInfo> GetNativeType()
    {
        var result = Bindings.BSScriptVariable.GetType(Handle);
        return OwnedValue<BSScriptTypeInfo>.Create(result, static address => new BSScriptTypeInfo(address));
    }

    /// <summary><c>RE::BSScript::Variable::Variable()</c></summary>
    public static OwnedValue<BSScriptVariable> Create()
    {
        var result = Bindings.BSScriptVariable.CreateOverload70fd3052945c15ef();
        return OwnedValue<BSScriptVariable>.Create(result, static address => new BSScriptVariable(address));
    }

    /// <summary><c>RE::BSScript::Variable::Variable(RE::BSScript::Variable &amp;&amp;)</c></summary>
    public static OwnedValue<BSScriptVariable> Create(nint arg0)
    {
        var result = Bindings.BSScriptVariable.CreateOverload385a2263dca6045e(arg0);
        return OwnedValue<BSScriptVariable>.Create(result, static address => new BSScriptVariable(address));
    }

    /// <summary><c>RE::BSScript::Variable::Variable(const RE::BSScript::Variable &amp;)</c></summary>
    public static OwnedValue<BSScriptVariable> Create(BSScriptVariable rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.BSScriptVariable.CreateOverload30fc89e90e10fbc1(rhs.Handle);
        return OwnedValue<BSScriptVariable>.Create(result, static address => new BSScriptVariable(address));
    }

    /// <summary><c>RE::BSScript::Variable::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BSScriptVariable.OperatorDeleteOverloade24f65c9bf66247c(ptr);

    /// <summary><c>RE::BSScript::Variable::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadce5d1d259973be83(nint ptr, ulong arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteOverloadce5d1d259973be83(ptr, arg1);

    /// <summary><c>RE::BSScript::Variable::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload16d5dcc42a9fbc0d(nint ptr, ulong arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteOverload16d5dcc42a9fbc0d(ptr, arg1);

    /// <summary><c>RE::BSScript::Variable::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSScriptVariable.OperatorDeleteOverloadb34329168f9c5842(ptr, arg1, arg2);

    /// <summary><c>RE::BSScript::Variable::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteOverload91deb07a0fc056b8(arg0, arg1);

    /// <summary><c>RE::BSScript::Variable::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BSScriptVariable.OperatorDeleteArrayOverload627b9aa17d26a588(ptr);

    /// <summary><c>RE::BSScript::Variable::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload3d63fb869fb4ea37(nint ptr, ulong arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteArrayOverload3d63fb869fb4ea37(ptr, arg1);

    /// <summary><c>RE::BSScript::Variable::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadc755765b1121d091(nint ptr, ulong arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteArrayOverloadc755765b1121d091(ptr, arg1);

    /// <summary><c>RE::BSScript::Variable::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSScriptVariable.OperatorDeleteArrayOverload7318ca2634f273be(ptr, arg1, arg2);

    /// <summary><c>RE::BSScript::Variable::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteArrayOverload1a9512e27180b664(arg0, arg1);

    /// <summary><c>RE::BSScript::Variable::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BSScriptVariable.OperatorNewOverload446ee3d26494f974(count);

    /// <summary><c>RE::BSScript::Variable::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BSScriptVariable.OperatorNewOverloadded3f75a5162558b(count, alignment);

    /// <summary><c>RE::BSScript::Variable::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSScriptVariable.OperatorNewOverload6a5cbbcd5560451b(arg0, arg1, ptr);

    /// <summary><c>RE::BSScript::Variable::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BSScriptVariable.OperatorNewOverloada1a960e579a269b0(arg0, ptr);

    /// <summary><c>RE::BSScript::Variable::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BSScriptVariable.OperatorNewArrayOverloadff5a1fa703407684(count);

    /// <summary><c>RE::BSScript::Variable::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BSScriptVariable.OperatorNewArrayOverload868964f409c4899b(count, alignment);

    /// <summary><c>RE::BSScript::Variable::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSScriptVariable.OperatorNewArrayOverload95df3f3f5d19c14b(arg0, arg1, ptr);

    /// <summary><c>RE::BSScript::Variable::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BSScriptVariable.OperatorNewArrayOverload3a4fc938755abe60(arg0, ptr);

    /// <summary><c>RE::BSScript::Variable::operator=(RE::BSScript::Variable &amp;&amp;)</c></summary>
    public BSScriptVariable OperatorAssignOverloadf7c87ba66c6a0663(nint arg0)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverloadf7c87ba66c6a0663(Handle, arg0);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(RE::BSScript::Variable *)</c></summary>
    public BSScriptVariable OperatorAssignOverloadb54f80f49cbf3d91(BSScriptVariable? variable)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverloadb54f80f49cbf3d91(Handle, variable?.Handle ?? 0);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(RE::BSTSmartPointer&lt;RE::BSScript::Array, RE::BSTSmartPointerIntrusiveRefCount&gt;)</c></summary>
    public BSScriptVariable OperatorAssignOverloadf8aabf6e8bcf33f5(nint array)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverloadf8aabf6e8bcf33f5(Handle, array);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt;)</c></summary>
    public BSScriptVariable OperatorAssignOverload1cedc622ab94bd67(nint @object)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverload1cedc622ab94bd67(Handle, @object);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(RE::BSTSmartPointer&lt;RE::BSScript::Struct, RE::BSTSmartPointerIntrusiveRefCount&gt;)</c></summary>
    public BSScriptVariable OperatorAssignOverload7c1b9c5ebc9c35d9(nint @struct)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverload7c1b9c5ebc9c35d9(Handle, @struct);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(RE::detail::BSFixedString&lt;char, false&gt;)</c></summary>
    public BSScriptVariable OperatorAssign(DetailBSFixedStringOfCharAndFalse @string)
    {
        ArgumentNullException.ThrowIfNull(@string);

        var result = Bindings.BSScriptVariable.OperatorAssignOverload173c4d9f27d58fb7(Handle, @string.Handle);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(bool)</c></summary>
    public BSScriptVariable OperatorAssign(bool boolean)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverloadd616e649098d3b40(Handle, boolean);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(const RE::BSScript::Variable &amp;)</c></summary>
    public BSScriptVariable OperatorAssignOverload6ca96b533f629fbe(BSScriptVariable rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.BSScriptVariable.OperatorAssignOverload6ca96b533f629fbe(Handle, rhs.Handle);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(float)</c></summary>
    public BSScriptVariable OperatorAssign(float @float)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverload12db04df05446f78(Handle, @float);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(int)</c></summary>
    public BSScriptVariable OperatorAssign(int signed)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverloadd345154054324db9(Handle, signed);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(std::nullptr_t)</c></summary>
    public BSScriptVariable OperatorAssignOverload8392937b1ef7478f(nint arg0)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverload8392937b1ef7478f(Handle, arg0);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(unsigned int)</c></summary>
    public BSScriptVariable OperatorAssign(uint unsigned)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverloadff443edf1240a0f2(Handle, unsigned);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::reset()</c></summary>
    public void Reset() =>
        Bindings.BSScriptVariable.Reset(Handle);
}
