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
        var result = Bindings.BSScriptVariable.CreateOverload1ebfdcde36c01ab8(arg0);
        return OwnedValue<BSScriptVariable>.Create(result, static address => new BSScriptVariable(address));
    }

    /// <summary><c>RE::BSScript::Variable::Variable(const RE::BSScript::Variable &amp;)</c></summary>
    public static OwnedValue<BSScriptVariable> Create(BSScriptVariable rhs)
    {
        ArgumentNullException.ThrowIfNull(rhs);

        var result = Bindings.BSScriptVariable.CreateOverload43c80e2b7f3735e1(rhs.Handle);
        return OwnedValue<BSScriptVariable>.Create(result, static address => new BSScriptVariable(address));
    }

    /// <summary><c>RE::BSScript::Variable::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BSScriptVariable.OperatorDeleteOverloadcbf2da913c896e5a(ptr);

    /// <summary><c>RE::BSScript::Variable::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadce5d1d259973be83(nint ptr, ulong arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteOverload36556cfc54b15401(ptr, arg1);

    /// <summary><c>RE::BSScript::Variable::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload16d5dcc42a9fbc0d(nint ptr, ulong arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteOverloada3f3163dbb39989b(ptr, arg1);

    /// <summary><c>RE::BSScript::Variable::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSScriptVariable.OperatorDeleteOverload3d0a02cd71d40938(ptr, arg1, arg2);

    /// <summary><c>RE::BSScript::Variable::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteOverload6571be4491e0b844(arg0, arg1);

    /// <summary><c>RE::BSScript::Variable::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BSScriptVariable.OperatorDeleteArrayOverload4789b9f1a87ccbbe(ptr);

    /// <summary><c>RE::BSScript::Variable::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload3d63fb869fb4ea37(nint ptr, ulong arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteArrayOverloada860da9e57fe980d(ptr, arg1);

    /// <summary><c>RE::BSScript::Variable::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadc755765b1121d091(nint ptr, ulong arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteArrayOverload32f779565667117(ptr, arg1);

    /// <summary><c>RE::BSScript::Variable::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSScriptVariable.OperatorDeleteArrayOverload9c117d4b0dadd7bc(ptr, arg1, arg2);

    /// <summary><c>RE::BSScript::Variable::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BSScriptVariable.OperatorDeleteArrayOverload3e6fe6a02b9e07b0(arg0, arg1);

    /// <summary><c>RE::BSScript::Variable::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BSScriptVariable.OperatorNewOverload446ee3d26494f974(count);

    /// <summary><c>RE::BSScript::Variable::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BSScriptVariable.OperatorNewOverloadded3f75a5162558b(count, alignment);

    /// <summary><c>RE::BSScript::Variable::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSScriptVariable.OperatorNewOverload39898b45ea4f104f(arg0, arg1, ptr);

    /// <summary><c>RE::BSScript::Variable::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BSScriptVariable.OperatorNewOverloade0dd122dd7bd18d6(arg0, ptr);

    /// <summary><c>RE::BSScript::Variable::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BSScriptVariable.OperatorNewArrayOverloadff5a1fa703407684(count);

    /// <summary><c>RE::BSScript::Variable::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BSScriptVariable.OperatorNewArrayOverload868964f409c4899b(count, alignment);

    /// <summary><c>RE::BSScript::Variable::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSScriptVariable.OperatorNewArrayOverload55937e00bbd5ab9f(arg0, arg1, ptr);

    /// <summary><c>RE::BSScript::Variable::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BSScriptVariable.OperatorNewArrayOverload72966b64c3b8a5e6(arg0, ptr);

    /// <summary><c>RE::BSScript::Variable::operator=(RE::BSScript::Variable &amp;&amp;)</c></summary>
    public BSScriptVariable OperatorAssignOverloadf7c87ba66c6a0663(nint arg0)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverloada322caf49236093b(Handle, arg0);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(RE::BSScript::Variable *)</c></summary>
    public BSScriptVariable OperatorAssignOverloadb54f80f49cbf3d91(BSScriptVariable? variable)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverload4ec9e6e4e72ad769(Handle, variable?.Handle ?? 0);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(RE::BSTSmartPointer&lt;RE::BSScript::Array, RE::BSTSmartPointerIntrusiveRefCount&gt;)</c></summary>
    public BSScriptVariable OperatorAssignOverloadf8aabf6e8bcf33f5(nint array)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverloadad65c7f612e0f064(Handle, array);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(RE::BSTSmartPointer&lt;RE::BSScript::Object, RE::BSTSmartPointerIntrusiveRefCount&gt;)</c></summary>
    public BSScriptVariable OperatorAssignOverload1cedc622ab94bd67(nint @object)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverloadb3b26b70a58d739a(Handle, @object);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(RE::BSTSmartPointer&lt;RE::BSScript::Struct, RE::BSTSmartPointerIntrusiveRefCount&gt;)</c></summary>
    public BSScriptVariable OperatorAssignOverload7c1b9c5ebc9c35d9(nint @struct)
    {
        var result = Bindings.BSScriptVariable.OperatorAssignOverloade0cd737a8b53d348(Handle, @struct);
        return ShareLifetime(new BSScriptVariable(result));
    }

    /// <summary><c>RE::BSScript::Variable::operator=(RE::detail::BSFixedString&lt;char, false&gt;)</c></summary>
    public BSScriptVariable OperatorAssign(DetailBSFixedStringOfCharAndFalse @string)
    {
        ArgumentNullException.ThrowIfNull(@string);

        var result = Bindings.BSScriptVariable.OperatorAssignOverload728c1647471bbf8d(Handle, @string.Handle);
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

        var result = Bindings.BSScriptVariable.OperatorAssignOverloadb4ee836e3deb12e8(Handle, rhs.Handle);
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
