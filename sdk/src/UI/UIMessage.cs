namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::UIMessage</c>.</summary>
public sealed class UIMessage : CommonLibObject
{
    internal UIMessage(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static UIMessage? FromHandle(nint address) => address == 0 ? null : new UIMessage(address);

    /// <summary><c>RE::UIMessage::QData()</c></summary>
    public IUIMessageData? QData()
    {
        var result = Bindings.UIMessage.QDataOverload407049750549d417(Handle);
        return ShareLifetime(IUIMessageData.FromHandle(result));
    }

    /// <summary><c>RE::UIMessage::QData() const</c></summary>
    public IUIMessageData? QDataReadOnly()
    {
        var result = Bindings.UIMessage.QDataOverloada9308c53bbb7a624(Handle);
        return ShareLifetime(IUIMessageData.FromHandle(result));
    }

    /// <summary><c>RE::UIMessage::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.UIMessage.OperatorDeleteOverload5122ffc2f8400413(ptr);

    /// <summary><c>RE::UIMessage::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload915775abf3056320(nint ptr, ulong arg1) =>
        Bindings.UIMessage.OperatorDeleteOverload915775abf3056320(ptr, arg1);

    /// <summary><c>RE::UIMessage::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloadfb120d7695f5853e(nint ptr, ulong arg1) =>
        Bindings.UIMessage.OperatorDeleteOverloadfb120d7695f5853e(ptr, arg1);

    /// <summary><c>RE::UIMessage::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.UIMessage.OperatorDeleteOverload4777b6c06ce22d8d(ptr, arg1, arg2);

    /// <summary><c>RE::UIMessage::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.UIMessage.OperatorDeleteOverload83502f31dd03d323(arg0, arg1);

    /// <summary><c>RE::UIMessage::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArrayOverload2bb53a995b41fa7(nint ptr) =>
        Bindings.UIMessage.OperatorDeleteArrayOverload2bb53a995b41fa7(ptr);

    /// <summary><c>RE::UIMessage::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadba9ae270a635f60c(nint ptr, ulong arg1) =>
        Bindings.UIMessage.OperatorDeleteArrayOverloadba9ae270a635f60c(ptr, arg1);

    /// <summary><c>RE::UIMessage::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload487901c23d8818ca(nint ptr, ulong arg1) =>
        Bindings.UIMessage.OperatorDeleteArrayOverload487901c23d8818ca(ptr, arg1);

    /// <summary><c>RE::UIMessage::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.UIMessage.OperatorDeleteArrayOverloaddb7a0f8b1232d3b1(ptr, arg1, arg2);

    /// <summary><c>RE::UIMessage::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.UIMessage.OperatorDeleteArrayOverloadb9faa264caa83e07(arg0, arg1);

    /// <summary><c>RE::UIMessage::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.UIMessage.OperatorNewOverloadb95efcd969ef7d39(count);

    /// <summary><c>RE::UIMessage::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.UIMessage.OperatorNewOverload903de1afdf3b0e96(count, alignment);

    /// <summary><c>RE::UIMessage::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.UIMessage.OperatorNewOverloadc5206eb7410c4826(arg0, arg1, ptr);

    /// <summary><c>RE::UIMessage::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.UIMessage.OperatorNewOverloadcf99c765b73f5eed(arg0, ptr);

    /// <summary><c>RE::UIMessage::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.UIMessage.OperatorNewArrayOverload8a2b63336dd19a2d(count);

    /// <summary><c>RE::UIMessage::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.UIMessage.OperatorNewArrayOverload758ef9cd42e61de2(count, alignment);

    /// <summary><c>RE::UIMessage::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.UIMessage.OperatorNewArrayOverload3e78525fbbd55eb2(arg0, arg1, ptr);

    /// <summary><c>RE::UIMessage::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.UIMessage.OperatorNewArrayOverload5ef13fea77f95531(arg0, ptr);
}
