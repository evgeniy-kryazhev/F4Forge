namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ModConfirmCallback</c>.</summary>
public sealed class ModConfirmCallback : CommonLibObject
{
    internal ModConfirmCallback(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ModConfirmCallback? FromHandle(nint address) => address == 0 ? null : new ModConfirmCallback(address);

    /// <summary><c>RE::ModConfirmCallback::ModConfirmCallback(RE::ExamineMenu*)</c></summary>
    public static OwnedValue<ModConfirmCallback> Create(ExamineMenu? thisMenu)
    {
        var result = Bindings.ModConfirmCallback.Create(thisMenu?.Handle ?? 0);
        return OwnedValue<ModConfirmCallback>.Create(result, static address => new ModConfirmCallback(address));
    }

    /// <summary><c>RE::ModConfirmCallback::OnAccept()</c></summary>
    public void OnAccept() =>
        Bindings.ModConfirmCallback.OnAccept(Handle);

    /// <summary><c>RE::ModConfirmCallback::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.ModConfirmCallback.OperatorDeleteOverload7f1073ac32065c89(ptr);

    /// <summary><c>RE::ModConfirmCallback::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload673bdf0ffab7c1de(nint ptr, ulong arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteOverloaddefa52519530be26(ptr, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloada531ff798bae642c(nint ptr, ulong arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteOverload1f5264f3e5345b24(ptr, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ModConfirmCallback.OperatorDeleteOverloadfbbfd4cc66f38ebb(ptr, arg1, arg2);

    /// <summary><c>RE::ModConfirmCallback::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteOverload318d41cd8cdc654d(arg0, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ModConfirmCallback.OperatorDeleteArrayOverload67f0b5111de6e191(ptr);

    /// <summary><c>RE::ModConfirmCallback::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadf6737d27148b25a6(nint ptr, ulong arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteArrayOverload84a4391779b6cbe(ptr, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloade41d8fc743756ea4(nint ptr, ulong arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteArrayOverload5473098050f9440c(ptr, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ModConfirmCallback.OperatorDeleteArrayOverload7c32a52996b0b013(ptr, arg1, arg2);

    /// <summary><c>RE::ModConfirmCallback::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteArrayOverloadcb6ba560f072e1c5(arg0, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ModConfirmCallback.OperatorNewOverload8da4528ccbaeb12f(count);

    /// <summary><c>RE::ModConfirmCallback::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ModConfirmCallback.OperatorNewOverload379d8cb9c8df0624(count, alignment);

    /// <summary><c>RE::ModConfirmCallback::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ModConfirmCallback.OperatorNewOverloadabd6e8d6387d5406(arg0, arg1, ptr);

    /// <summary><c>RE::ModConfirmCallback::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ModConfirmCallback.OperatorNewOverload476e63e72068cd8b(arg0, ptr);

    /// <summary><c>RE::ModConfirmCallback::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ModConfirmCallback.OperatorNewArrayOverload4aa78d02a6aeed6f(count);

    /// <summary><c>RE::ModConfirmCallback::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ModConfirmCallback.OperatorNewArrayOverload913e71c4178db264(count, alignment);

    /// <summary><c>RE::ModConfirmCallback::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ModConfirmCallback.OperatorNewArrayOverload2d75d347da8142c6(arg0, arg1, ptr);

    /// <summary><c>RE::ModConfirmCallback::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ModConfirmCallback.OperatorNewArrayOverload84ffe311e979e04b(arg0, ptr);
}
