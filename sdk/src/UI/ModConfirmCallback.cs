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
        Bindings.ModConfirmCallback.OperatorDeleteOverload98b59798cfc20631(ptr);

    /// <summary><c>RE::ModConfirmCallback::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload673bdf0ffab7c1de(nint ptr, ulong arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteOverload673bdf0ffab7c1de(ptr, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloada531ff798bae642c(nint ptr, ulong arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteOverloada531ff798bae642c(ptr, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ModConfirmCallback.OperatorDeleteOverloadc91314b306f0ed33(ptr, arg1, arg2);

    /// <summary><c>RE::ModConfirmCallback::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteOverload20aa9bd39bc96765(arg0, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ModConfirmCallback.OperatorDeleteArrayOverloadb807de15ec0b1809(ptr);

    /// <summary><c>RE::ModConfirmCallback::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadf6737d27148b25a6(nint ptr, ulong arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteArrayOverloadf6737d27148b25a6(ptr, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloade41d8fc743756ea4(nint ptr, ulong arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteArrayOverloade41d8fc743756ea4(ptr, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ModConfirmCallback.OperatorDeleteArrayOverloadc2ee3c63fcc60e3b(ptr, arg1, arg2);

    /// <summary><c>RE::ModConfirmCallback::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ModConfirmCallback.OperatorDeleteArrayOverloadecbd66eadd143b9d(arg0, arg1);

    /// <summary><c>RE::ModConfirmCallback::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ModConfirmCallback.OperatorNewOverload8da4528ccbaeb12f(count);

    /// <summary><c>RE::ModConfirmCallback::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ModConfirmCallback.OperatorNewOverload379d8cb9c8df0624(count, alignment);

    /// <summary><c>RE::ModConfirmCallback::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ModConfirmCallback.OperatorNewOverload4792d101df8e3200(arg0, arg1, ptr);

    /// <summary><c>RE::ModConfirmCallback::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ModConfirmCallback.OperatorNewOverload209921bc43a74e8f(arg0, ptr);

    /// <summary><c>RE::ModConfirmCallback::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ModConfirmCallback.OperatorNewArrayOverload4aa78d02a6aeed6f(count);

    /// <summary><c>RE::ModConfirmCallback::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ModConfirmCallback.OperatorNewArrayOverload913e71c4178db264(count, alignment);

    /// <summary><c>RE::ModConfirmCallback::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ModConfirmCallback.OperatorNewArrayOverload8c89f0182c3ce240(arg0, arg1, ptr);

    /// <summary><c>RE::ModConfirmCallback::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ModConfirmCallback.OperatorNewArrayOverloadcfe6f76febaa2acf(arg0, ptr);
}
