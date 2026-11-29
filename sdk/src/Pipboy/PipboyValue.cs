namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PipboyValue</c>.</summary>
public sealed class PipboyValue : CommonLibObject
{
    internal PipboyValue(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyValue? FromHandle(nint address) => address == 0 ? null : new PipboyValue(address);

    /// <summary><c>RE::PipboyValue::CleanDirtyToGame()</c></summary>
    public void CleanDirtyToGame() =>
        Bindings.PipboyValue.CleanDirtyToGame(Handle);

    /// <summary><c>RE::PipboyValue::GetType()</c></summary>
    public byte GetNativeType() =>
        Bindings.PipboyValue.GetType(Handle);

    /// <summary><c>RE::PipboyValue::Serialize(Json::Value *)</c></summary>
    public void Serialize(nint json) =>
        Bindings.PipboyValue.Serialize(Handle, json);

    /// <summary><c>RE::PipboyValue::SerializeChanges(RE::BSBinarySerializer&amp;, bool)</c></summary>
    public void SerializeChanges(nint serializer, bool fullSerialize) =>
        Bindings.PipboyValue.SerializeChanges(Handle, serializer, fullSerialize);

    /// <summary><c>RE::PipboyValue::ctor(RE::PipboyValue*)</c></summary>
    public void Ctor(PipboyValue? parent) =>
        Bindings.PipboyValue.Ctor(Handle, parent?.Handle ?? 0);

    /// <summary><c>RE::PipboyValue::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.PipboyValue.OperatorDeleteOverloade3d3d8dc67f1f53e(ptr);

    /// <summary><c>RE::PipboyValue::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload8926ae87739c1d8d(nint ptr, ulong arg1) =>
        Bindings.PipboyValue.OperatorDeleteOverload8926ae87739c1d8d(ptr, arg1);

    /// <summary><c>RE::PipboyValue::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload694952a28a015297(nint ptr, ulong arg1) =>
        Bindings.PipboyValue.OperatorDeleteOverload694952a28a015297(ptr, arg1);

    /// <summary><c>RE::PipboyValue::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.PipboyValue.OperatorDeleteOverload2fe2aa401e5bd53c(ptr, arg1, arg2);

    /// <summary><c>RE::PipboyValue::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.PipboyValue.OperatorDeleteOverloaddaa41445858d53ee(arg0, arg1);

    /// <summary><c>RE::PipboyValue::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.PipboyValue.OperatorDeleteArrayOverload73de9feab4740fbe(ptr);

    /// <summary><c>RE::PipboyValue::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloade382731e46bd7c0d(nint ptr, ulong arg1) =>
        Bindings.PipboyValue.OperatorDeleteArrayOverloade382731e46bd7c0d(ptr, arg1);

    /// <summary><c>RE::PipboyValue::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload31a23243ae24f517(nint ptr, ulong arg1) =>
        Bindings.PipboyValue.OperatorDeleteArrayOverload31a23243ae24f517(ptr, arg1);

    /// <summary><c>RE::PipboyValue::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.PipboyValue.OperatorDeleteArrayOverloadc7d65c496e65fbbc(ptr, arg1, arg2);

    /// <summary><c>RE::PipboyValue::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.PipboyValue.OperatorDeleteArrayOverloada314d03abb7bbe6e(arg0, arg1);

    /// <summary><c>RE::PipboyValue::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.PipboyValue.OperatorNewOverload98486ffadab6ad3e(count);

    /// <summary><c>RE::PipboyValue::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.PipboyValue.OperatorNewOverloadecd80b2499e3958d(count, alignment);

    /// <summary><c>RE::PipboyValue::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewOverloadc42e1ac5b135791(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.PipboyValue.OperatorNewOverloadc42e1ac5b135791(arg0, arg1, ptr);

    /// <summary><c>RE::PipboyValue::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.PipboyValue.OperatorNewOverloadbb35a936f6190bee(arg0, ptr);

    /// <summary><c>RE::PipboyValue::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.PipboyValue.OperatorNewArrayOverload2027b72e54c55c5a(count);

    /// <summary><c>RE::PipboyValue::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.PipboyValue.OperatorNewArrayOverload5479a1555febf201(count, alignment);

    /// <summary><c>RE::PipboyValue::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.PipboyValue.OperatorNewArrayOverload2317e0acbe473e15(arg0, arg1, ptr);

    /// <summary><c>RE::PipboyValue::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.PipboyValue.OperatorNewArrayOverload8c69e404a213566a(arg0, ptr);
}
