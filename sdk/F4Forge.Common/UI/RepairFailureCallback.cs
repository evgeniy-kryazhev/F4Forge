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
        Bindings.RepairFailureCallback.OperatorDeleteOverloadeaaacf0cf927cf8c(ptr);

    /// <summary><c>RE::RepairFailureCallback::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload233e1bb02c7d9f39(nint ptr, ulong arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteOverloadaffb0fd3be416793(ptr, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload63520affc78809c3(nint ptr, ulong arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteOverload371f0b7de44f309d(ptr, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadd24e7a6455b0190(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.RepairFailureCallback.OperatorDeleteOverload7298ff06c45bad52(ptr, arg1, arg2);

    /// <summary><c>RE::RepairFailureCallback::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteOverload352749a00051b15e(arg0, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.RepairFailureCallback.OperatorDeleteArrayOverloadc0c494c994a31fb4(ptr);

    /// <summary><c>RE::RepairFailureCallback::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload7e0368b6806a7be1(nint ptr, ulong arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteArrayOverload808fc645ee14f5cb(ptr, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloade7bb8211f57c8a7b(nint ptr, ulong arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteArrayOverload48414f039930c665(ptr, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.RepairFailureCallback.OperatorDeleteArrayOverload252a9f3d2e12a9ca(ptr, arg1, arg2);

    /// <summary><c>RE::RepairFailureCallback::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.RepairFailureCallback.OperatorDeleteArrayOverload7f3884cb443da196(arg0, arg1);

    /// <summary><c>RE::RepairFailureCallback::operator new(unsigned long long)</c></summary>
    public static nint OperatorNewOverload65c3f3225704eca(ulong count) =>
        Bindings.RepairFailureCallback.OperatorNewOverload65c3f3225704eca(count);

    /// <summary><c>RE::RepairFailureCallback::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.RepairFailureCallback.OperatorNewOverload198427e3ec7ef9b1(count, alignment);

    /// <summary><c>RE::RepairFailureCallback::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.RepairFailureCallback.OperatorNewOverload3b80517f410087e5(arg0, arg1, ptr);

    /// <summary><c>RE::RepairFailureCallback::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.RepairFailureCallback.OperatorNewOverload5661c0286ae4f574(arg0, ptr);

    /// <summary><c>RE::RepairFailureCallback::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.RepairFailureCallback.OperatorNewArrayOverloadce7f5397b4b9b2ee(count);

    /// <summary><c>RE::RepairFailureCallback::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.RepairFailureCallback.OperatorNewArrayOverload5a11ba720800523d(count, alignment);

    /// <summary><c>RE::RepairFailureCallback::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.RepairFailureCallback.OperatorNewArrayOverload642bda6ffea5a499(arg0, arg1, ptr);

    /// <summary><c>RE::RepairFailureCallback::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArrayOverload5acbabaa002c37e(ulong arg0, nint ptr) =>
        Bindings.RepairFailureCallback.OperatorNewArrayOverload732ba9e97a1f5f20(arg0, ptr);
}
