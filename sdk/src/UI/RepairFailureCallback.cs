namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::RepairFailureCallback</c>.</summary>
public sealed class RepairFailureCallback : CommonLibObject
{
    internal RepairFailureCallback(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static RepairFailureCallback? FromHandle(nint address) => address == 0 ? null : new RepairFailureCallback(address);

    /// <summary><c>RE::RepairFailureCallback::OnAccept()</c></summary>
    public void OnAccept() =>
        Bindings.RepairFailureCallback.OnAccept(Handle);

    /// <summary><c>RE::RepairFailureCallback::RepairFailureCallback(RE::ExamineMenu*)</c></summary>
    public static OwnedValue<RepairFailureCallback> Create(ExamineMenu? thisMenu)
    {
        var result = Bindings.RepairFailureCallback.Create(thisMenu?.Handle ?? 0);
        return OwnedValue<RepairFailureCallback>.Create(result, static address => new RepairFailureCallback(address));
    }

    /// <summary><c>RE::RepairFailureCallback::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.RepairFailureCallback.OperatorDeleteOverload916b020b2d928f62(ptr);

    /// <summary><c>RE::RepairFailureCallback::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload233e1bb02c7d9f39(nint ptr, ulong arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteOverload233e1bb02c7d9f39(ptr, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload63520affc78809c3(nint ptr, ulong arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteOverload63520affc78809c3(ptr, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadd24e7a6455b0190(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.RepairFailureCallback.OperatorDeleteOverloadd24e7a6455b0190(ptr, arg1, arg2);

    /// <summary><c>RE::RepairFailureCallback::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteOverloadb07a991dcb5f0032(arg0, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.RepairFailureCallback.OperatorDeleteArrayOverload651de987ae9bc93a(ptr);

    /// <summary><c>RE::RepairFailureCallback::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload7e0368b6806a7be1(nint ptr, ulong arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteArrayOverload7e0368b6806a7be1(ptr, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloade7bb8211f57c8a7b(nint ptr, ulong arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteArrayOverloade7bb8211f57c8a7b(ptr, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.RepairFailureCallback.OperatorDeleteArrayOverloadfc63ba80c8766d98(ptr, arg1, arg2);

    /// <summary><c>RE::RepairFailureCallback::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteArrayOverload9662afbeefbf57ca(arg0, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator new(unsigned long long)</c></summary>
    public static nint OperatorNewOverload65c3f3225704eca(ulong count) =>
        Bindings.RepairFailureCallback.OperatorNewOverload65c3f3225704eca(count);

    /// <summary><c>RE::RepairFailureCallback::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.RepairFailureCallback.OperatorNewOverload198427e3ec7ef9b1(count, alignment);

    /// <summary><c>RE::RepairFailureCallback::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.RepairFailureCallback.OperatorNewOverloadc52d313b4307cae5(arg0, arg1, ptr);

    /// <summary><c>RE::RepairFailureCallback::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.RepairFailureCallback.OperatorNewOverloade1045badc079fe7a(arg0, ptr);

    /// <summary><c>RE::RepairFailureCallback::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.RepairFailureCallback.OperatorNewArrayOverloadce7f5397b4b9b2ee(count);

    /// <summary><c>RE::RepairFailureCallback::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.RepairFailureCallback.OperatorNewArrayOverload5a11ba720800523d(count, alignment);

    /// <summary><c>RE::RepairFailureCallback::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.RepairFailureCallback.OperatorNewArrayOverload858d464d82697961(arg0, arg1, ptr);

    /// <summary><c>RE::RepairFailureCallback::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArrayOverload5acbabaa002c37e(ulong arg0, nint ptr) =>
        Bindings.RepairFailureCallback.OperatorNewArrayOverload5acbabaa002c37e(arg0, ptr);
}
