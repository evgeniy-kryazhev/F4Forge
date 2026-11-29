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
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteOverloadc7e9bb4aba83bc2b(ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadfcf752ed066c2ec8(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteOverloadfcf752ed066c2ec8(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload494252a2c914f296(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteOverload494252a2c914f296(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteOverload350e934b984c97d5(ptr, arg1, arg2);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteOverloada26c723c4822643b(arg0, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteArrayOverload391af6cf96553bdf(ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload840ea37ea0ea1294(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteArrayOverload840ea37ea0ea1294(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload477659c63d5cc202(nint ptr, ulong arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteArrayOverload477659c63d5cc202(ptr, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteArrayOverload227d7bc6a132f8d9(ptr, arg1, arg2);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorDeleteArrayOverload49318ca87a0bebdf(arg0, arg1);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewOverload8ab726852bb26461(count);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewOverloadd95cb4bbf105d4e(ulong count, ulong alignment) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewOverloadd95cb4bbf105d4e(count, alignment);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewOverloadca5b9de273c71bde(arg0, arg1, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewOverloade7a6f048f14fe775(arg0, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewArrayOverloadc050c61c654e1975(count);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewArrayOverloadd03ff3cff791761a(count, alignment);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewArrayOverloadd2acd06d484d382a(arg0, arg1, ptr);

    /// <summary><c>RE::ExamineConfirmMenu::InitDataRepairFailure::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ExamineConfirmMenuInitDataRepairFailure.OperatorNewArrayOverload8b90273662d48959(arg0, ptr);
}
