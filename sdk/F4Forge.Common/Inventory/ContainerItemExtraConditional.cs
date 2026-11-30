namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ContainerItemExtra::Conditional</c>.</summary>
public sealed class ContainerItemExtraConditional : CommonLibObject
{
    internal ContainerItemExtraConditional(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ContainerItemExtraConditional? FromHandle(nint address) => address == 0 ? null : new ContainerItemExtraConditional(address);

    /// <summary><c>RE::ContainerItemExtra::Conditional::Conditional()</c></summary>
    public static OwnedValue<ContainerItemExtraConditional> Create()
    {
        var result = Bindings.ContainerItemExtraConditional.CreateOverload5f587fbf9840083d();
        return OwnedValue<ContainerItemExtraConditional>.Create(result, static address => new ContainerItemExtraConditional(address));
    }

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.ContainerItemExtraConditional.OperatorDeleteOverload30f4048a4c59f5c(ptr);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload6eb06bcae92654e9(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtraConditional.OperatorDeleteOverload3783d7a1bba4f3e3(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload9d02c6510addcef3(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtraConditional.OperatorDeleteOverload9f23667abf15856d(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ContainerItemExtraConditional.OperatorDeleteOverloadddcc25358dc3c622(ptr, arg1, arg2);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ContainerItemExtraConditional.OperatorDeleteOverloadbfd34c835ea630ee(arg0, arg1);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ContainerItemExtraConditional.OperatorDeleteArrayOverloadd0753fa68d5c4b44(ptr);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload968f6b1667a0c2d1(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtraConditional.OperatorDeleteArrayOverload3a44771037b52b5b(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload616aa2a5573fb16b(nint ptr, ulong arg1) =>
        Bindings.ContainerItemExtraConditional.OperatorDeleteArrayOverload85bd757ce3183875(ptr, arg1);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ContainerItemExtraConditional.OperatorDeleteArrayOverloade69ae21ead932d1a(ptr, arg1, arg2);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArrayOverloadf48a70bd235639a(nint arg0, nint arg1) =>
        Bindings.ContainerItemExtraConditional.OperatorDeleteArrayOverloadd2512fea1fc46726(arg0, arg1);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ContainerItemExtraConditional.OperatorNewOverloadbd11424cccd127ba(count);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ContainerItemExtraConditional.OperatorNewOverload439e7fce0866be61(count, alignment);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ContainerItemExtraConditional.OperatorNewOverload7c9f0c4c6c2a215(arg0, arg1, ptr);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ContainerItemExtraConditional.OperatorNewOverload7201f11b03bed9a4(arg0, ptr);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ContainerItemExtraConditional.OperatorNewArrayOverload4d54ae5c2affad5e(count);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArrayOverloadfa120b8baa114ad(ulong count, ulong alignment) =>
        Bindings.ContainerItemExtraConditional.OperatorNewArrayOverloadfa120b8baa114ad(count, alignment);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ContainerItemExtraConditional.OperatorNewArrayOverloadbcb31ec67f0f1d09(arg0, arg1, ptr);

    /// <summary><c>RE::ContainerItemExtra::Conditional::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArrayOverload1f592d2ad03f38e(ulong arg0, nint ptr) =>
        Bindings.ContainerItemExtraConditional.OperatorNewArrayOverloadfbbde1788a0a59d0(arg0, ptr);
}
