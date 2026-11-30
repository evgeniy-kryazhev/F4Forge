namespace F4Forge.Input;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSInputEventUser</c>.</summary>
public sealed class BSInputEventUser : CommonLibObject
{
    internal BSInputEventUser(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSInputEventUser? FromHandle(nint address) => address == 0 ? null : new BSInputEventUser(address);

    /// <summary><c>RE::BSInputEventUser::OnButtonEvent(const RE::ButtonEvent*)</c></summary>
    public void OnButtonEvent(ButtonEvent? arg0) =>
        Bindings.BSInputEventUser.OnButtonEvent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::BSInputEventUser::OnCharacterEvent(const RE::CharacterEvent*)</c></summary>
    public void OnCharacterEvent(nint arg0) =>
        Bindings.BSInputEventUser.OnCharacterEvent(Handle, arg0);

    /// <summary><c>RE::BSInputEventUser::OnCursorMoveEvent(const RE::CursorMoveEvent*)</c></summary>
    public void OnCursorMoveEvent(nint arg0) =>
        Bindings.BSInputEventUser.OnCursorMoveEvent(Handle, arg0);

    /// <summary><c>RE::BSInputEventUser::OnDeviceConnectEvent(const RE::DeviceConnectEvent*)</c></summary>
    public void OnDeviceConnectEvent(nint arg0) =>
        Bindings.BSInputEventUser.OnDeviceConnectEvent(Handle, arg0);

    /// <summary><c>RE::BSInputEventUser::OnKinectEvent(const RE::KinectEvent*)</c></summary>
    public void OnKinectEvent(nint arg0) =>
        Bindings.BSInputEventUser.OnKinectEvent(Handle, arg0);

    /// <summary><c>RE::BSInputEventUser::OnMouseMoveEvent(const RE::MouseMoveEvent*)</c></summary>
    public void OnMouseMoveEvent(nint arg0) =>
        Bindings.BSInputEventUser.OnMouseMoveEvent(Handle, arg0);

    /// <summary><c>RE::BSInputEventUser::OnThumbstickEvent(const RE::ThumbstickEvent*)</c></summary>
    public void OnThumbstickEvent(nint arg0) =>
        Bindings.BSInputEventUser.OnThumbstickEvent(Handle, arg0);

    /// <summary><c>RE::BSInputEventUser::ShouldHandleEvent(const RE::InputEvent*)</c></summary>
    public bool ShouldHandleEvent(InputEvent? arg0) =>
        Bindings.BSInputEventUser.ShouldHandleEvent(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::BSInputEventUser::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BSInputEventUser.OperatorDeleteOverload858d90b5cf8e2152(ptr);

    /// <summary><c>RE::BSInputEventUser::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload5b2647899e57f8db(nint ptr, ulong arg1) =>
        Bindings.BSInputEventUser.OperatorDeleteOverload7f61017319a970a9(ptr, arg1);

    /// <summary><c>RE::BSInputEventUser::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloaded174c364a63a1f5(nint ptr, ulong arg1) =>
        Bindings.BSInputEventUser.OperatorDeleteOverload6939967a8cd9d8b3(ptr, arg1);

    /// <summary><c>RE::BSInputEventUser::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSInputEventUser.OperatorDeleteOverloade01de0849819ba40(ptr, arg1, arg2);

    /// <summary><c>RE::BSInputEventUser::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BSInputEventUser.OperatorDeleteOverloadf9287d2771e80bec(arg0, arg1);

    /// <summary><c>RE::BSInputEventUser::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BSInputEventUser.OperatorDeleteArrayOverloadb2bbc58b52971cb6(ptr);

    /// <summary><c>RE::BSInputEventUser::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload4323acf01512868f(nint ptr, ulong arg1) =>
        Bindings.BSInputEventUser.OperatorDeleteArrayOverload6ecf55bf4fee4e75(ptr, arg1);

    /// <summary><c>RE::BSInputEventUser::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload87e34006d0153279(nint ptr, ulong arg1) =>
        Bindings.BSInputEventUser.OperatorDeleteArrayOverload5e251d53206c7bef(ptr, arg1);

    /// <summary><c>RE::BSInputEventUser::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSInputEventUser.OperatorDeleteArrayOverloadda1dbe54ab55a4e4(ptr, arg1, arg2);

    /// <summary><c>RE::BSInputEventUser::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArrayOverload4eda27be8aef60c(nint arg0, nint arg1) =>
        Bindings.BSInputEventUser.OperatorDeleteArrayOverloadd1850be09fd31b58(arg0, arg1);

    /// <summary><c>RE::BSInputEventUser::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BSInputEventUser.OperatorNewOverload331727c02cdad1cc(count);

    /// <summary><c>RE::BSInputEventUser::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BSInputEventUser.OperatorNewOverload4c9ca7e0cd968cd3(count, alignment);

    /// <summary><c>RE::BSInputEventUser::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewOverloadfe328deba65cae3(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSInputEventUser.OperatorNewOverload13760327f1318587(arg0, arg1, ptr);

    /// <summary><c>RE::BSInputEventUser::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BSInputEventUser.OperatorNewOverload1110620c6abcd11e(arg0, ptr);

    /// <summary><c>RE::BSInputEventUser::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BSInputEventUser.OperatorNewArrayOverload7a8651512acc9d5c(count);

    /// <summary><c>RE::BSInputEventUser::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BSInputEventUser.OperatorNewArrayOverload32bbff978e7921e3(count, alignment);

    /// <summary><c>RE::BSInputEventUser::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSInputEventUser.OperatorNewArrayOverload45ef1c4283898457(arg0, arg1, ptr);

    /// <summary><c>RE::BSInputEventUser::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BSInputEventUser.OperatorNewArrayOverload52e576e11cfd7aee(arg0, ptr);
}
