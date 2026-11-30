namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::ContainerItemExtra</c>.</summary>
public sealed class ContainerItemExtra : CommonLibObject
{
    internal ContainerItemExtra(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ContainerItemExtra? FromHandle(nint address) => address == 0 ? null : new ContainerItemExtra(address);

    /// <summary><c>RE::ContainerItemExtra::ContainerItemExtra()</c></summary>
    public static OwnedValue<ContainerItemExtra> Create()
    {
        var result = Bindings.ContainerItemExtra.CreateOverload71bc73331786dcbf();
        return OwnedValue<ContainerItemExtra>.Create(result, static address => new ContainerItemExtra(address));
    }

    /// <summary><c>RE::ContainerItemExtra::ContainerItemExtra(RE::TESForm*)</c></summary>
    public static OwnedValue<ContainerItemExtra> Create(TESForm? owner)
    {
        var result = Bindings.ContainerItemExtra.CreateOverload25784f0332858b90(owner?.Handle ?? 0);
        return OwnedValue<ContainerItemExtra>.Create(result, static address => new ContainerItemExtra(address));
    }

    /// <summary><c>RE::ContainerItemExtra::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.ContainerItemExtra.OperatorDeleteOverloada8947d1b871a10a8(ptr);

    /// <summary><c>RE::ContainerItemExtra::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadd78a5d25124da075(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteOverload7ec5d716db14c1d7(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloadfb200cb86b669def(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteOverloada6d3c3e19e1c46b1(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ContainerItemExtra.OperatorDeleteOverloade22f329c333eb65e(ptr, arg1, arg2);

    /// <summary><c>RE::ContainerItemExtra::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteOverload5dc5a8e1c13c9c12(arg0, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ContainerItemExtra.OperatorDeleteArrayOverloadb82218fb2d5714e8(ptr);

    /// <summary><c>RE::ContainerItemExtra::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadc8f3e9a924473535(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteArrayOverloadfe30e929915d6617(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload55c33284ade4d1af(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteArrayOverload1cd2eb7b757e87f1(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ContainerItemExtra.OperatorDeleteArrayOverloadae4b8f8eb6e4d89e(ptr, arg1, arg2);

    /// <summary><c>RE::ContainerItemExtra::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteArrayOverloadedb5ff3dd7666ed2(arg0, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ContainerItemExtra.OperatorNewOverloadcba155252fa38c06(count);

    /// <summary><c>RE::ContainerItemExtra::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ContainerItemExtra.OperatorNewOverload7b743f0103482945(count, alignment);

    /// <summary><c>RE::ContainerItemExtra::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ContainerItemExtra.OperatorNewOverload4d55a3bd7a4360d1(arg0, arg1, ptr);

    /// <summary><c>RE::ContainerItemExtra::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ContainerItemExtra.OperatorNewOverloaded1eff017227b1a8(arg0, ptr);

    /// <summary><c>RE::ContainerItemExtra::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ContainerItemExtra.OperatorNewArrayOverload52efea34824a57a2(count);

    /// <summary><c>RE::ContainerItemExtra::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ContainerItemExtra.OperatorNewArrayOverload9f0af6e05ae89f79(count, alignment);

    /// <summary><c>RE::ContainerItemExtra::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ContainerItemExtra.OperatorNewArrayOverloadd0b4651a6407667d(arg0, arg1, ptr);

    /// <summary><c>RE::ContainerItemExtra::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ContainerItemExtra.OperatorNewArrayOverload1ff7572d179dce3c(arg0, ptr);
}
