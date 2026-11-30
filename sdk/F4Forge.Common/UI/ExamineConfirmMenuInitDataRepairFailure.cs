namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ExamineConfirmMenu::InitDataRepairFailure</c>.</summary>
public sealed class ExamineConfirmMenuInitDataRepairFailure : CommonLibObject
{
    internal ExamineConfirmMenuInitDataRepairFailure(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExamineConfirmMenuInitDataRepairFailure? FromHandle(nint address) => address == 0 ? null : new ExamineConfirmMenuInitDataRepairFailure(address);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::InitDataRepairFailure(const RE::BSTArray&lt;RE::BSTTuple&lt;RE::TESForm *, RE::BGSTypedFormValuePair::SharedVal&gt;, RE::BSTArrayHeapAllocator&gt; *)</c></summary>
    public static OwnedValue<ExamineConfirmMenuInitDataRepairFailure> Create(nint requiredItems)
    {
        var result = Bindings.ExamineConfirmMenuInitDataRepairFailure.Create(requiredItems);
        return OwnedValue<ExamineConfirmMenuInitDataRepairFailure>.Create(result, static address => new ExamineConfirmMenuInitDataRepairFailure(address));
    }

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteOverload8f412d4b800594ff(ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadfcf752ed066c2ec8(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteOverloadfee9d69fcee59c34(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload494252a2c914f296(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteOverload1bf3f4350ece2ba2(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteOverload1f5fdfd54a1e9379(ptr, arg1, arg2);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteOverloadb9262874d13711db(arg0, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteArrayOverload750f41dacff9cfbb(ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload840ea37ea0ea1294(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteArrayOverload414708fbf97f56d8(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload477659c63d5cc202(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteArrayOverloadf4bf39b05e94b726(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteArrayOverload8a31ccb160b4de65(ptr, arg1, arg2);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteArrayOverload946d1b46282cdf3f(arg0, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewOverload8ab726852bb26461(count);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewOverloadd95cb4bbf105d4e(ulong count, ulong alignment) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewOverloadd95cb4bbf105d4e(count, alignment);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewOverload9b093c040d24db80(arg0, arg1, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewOverloadf9494d43d8a5a415(arg0, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewArrayOverloadc050c61c654e1975(count);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewArrayOverloadd03ff3cff791761a(count, alignment);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewArrayOverload341b16755d158984(arg0, arg1, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewArrayOverloadea1fd90602837641(arg0, ptr);
}
