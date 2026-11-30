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
        Bindings.PipboyValue.OperatorDeleteOverload58f9589ed0810660(ptr);

    /// <summary><c>RE::PipboyValue::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload8926ae87739c1d8d(nint ptr, ulong arg1) =>
        Bindings.PipboyValue.OperatorDeleteOverload829117291c9fd0df(ptr, arg1);

    /// <summary><c>RE::PipboyValue::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload694952a28a015297(nint ptr, ulong arg1) =>
        Bindings.PipboyValue.OperatorDeleteOverloadd52bb59b884ec809(ptr, arg1);

    /// <summary><c>RE::PipboyValue::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.PipboyValue.OperatorDeleteOverloadb17a97a416be55a6(ptr, arg1, arg2);

    /// <summary><c>RE::PipboyValue::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.PipboyValue.OperatorDeleteOverloadbf7de48e2191ec5a(arg0, arg1);

    /// <summary><c>RE::PipboyValue::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.PipboyValue.OperatorDeleteArrayOverload118bc5a8437041e0(ptr);

    /// <summary><c>RE::PipboyValue::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloade382731e46bd7c0d(nint ptr, ulong arg1) =>
        Bindings.PipboyValue.OperatorDeleteArrayOverloade63623ad48a8b85f(ptr, arg1);

    /// <summary><c>RE::PipboyValue::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload31a23243ae24f517(nint ptr, ulong arg1) =>
        Bindings.PipboyValue.OperatorDeleteArrayOverload807941e44a025b89(ptr, arg1);

    /// <summary><c>RE::PipboyValue::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.PipboyValue.OperatorDeleteArrayOverloadeb557d45f3075526(ptr, arg1, arg2);

    /// <summary><c>RE::PipboyValue::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.PipboyValue.OperatorDeleteArrayOverload13e6ebed3d88d2da(arg0, arg1);

    /// <summary><c>RE::PipboyValue::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.PipboyValue.OperatorNewOverload98486ffadab6ad3e(count);

    /// <summary><c>RE::PipboyValue::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.PipboyValue.OperatorNewOverloadecd80b2499e3958d(count, alignment);

    /// <summary><c>RE::PipboyValue::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewOverloadc42e1ac5b135791(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.PipboyValue.OperatorNewOverload7b65898b48b55569(arg0, arg1, ptr);

    /// <summary><c>RE::PipboyValue::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.PipboyValue.OperatorNewOverload52edf0bffa9cf030(arg0, ptr);

    /// <summary><c>RE::PipboyValue::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.PipboyValue.OperatorNewArrayOverload2027b72e54c55c5a(count);

    /// <summary><c>RE::PipboyValue::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.PipboyValue.OperatorNewArrayOverload5479a1555febf201(count, alignment);

    /// <summary><c>RE::PipboyValue::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.PipboyValue.OperatorNewArrayOverloadf25bddc7e6a83cb5(arg0, arg1, ptr);

    /// <summary><c>RE::PipboyValue::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.PipboyValue.OperatorNewArrayOverload6d71923ca0615244(arg0, ptr);
}
