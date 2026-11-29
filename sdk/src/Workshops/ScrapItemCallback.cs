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
        Bindings.ScrapItemCallback.OperatorDeleteOverloada3f4f3b17fc7f26b(ptr);

    /// <summary><c>RE::ScrapItemCallback::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload9478713a51589408(nint ptr, ulong arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteOverload9478713a51589408(ptr, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload8cf06da2becbbcd6(nint ptr, ulong arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteOverload8cf06da2becbbcd6(ptr, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ScrapItemCallback.OperatorDeleteOverload35b0fc8b78ec4015(ptr, arg1, arg2);

    /// <summary><c>RE::ScrapItemCallback::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteOverload120c265411391c7b(arg0, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ScrapItemCallback.OperatorDeleteArrayOverloadc59360471ec3de1f(ptr);

    /// <summary><c>RE::ScrapItemCallback::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload87d4f47c051bdad4(nint ptr, ulong arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteArrayOverload87d4f47c051bdad4(ptr, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload6a9c110820e56242(nint ptr, ulong arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteArrayOverload6a9c110820e56242(ptr, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ScrapItemCallback.OperatorDeleteArrayOverloadb6d935e8f09e7419(ptr, arg1, arg2);

    /// <summary><c>RE::ScrapItemCallback::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ScrapItemCallback.OperatorDeleteArrayOverload5cdb506aaa555a1f(arg0, arg1);

    /// <summary><c>RE::ScrapItemCallback::operator new(unsigned long long)</c></summary>
    public static nint OperatorNewOverload2d1000a788612a1(ulong count) =>
        Bindings.ScrapItemCallback.OperatorNewOverload2d1000a788612a1(count);

    /// <summary><c>RE::ScrapItemCallback::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ScrapItemCallback.OperatorNewOverloadfa45368f52a1e88e(count, alignment);

    /// <summary><c>RE::ScrapItemCallback::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ScrapItemCallback.OperatorNewOverloade189d70c8ead551e(arg0, arg1, ptr);

    /// <summary><c>RE::ScrapItemCallback::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ScrapItemCallback.OperatorNewOverload57ebd964dc17e1b5(arg0, ptr);

    /// <summary><c>RE::ScrapItemCallback::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ScrapItemCallback.OperatorNewArrayOverload7c495ceea37f8eb5(count);

    /// <summary><c>RE::ScrapItemCallback::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ScrapItemCallback.OperatorNewArrayOverload16339717f37e835a(count, alignment);

    /// <summary><c>RE::ScrapItemCallback::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ScrapItemCallback.OperatorNewArrayOverload75cd126506375d6a(arg0, arg1, ptr);

    /// <summary><c>RE::ScrapItemCallback::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArrayOverload14c44204792299(ulong arg0, nint ptr) =>
        Bindings.ScrapItemCallback.OperatorNewArrayOverload14c44204792299(arg0, ptr);
}
