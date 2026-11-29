namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::NiObjectNET</c>.</summary>
public sealed class NiObjectNET : CommonLibObject
{
    internal NiObjectNET(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiObjectNET? FromHandle(nint address) => address == 0 ? null : new NiObjectNET(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiObjectNET::AddExtraData(RE::NiExtraData*)</c></summary>
    public bool AddExtraDataOverload6188f7cbbda9b95(NiExtraData? extra) =>
        Bindings.NiObjectNET.AddExtraDataOverload6188f7cbbda9b95(Handle, extra?.Handle ?? 0);

    /// <summary><c>RE::NiObjectNET::AddExtraData(const RE::detail::BSFixedString&lt;char, false&gt; &amp;, RE::NiExtraData*)</c></summary>
    public bool AddExtraDataOverload2f7450fe0d207f3(DetailBSFixedStringOfCharAndFalse key, NiExtraData? extra)
    {
        ArgumentNullException.ThrowIfNull(key);

        return Bindings.NiObjectNET.AddExtraDataOverload2f7450fe0d207f3(Handle, key.Handle, extra?.Handle ?? 0);
    }

    /// <summary><c>RE::NiObjectNET::GetExtraData(const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public NiExtraData? GetExtraData(DetailBSFixedStringOfCharAndFalse key)
    {
        ArgumentNullException.ThrowIfNull(key);

        var result = Bindings.NiObjectNET.GetExtraData(Handle, key.Handle);
        return ShareLifetime(NiExtraData.FromHandle(result));
    }

    /// <summary><c>RE::NiObjectNET::GetExtraDataSize() const</c></summary>
    public ushort GetExtraDataSize() =>
        Bindings.NiObjectNET.GetExtraDataSize(Handle);

    /// <summary><c>RE::NiObjectNET::GetName() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse GetName()
    {
        var result = Bindings.NiObjectNET.GetName(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::NiObjectNET::HasExtraData(const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public bool HasExtraData(DetailBSFixedStringOfCharAndFalse key)
    {
        ArgumentNullException.ThrowIfNull(key);

        return Bindings.NiObjectNET.HasExtraData(Handle, key.Handle);
    }

    /// <summary><c>RE::NiObjectNET::InsertExtraData(RE::NiExtraData*)</c></summary>
    public bool InsertExtraData(NiExtraData? extra) =>
        Bindings.NiObjectNET.InsertExtraData(Handle, extra?.Handle ?? 0);

    /// <summary><c>RE::NiObjectNET::RemoveExtraData(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool RemoveExtraData(DetailBSFixedStringOfCharAndFalse key)
    {
        ArgumentNullException.ThrowIfNull(key);

        return Bindings.NiObjectNET.RemoveExtraData(Handle, key.Handle);
    }

    /// <summary><c>RE::NiObjectNET::operator delete(void *)</c></summary>
    public static void OperatorDeleteOverload31f1f39c0344ed3(nint ptr) =>
        Bindings.NiObjectNET.OperatorDeleteOverload31f1f39c0344ed3(ptr);

    /// <summary><c>RE::NiObjectNET::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload8fe2c01362eb4e0(nint ptr, ulong arg1) =>
        Bindings.NiObjectNET.OperatorDeleteOverload8fe2c01362eb4e0(ptr, arg1);

    /// <summary><c>RE::NiObjectNET::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1) =>
        Bindings.NiObjectNET.OperatorDeleteOverloadd15e423ef3b4b3fe(ptr, arg1);

    /// <summary><c>RE::NiObjectNET::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiObjectNET.OperatorDeleteOverloadb87e96067444cf4d(ptr, arg1, arg2);

    /// <summary><c>RE::NiObjectNET::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.NiObjectNET.OperatorDeleteOverloadd012be53b8cfcce3(arg0, arg1);

    /// <summary><c>RE::NiObjectNET::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.NiObjectNET.OperatorDeleteArrayOverload76246d001703b667(ptr);

    /// <summary><c>RE::NiObjectNET::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloada1e1b97b0c41ddcc(nint ptr, ulong arg1) =>
        Bindings.NiObjectNET.OperatorDeleteArrayOverloada1e1b97b0c41ddcc(ptr, arg1);

    /// <summary><c>RE::NiObjectNET::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadeb8b32df0349308a(nint ptr, ulong arg1) =>
        Bindings.NiObjectNET.OperatorDeleteArrayOverloadeb8b32df0349308a(ptr, arg1);

    /// <summary><c>RE::NiObjectNET::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiObjectNET.OperatorDeleteArrayOverload4617ae36f1fc8671(ptr, arg1, arg2);

    /// <summary><c>RE::NiObjectNET::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.NiObjectNET.OperatorDeleteArrayOverload1ce13795864b55c7(arg0, arg1);

    /// <summary><c>RE::NiObjectNET::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.NiObjectNET.OperatorNewOverload62bad5558bb2c3f9(count);

    /// <summary><c>RE::NiObjectNET::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.NiObjectNET.OperatorNewOverload49a58a1883b3af56(count, alignment);

    /// <summary><c>RE::NiObjectNET::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiObjectNET.OperatorNewOverloadac711db176ad0de6(arg0, arg1, ptr);

    /// <summary><c>RE::NiObjectNET::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.NiObjectNET.OperatorNewOverloadb05261b2e2ac26ad(arg0, ptr);

    /// <summary><c>RE::NiObjectNET::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.NiObjectNET.OperatorNewArrayOverloadc96ebeb3a9980bed(count);

    /// <summary><c>RE::NiObjectNET::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.NiObjectNET.OperatorNewArrayOverload7ed4370b972d70a2(count, alignment);

    /// <summary><c>RE::NiObjectNET::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiObjectNET.OperatorNewArrayOverload112154609d928d72(arg0, arg1, ptr);

    /// <summary><c>RE::NiObjectNET::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.NiObjectNET.OperatorNewArrayOverloadae925ae2ab52f1f1(arg0, ptr);
}
