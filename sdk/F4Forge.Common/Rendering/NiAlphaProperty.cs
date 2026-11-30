namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiAlphaProperty</c>.</summary>
public sealed class NiAlphaProperty : CommonLibObject
{
    internal NiAlphaProperty(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiAlphaProperty? FromHandle(nint address) => address == 0 ? null : new NiAlphaProperty(address);

    /// <summary>Views the same native address as its primary NiProperty base subobject.</summary>
    public NiProperty AsNiProperty() => ShareLifetime(new NiProperty(Handle));

    /// <summary>Views the same native address as its primary NiObjectNET base subobject.</summary>
    public NiObjectNET AsNiObjectNET() => ShareLifetime(new NiObjectNET(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiAlphaProperty::SetAlphaBlending(bool)</c></summary>
    public void SetAlphaBlending(bool b) =>
        Bindings.NiAlphaProperty.SetAlphaBlending(Handle, b);

    /// <summary><c>RE::NiAlphaProperty::SetAlphaTesting(bool)</c></summary>
    public void SetAlphaTesting(bool b) =>
        Bindings.NiAlphaProperty.SetAlphaTesting(Handle, b);

    /// <summary><c>RE::NiAlphaProperty::SetDestBlendMode(RE::NiAlphaProperty::AlphaFunction)</c></summary>
    public void SetDestBlendMode(int f) =>
        Bindings.NiAlphaProperty.SetDestBlendMode(Handle, f);

    /// <summary><c>RE::NiAlphaProperty::SetSrcBlendMode(RE::NiAlphaProperty::AlphaFunction)</c></summary>
    public void SetSrcBlendMode(int f) =>
        Bindings.NiAlphaProperty.SetSrcBlendMode(Handle, f);

    /// <summary><c>RE::NiAlphaProperty::SetTestMode(RE::NiAlphaProperty::TestFunction)</c></summary>
    public void SetTestMode(int f) =>
        Bindings.NiAlphaProperty.SetTestMode(Handle, f);

    /// <summary><c>RE::NiAlphaProperty::Type()</c></summary>
    public int Type() =>
        Bindings.NiAlphaProperty.Type(Handle);

    /// <summary><c>RE::NiAlphaProperty::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.NiAlphaProperty.OperatorDeleteOverloadf1c1dcea98f42a60(ptr);

    /// <summary><c>RE::NiAlphaProperty::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload83665e1ecfa0298d(nint ptr, ulong arg1) =>
        Bindings.NiAlphaProperty.OperatorDeleteOverload94d6d188358d94df(ptr, arg1);

    /// <summary><c>RE::NiAlphaProperty::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload1626607ff54b3e97(nint ptr, ulong arg1) =>
        Bindings.NiAlphaProperty.OperatorDeleteOverload136f13cce32f2c09(ptr, arg1);

    /// <summary><c>RE::NiAlphaProperty::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiAlphaProperty.OperatorDeleteOverload922adcac00bb59a6(ptr, arg1, arg2);

    /// <summary><c>RE::NiAlphaProperty::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.NiAlphaProperty.OperatorDeleteOverloaddccd491bbb99b85a(arg0, arg1);

    /// <summary><c>RE::NiAlphaProperty::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.NiAlphaProperty.OperatorDeleteArrayOverloadabe7b96fbecd05e0(ptr);

    /// <summary><c>RE::NiAlphaProperty::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload905f80fbb207680d(nint ptr, ulong arg1) =>
        Bindings.NiAlphaProperty.OperatorDeleteArrayOverload247981dea3891c5f(ptr, arg1);

    /// <summary><c>RE::NiAlphaProperty::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload38179770413fc117(nint ptr, ulong arg1) =>
        Bindings.NiAlphaProperty.OperatorDeleteArrayOverload8603d121989e5f89(ptr, arg1);

    /// <summary><c>RE::NiAlphaProperty::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiAlphaProperty.OperatorDeleteArrayOverload9a6e63ffcf18f926(ptr, arg1, arg2);

    /// <summary><c>RE::NiAlphaProperty::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.NiAlphaProperty.OperatorDeleteArrayOverload742aca3f6aac7eda(arg0, arg1);

    /// <summary><c>RE::NiAlphaProperty::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.NiAlphaProperty.OperatorNewOverload4f47359d8e53f13e(count);

    /// <summary><c>RE::NiAlphaProperty::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.NiAlphaProperty.OperatorNewOverload9201932b89b8798d(count, alignment);

    /// <summary><c>RE::NiAlphaProperty::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiAlphaProperty.OperatorNewOverloadc16b88d302dc6169(arg0, arg1, ptr);

    /// <summary><c>RE::NiAlphaProperty::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.NiAlphaProperty.OperatorNewOverload6761ef69afee1c30(arg0, ptr);

    /// <summary><c>RE::NiAlphaProperty::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.NiAlphaProperty.OperatorNewArrayOverload58920abc1441405a(count);

    /// <summary><c>RE::NiAlphaProperty::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.NiAlphaProperty.OperatorNewArrayOverload2aa470c557307601(count, alignment);

    /// <summary><c>RE::NiAlphaProperty::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArrayOverload3c825b4a8444215(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiAlphaProperty.OperatorNewArrayOverload2c05cea36e8d28b5(arg0, arg1, ptr);

    /// <summary><c>RE::NiAlphaProperty::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.NiAlphaProperty.OperatorNewArrayOverload67b141d3fc655e44(arg0, ptr);
}
