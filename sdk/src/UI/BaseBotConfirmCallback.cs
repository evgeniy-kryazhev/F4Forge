namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BaseBotConfirmCallback</c>.</summary>
public sealed class BaseBotConfirmCallback : CommonLibObject
{
    internal BaseBotConfirmCallback(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BaseBotConfirmCallback? FromHandle(nint address) => address == 0 ? null : new BaseBotConfirmCallback(address);

    /// <summary><c>RE::BaseBotConfirmCallback::BaseBotConfirmCallback(RE::ExamineMenu*)</c></summary>
    public static OwnedValue<BaseBotConfirmCallback> Create(ExamineMenu? thisMenu)
    {
        var result = Bindings.BaseBotConfirmCallback.Create(thisMenu?.Handle ?? 0);
        return OwnedValue<BaseBotConfirmCallback>.Create(result, static address => new BaseBotConfirmCallback(address));
    }

    /// <summary><c>RE::BaseBotConfirmCallback::OnAccept()</c></summary>
    public void OnAccept() =>
        Bindings.BaseBotConfirmCallback.OnAccept(Handle);

    /// <summary><c>RE::BaseBotConfirmCallback::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BaseBotConfirmCallback.OperatorDeleteOverloadf02b66899622a323(ptr);

    /// <summary><c>RE::BaseBotConfirmCallback::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloada777bff287142c70(nint ptr, ulong arg1) =>
        Bindings.BaseBotConfirmCallback.OperatorDeleteOverloada777bff287142c70(ptr, arg1);

    /// <summary><c>RE::BaseBotConfirmCallback::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloadc93535f0abbe2b4e(nint ptr, ulong arg1) =>
        Bindings.BaseBotConfirmCallback.OperatorDeleteOverloadc93535f0abbe2b4e(ptr, arg1);

    /// <summary><c>RE::BaseBotConfirmCallback::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BaseBotConfirmCallback.OperatorDeleteOverload473b04302c9fd79d(ptr, arg1, arg2);

    /// <summary><c>RE::BaseBotConfirmCallback::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BaseBotConfirmCallback.OperatorDeleteOverloadbac4f331ac62a213(arg0, arg1);

    /// <summary><c>RE::BaseBotConfirmCallback::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BaseBotConfirmCallback.OperatorDeleteArrayOverloadd9c95bfc988bc5b7(ptr);

    /// <summary><c>RE::BaseBotConfirmCallback::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload4db99692312e6dc(nint ptr, ulong arg1) =>
        Bindings.BaseBotConfirmCallback.OperatorDeleteArrayOverload4db99692312e6dc(ptr, arg1);

    /// <summary><c>RE::BaseBotConfirmCallback::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1) =>
        Bindings.BaseBotConfirmCallback.OperatorDeleteArrayOverloadd62980988fbcfeda(ptr, arg1);

    /// <summary><c>RE::BaseBotConfirmCallback::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BaseBotConfirmCallback.OperatorDeleteArrayOverload9de2d68530ea1881(ptr, arg1, arg2);

    /// <summary><c>RE::BaseBotConfirmCallback::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BaseBotConfirmCallback.OperatorDeleteArrayOverload1ef8291cb766c837(arg0, arg1);

    /// <summary><c>RE::BaseBotConfirmCallback::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BaseBotConfirmCallback.OperatorNewOverload3ca69f0c98318849(count);

    /// <summary><c>RE::BaseBotConfirmCallback::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BaseBotConfirmCallback.OperatorNewOverload244aec4098b21ce6(count, alignment);

    /// <summary><c>RE::BaseBotConfirmCallback::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BaseBotConfirmCallback.OperatorNewOverload24fa666ae13f4296(arg0, arg1, ptr);

    /// <summary><c>RE::BaseBotConfirmCallback::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BaseBotConfirmCallback.OperatorNewOverload71eec41b29d4fedd(arg0, ptr);

    /// <summary><c>RE::BaseBotConfirmCallback::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BaseBotConfirmCallback.OperatorNewArrayOverloadb7b135f3fc20893d(count);

    /// <summary><c>RE::BaseBotConfirmCallback::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArrayOverloadb7db440ca18dc72(ulong count, ulong alignment) =>
        Bindings.BaseBotConfirmCallback.OperatorNewArrayOverloadb7db440ca18dc72(count, alignment);

    /// <summary><c>RE::BaseBotConfirmCallback::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BaseBotConfirmCallback.OperatorNewArrayOverload4fcd3c5c86b9d4e2(arg0, arg1, ptr);

    /// <summary><c>RE::BaseBotConfirmCallback::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BaseBotConfirmCallback.OperatorNewArrayOverload688eddd8a3769061(arg0, ptr);
}
