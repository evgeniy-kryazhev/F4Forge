namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ExamineConfirmMenu::ICallback</c>.</summary>
public sealed class ExamineConfirmMenuICallback : CommonLibObject
{
    internal ExamineConfirmMenuICallback(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExamineConfirmMenuICallback? FromHandle(nint address) => address == 0 ? null : new ExamineConfirmMenuICallback(address);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::ICallback(RE::ExamineMenu*)</c></summary>
    public static OwnedValue<ExamineConfirmMenuICallback> Create(ExamineMenu? thisMenu)
    {
        var result = Bindings.ExamineConfirmMenuICallback.Create(thisMenu?.Handle ?? 0);
        return OwnedValue<ExamineConfirmMenuICallback>.Create(result, static address => new ExamineConfirmMenuICallback(address));
    }

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::OnAccept()</c></summary>
    public void OnAccept() =>
        Bindings.ExamineConfirmMenuICallback.OnAccept(Handle);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.ExamineConfirmMenuICallback.OperatorDeleteOverloada20e95dcb14ae9da(ptr);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadc13f26667b367b81(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuICallback.OperatorDeleteOverloadc13f26667b367b81(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload19dc357047936c1b(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuICallback.OperatorDeleteOverload19dc357047936c1b(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExamineConfirmMenuICallback.OperatorDeleteOverloadaffe984ccb8d48b8(ptr, arg1, arg2);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ExamineConfirmMenuICallback.OperatorDeleteOverloadfca110f344b193ea(arg0, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ExamineConfirmMenuICallback.OperatorDeleteArrayOverloadad19e13b43a00072(ptr);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloada4906cb21aa02c9(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuICallback.OperatorDeleteArrayOverloada4906cb21aa02c9(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuICallback.OperatorDeleteArrayOverload860999adf3aeae53(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadd9cf8dcb4fd6060(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExamineConfirmMenuICallback.OperatorDeleteArrayOverloadd9cf8dcb4fd6060(ptr, arg1, arg2);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ExamineConfirmMenuICallback.OperatorDeleteArrayOverload8b427059dd8d78e2(arg0, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ExamineConfirmMenuICallback.OperatorNewOverloadb38ff10e9419b892(count);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ExamineConfirmMenuICallback.OperatorNewOverloada2c4ca79610b22e9(count, alignment);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExamineConfirmMenuICallback.OperatorNewOverloadefdfdb2ea423607d(arg0, arg1, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ExamineConfirmMenuICallback.OperatorNewOverload520dcd883e8dcc82(arg0, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ExamineConfirmMenuICallback.OperatorNewArrayOverload4ab18b4c221b04f6(count);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ExamineConfirmMenuICallback.OperatorNewArrayOverload53dbaceea8ba5eb5(count, alignment);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExamineConfirmMenuICallback.OperatorNewArrayOverloadcc0b93cde12df299(arg0, arg1, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::ICallback::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ExamineConfirmMenuICallback.OperatorNewArrayOverload1fa3014b27e4c506(arg0, ptr);
}
