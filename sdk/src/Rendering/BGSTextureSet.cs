namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSTextureSet</c>.</summary>
public sealed class BGSTextureSet : CommonLibObject, IGameForm<BGSTextureSet>
{
    internal BGSTextureSet(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSTextureSet? FromHandle(nint address) => address == 0 ? null : new BGSTextureSet(address);

    /// <summary>Views the same native address as its primary TESBoundObject base subobject.</summary>
    public TESBoundObject AsTESBoundObject() => ShareLifetime(new TESBoundObject(Handle));

    /// <summary>Views the same native address as its primary TESObject base subobject.</summary>
    public TESObject AsTESObject() => ShareLifetime(new TESObject(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x09;

    /// <summary><c>RE::BGSTextureSet::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BGSTextureSet.OperatorDeleteOverloada636e4d98ffed50b(ptr);

    /// <summary><c>RE::BGSTextureSet::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload45bdb8093b6e09a8(nint ptr, ulong arg1) =>
        Bindings.BGSTextureSet.OperatorDeleteOverload45bdb8093b6e09a8(ptr, arg1);

    /// <summary><c>RE::BGSTextureSet::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloadab059f8c3380a3f6(nint ptr, ulong arg1) =>
        Bindings.BGSTextureSet.OperatorDeleteOverloadab059f8c3380a3f6(ptr, arg1);

    /// <summary><c>RE::BGSTextureSet::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BGSTextureSet.OperatorDeleteOverload3d6965deb30395b5(ptr, arg1, arg2);

    /// <summary><c>RE::BGSTextureSet::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BGSTextureSet.OperatorDeleteOverloadc69eade3ace7b49b(arg0, arg1);

    /// <summary><c>RE::BGSTextureSet::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BGSTextureSet.OperatorDeleteArrayOverloaddcf73f22f4069bbf(ptr);

    /// <summary><c>RE::BGSTextureSet::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloaddd5f282d76acdef4(nint ptr, ulong arg1) =>
        Bindings.BGSTextureSet.OperatorDeleteArrayOverloaddd5f282d76acdef4(ptr, arg1);

    /// <summary><c>RE::BGSTextureSet::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloade44f8c56b7926e62(nint ptr, ulong arg1) =>
        Bindings.BGSTextureSet.OperatorDeleteArrayOverloade44f8c56b7926e62(ptr, arg1);

    /// <summary><c>RE::BGSTextureSet::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BGSTextureSet.OperatorDeleteArrayOverloadfb1dbbfdd14b1639(ptr, arg1, arg2);

    /// <summary><c>RE::BGSTextureSet::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BGSTextureSet.OperatorDeleteArrayOverload79055bfcdefa9a3f(arg0, arg1);

    /// <summary><c>RE::BGSTextureSet::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BGSTextureSet.OperatorNewOverload45bef7810f1ff5c1(count);

    /// <summary><c>RE::BGSTextureSet::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BGSTextureSet.OperatorNewOverloadda057d1dac18b92e(count, alignment);

    /// <summary><c>RE::BGSTextureSet::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BGSTextureSet.OperatorNewOverload7dab80fe7f43e8be(arg0, arg1, ptr);

    /// <summary><c>RE::BGSTextureSet::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BGSTextureSet.OperatorNewOverload278b86202ede62d5(arg0, ptr);

    /// <summary><c>RE::BGSTextureSet::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BGSTextureSet.OperatorNewArrayOverloadb9a95ab3009b5bd5(count);

    /// <summary><c>RE::BGSTextureSet::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BGSTextureSet.OperatorNewArrayOverload4f7e234482cd8afa(count, alignment);

    /// <summary><c>RE::BGSTextureSet::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BGSTextureSet.OperatorNewArrayOverload1e428cfbee31c18a(arg0, arg1, ptr);

    /// <summary><c>RE::BGSTextureSet::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArrayOverload4dd226678f9f6b9(ulong arg0, nint ptr) =>
        Bindings.BGSTextureSet.OperatorNewArrayOverload4dd226678f9f6b9(arg0, ptr);
}
