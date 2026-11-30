namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ExamineConfirmMenu::InitDataScrap</c>.</summary>
public sealed class ExamineConfirmMenuInitDataScrap : CommonLibObject
{
    internal ExamineConfirmMenuInitDataScrap(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExamineConfirmMenuInitDataScrap? FromHandle(nint address) => address == 0 ? null : new ExamineConfirmMenuInitDataScrap(address);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::InitDataScrap(const char *, const char *, const char *, RE::BSTArray&lt;RE::BSTTuple&lt;RE::TESBoundObject *, unsigned int&gt;, RE::BSTArrayHeapAllocator&gt;)</c></summary>
    public static OwnedValue<ExamineConfirmMenuInitDataScrap> Create(
        nint confirmQuestion,
        nint buttonLabel,
        nint scrapSourceName,
        nint scrapResults)
    {
        var result = Bindings.ExamineConfirmMenuInitDataScrap.Create(confirmQuestion, buttonLabel, scrapSourceName, scrapResults);
        return OwnedValue<ExamineConfirmMenuInitDataScrap>.Create(result, static address => new ExamineConfirmMenuInitDataScrap(address));
    }

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorDeleteOverload129b5c4a8e38cabb(ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadb41e428baac7fb94(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorDeleteOverload69db6782c5bb49d8(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload37ef765869821302(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorDeleteOverload7d337cd822a7a226(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorDeleteOverload71eeed536c8e4165(ptr, arg1, arg2);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorDeleteOverloada4cf6c4172f3983f(arg0, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorDeleteArrayOverload11fbbd2beb960c7f(ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload27713c77876da148(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorDeleteArrayOverloadd7f8876b293c1fb4(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadef128c389fd7c916(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorDeleteArrayOverload4a8e4a8e4443bb22(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorDeleteArrayOverload857a0c54d8e3eef9(ptr, arg1, arg2);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorDeleteArrayOverload5d119e8f56544c5b(arg0, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorNewOverloaddc2dbe444dd061ed(count);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorNewOverloada6a98e53cef6b6a2(count, alignment);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorNewOverloadca075cfa6201133c(arg0, arg1, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorNewOverload713042b6691bf3c9(arg0, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorNewArrayOverload4e5396270b633d69(count);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorNewArrayOverload9856e798e2c22686(count, alignment);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorNewArrayOverload8f5a4b069f92dd28(arg0, arg1, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataScrap::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataScrap.OperatorNewArrayOverloaddffca6adf5d08f2d(arg0, ptr);
}
