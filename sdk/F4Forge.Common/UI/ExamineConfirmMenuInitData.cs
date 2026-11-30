namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::ExamineConfirmMenu::InitData</c>.</summary>
public sealed class ExamineConfirmMenuInitData : CommonLibObject
{
    internal ExamineConfirmMenuInitData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExamineConfirmMenuInitData? FromHandle(nint address) => address == 0 ? null : new ExamineConfirmMenuInitData(address);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::InitData(RE::detail::BSFixedString&lt;char, false&gt;, RE::detail::BSFixedString&lt;char, true&gt;, RE::ExamineConfirmMenu::CONFIRM_TYPE)</c></summary>
    public static OwnedValue<ExamineConfirmMenuInitData> Create(
        DetailBSFixedStringOfCharAndFalse confirmQuestion,
        DetailBSFixedStringOfCharAndTrue buttonLabel,
        int confirmType)
    {
        ArgumentNullException.ThrowIfNull(confirmQuestion);
        ArgumentNullException.ThrowIfNull(buttonLabel);

        var result = Bindings.ExamineConfirmMenuInitData.Create(confirmQuestion.Handle, buttonLabel.Handle, confirmType);
        return OwnedValue<ExamineConfirmMenuInitData>.Create(result, static address => new ExamineConfirmMenuInitData(address));
    }

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.ExamineConfirmMenuInitData.OperatorDeleteOverloadcd619341e8ca74e6(ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadb8558c81714cddf(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitData.OperatorDeleteOverload51e93f1b821d9925(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitData.OperatorDeleteOverloadc478c9bcc3df251f(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExamineConfirmMenuInitData.OperatorDeleteOverloadffeb9790a52ef9d4(ptr, arg1, arg2);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ExamineConfirmMenuInitData.OperatorDeleteOverload6122b378966a7588(arg0, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ExamineConfirmMenuInitData.OperatorDeleteArrayOverloadff6becfd3b6eefb2(ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload479354c47572c0bb(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitData.OperatorDeleteArrayOverloadd7aeb0b74df58f09(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadbf51716a79d4ac55(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitData.OperatorDeleteArrayOverload2500e6f74476c193(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExamineConfirmMenuInitData.OperatorDeleteArrayOverload8039e0fa2bec9ca0(ptr, arg1, arg2);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ExamineConfirmMenuInitData.OperatorDeleteArrayOverload8e69019e5a2f6acc(arg0, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ExamineConfirmMenuInitData.OperatorNewOverload25e11e51c69ec0e0(count);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ExamineConfirmMenuInitData.OperatorNewOverload79e1d311dab5cf5f(count, alignment);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExamineConfirmMenuInitData.OperatorNewOverload4046b783774d8e3b(arg0, arg1, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ExamineConfirmMenuInitData.OperatorNewOverloadedf31e0e477d77da(arg0, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ExamineConfirmMenuInitData.OperatorNewArrayOverload581519a597cdab58(count);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ExamineConfirmMenuInitData.OperatorNewArrayOverload1aaf79192e7a5707(count, alignment);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExamineConfirmMenuInitData.OperatorNewArrayOverloadf899c35c197b0db3(arg0, arg1, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitData::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ExamineConfirmMenuInitData.OperatorNewArrayOverloade7bd10e23971442(arg0, ptr);
}
