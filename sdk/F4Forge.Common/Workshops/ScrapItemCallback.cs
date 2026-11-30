namespace F4Forge.Workshops;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.UI;

/// <summary>Typed view of <c>RE::ScrapItemCallback</c>.</summary>
public sealed class ScrapItemCallback : CommonLibObject
{
    internal ScrapItemCallback(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ScrapItemCallback? FromHandle(nint address) => address == 0 ? null : new ScrapItemCallback(address);

    /// <summary><c>RE::ScrapItemCallback::OnAccept()</c></summary>
    public void OnAccept() =>
        Bindings.ScrapItemCallback.OnAccept(Handle);

    /// <summary><c>RE::ScrapItemCallback::ScrapItemCallback(RE::ExamineMenu*, unsigned int)</c></summary>
    public static OwnedValue<ScrapItemCallback> Create(ExamineMenu? thisMenu, uint itemIndex)
    {
        var result = Bindings.ScrapItemCallback.Create(thisMenu?.Handle ?? 0, itemIndex);
        return OwnedValue<ScrapItemCallback>.Create(result, static address => new ScrapItemCallback(address));
    }

    /// <summary><c>RE::ScrapItemCallback::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.ScrapItemCallback.OperatorDeleteOverloade8b6b7dedcdee5bf(ptr);

    /// <summary><c>RE::ScrapItemCallback::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload9478713a51589408(nint ptr, ulong arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteOverloadad0acff33dd538f4(ptr, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload8cf06da2becbbcd6(nint ptr, ulong arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteOverloadcdf958ed18d6d862(ptr, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ScrapItemCallback.OperatorDeleteOverloadb2dff58ba96c9039(ptr, arg1, arg2);

    /// <summary><c>RE::ScrapItemCallback::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteOverloade938d261e357561b(arg0, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ScrapItemCallback.OperatorDeleteArrayOverload993a5fab6b11047b(ptr);

    /// <summary><c>RE::ScrapItemCallback::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload87d4f47c051bdad4(nint ptr, ulong arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteArrayOverload6fe7655cdbe7798(ptr, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload6a9c110820e56242(nint ptr, ulong arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteArrayOverloada649d8f994650ee6(ptr, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ScrapItemCallback.OperatorDeleteArrayOverloadedf04c2a5e88c325(ptr, arg1, arg2);

    /// <summary><c>RE::ScrapItemCallback::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteArrayOverloade96a6461e916937f(arg0, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator new(unsigned long long)</c></summary>
    public static nint OperatorNewOverload2d1000a788612a1(ulong count) =>
        Bindings.ScrapItemCallback.OperatorNewOverload2d1000a788612a1(count);

    /// <summary><c>RE::ScrapItemCallback::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ScrapItemCallback.OperatorNewOverloadfa45368f52a1e88e(count, alignment);

    /// <summary><c>RE::ScrapItemCallback::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ScrapItemCallback.OperatorNewOverload7dfee404bc949d40(arg0, arg1, ptr);

    /// <summary><c>RE::ScrapItemCallback::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ScrapItemCallback.OperatorNewOverload860ee95044e220d5(arg0, ptr);

    /// <summary><c>RE::ScrapItemCallback::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ScrapItemCallback.OperatorNewArrayOverload7c495ceea37f8eb5(count);

    /// <summary><c>RE::ScrapItemCallback::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ScrapItemCallback.OperatorNewArrayOverload16339717f37e835a(count, alignment);

    /// <summary><c>RE::ScrapItemCallback::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ScrapItemCallback.OperatorNewArrayOverload239a313d6fc3af44(arg0, arg1, ptr);

    /// <summary><c>RE::ScrapItemCallback::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArrayOverload14c44204792299(ulong arg0, nint ptr) =>
        Bindings.ScrapItemCallback.OperatorNewArrayOverload9c40005f7d4b5801(arg0, ptr);
}
