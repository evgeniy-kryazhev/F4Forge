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

        return Bindings.NiObjectNET.AddExtraDataOverload53d75e83fb604dad(Handle, key.Handle, extra?.Handle ?? 0);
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
        Bindings.NiObjectNET.OperatorDeleteOverloadbd223278c6d60657(ptr);

    /// <summary><c>RE::NiObjectNET::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload8fe2c01362eb4e0(nint ptr, ulong arg1) =>
        Bindings.NiObjectNET.OperatorDeleteOverload53070dce23fce5fc(ptr, arg1);

    /// <summary><c>RE::NiObjectNET::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1) =>
        Bindings.NiObjectNET.OperatorDeleteOverload885201a8a8a546fa(ptr, arg1);

    /// <summary><c>RE::NiObjectNET::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiObjectNET.OperatorDeleteOverload3a92e2b78c6df3a1(ptr, arg1, arg2);

    /// <summary><c>RE::NiObjectNET::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.NiObjectNET.OperatorDeleteOverload369d081b31bef183(arg0, arg1);

    /// <summary><c>RE::NiObjectNET::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.NiObjectNET.OperatorDeleteArrayOverload827497b2e7fdd333(ptr);

    /// <summary><c>RE::NiObjectNET::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloada1e1b97b0c41ddcc(nint ptr, ulong arg1) =>
        Bindings.NiObjectNET.OperatorDeleteArrayOverload4bc6b8d104fff8c0(ptr, arg1);

    /// <summary><c>RE::NiObjectNET::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadeb8b32df0349308a(nint ptr, ulong arg1) =>
        Bindings.NiObjectNET.OperatorDeleteArrayOverload8c348dc097c6be5e(ptr, arg1);

    /// <summary><c>RE::NiObjectNET::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiObjectNET.OperatorDeleteArrayOverload63f28052681c0dad(ptr, arg1, arg2);

    /// <summary><c>RE::NiObjectNET::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.NiObjectNET.OperatorDeleteArrayOverload7dce41b6ac5cc8e7(arg0, arg1);

    /// <summary><c>RE::NiObjectNET::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.NiObjectNET.OperatorNewOverload62bad5558bb2c3f9(count);

    /// <summary><c>RE::NiObjectNET::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.NiObjectNET.OperatorNewOverload49a58a1883b3af56(count, alignment);

    /// <summary><c>RE::NiObjectNET::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiObjectNET.OperatorNewOverload2b577b4c535d6cf8(arg0, arg1, ptr);

    /// <summary><c>RE::NiObjectNET::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.NiObjectNET.OperatorNewOverload892c2e8988659ffd(arg0, ptr);

    /// <summary><c>RE::NiObjectNET::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.NiObjectNET.OperatorNewArrayOverloadc96ebeb3a9980bed(count);

    /// <summary><c>RE::NiObjectNET::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.NiObjectNET.OperatorNewArrayOverload7ed4370b972d70a2(count, alignment);

    /// <summary><c>RE::NiObjectNET::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiObjectNET.OperatorNewArrayOverloadb79e0e64db66313c(arg0, arg1, ptr);

    /// <summary><c>RE::NiObjectNET::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.NiObjectNET.OperatorNewArrayOverload2e49719ed45e61c9(arg0, ptr);
}
