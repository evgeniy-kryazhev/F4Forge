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
        Bindings.ContainerItemExtra.OperatorDeleteOverload37bf20c660379eb6(ptr);

    /// <summary><c>RE::ContainerItemExtra::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadd78a5d25124da075(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteOverloadd78a5d25124da075(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloadfb200cb86b669def(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteOverloadfb200cb86b669def(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ContainerItemExtra.OperatorDeleteOverloadd48e86cfa79796e4(ptr, arg1, arg2);

    /// <summary><c>RE::ContainerItemExtra::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteOverload4db6ce29e7e989c6(arg0, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ContainerItemExtra.OperatorDeleteArrayOverloade2633dcdd9e5d776(ptr);

    /// <summary><c>RE::ContainerItemExtra::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadc8f3e9a924473535(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteArrayOverloadc8f3e9a924473535(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload55c33284ade4d1af(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteArrayOverload55c33284ade4d1af(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ContainerItemExtra.OperatorDeleteArrayOverload4fadffe9e1f4daa4(ptr, arg1, arg2);

    /// <summary><c>RE::ContainerItemExtra::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ContainerItemExtra.OperatorDeleteArrayOverload742fec37ff62e786(arg0, arg1);

    /// <summary><c>RE::ContainerItemExtra::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ContainerItemExtra.OperatorNewOverloadcba155252fa38c06(count);

    /// <summary><c>RE::ContainerItemExtra::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ContainerItemExtra.OperatorNewOverload7b743f0103482945(count, alignment);

    /// <summary><c>RE::ContainerItemExtra::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ContainerItemExtra.OperatorNewOverloaddf08acf6dd3751c9(arg0, arg1, ptr);

    /// <summary><c>RE::ContainerItemExtra::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ContainerItemExtra.OperatorNewOverloadbcbada74c86031b6(arg0, ptr);

    /// <summary><c>RE::ContainerItemExtra::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ContainerItemExtra.OperatorNewArrayOverload52efea34824a57a2(count);

    /// <summary><c>RE::ContainerItemExtra::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ContainerItemExtra.OperatorNewArrayOverload9f0af6e05ae89f79(count, alignment);

    /// <summary><c>RE::ContainerItemExtra::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ContainerItemExtra.OperatorNewArrayOverloadde8d99d81690722d(arg0, arg1, ptr);

    /// <summary><c>RE::ContainerItemExtra::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ContainerItemExtra.OperatorNewArrayOverload9875009ef0125472(arg0, ptr);
}
