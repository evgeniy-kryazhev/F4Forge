namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::ContainerObject</c>.</summary>
public sealed class ContainerObject : CommonLibObject
{
    internal ContainerObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ContainerObject? FromHandle(nint address) => address == 0 ? null : new ContainerObject(address);

    /// <summary><c>RE::ContainerObject::ContainerObject(RE::TESBoundObject*, int)</c></summary>
    public static OwnedValue<ContainerObject> Create(TESBoundObject? obj, int count)
    {
        var result = Bindings.ContainerObject.CreateOverload4a8d4a7616256364(obj?.Handle ?? 0, count);
        return OwnedValue<ContainerObject>.Create(result, static address => new ContainerObject(address));
    }

    /// <summary><c>RE::ContainerObject::ContainerObject(RE::TESBoundObject*, int, RE::TESForm*)</c></summary>
    public static OwnedValue<ContainerObject> Create(TESBoundObject? obj, int count, TESForm? ownerForm)
    {
        var result = Bindings.ContainerObject.CreateOverload2ef2cc1102a798bf(obj?.Handle ?? 0, count, ownerForm?.Handle ?? 0);
        return OwnedValue<ContainerObject>.Create(result, static address => new ContainerObject(address));
    }

    /// <summary><c>RE::ContainerObject::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.ContainerObject.OperatorDeleteOverload133086bde463fa2a(ptr);

    /// <summary><c>RE::ContainerObject::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadc5e497ef18643af3(nint ptr, ulong arg1) =>
        Bindings.ContainerObject.OperatorDeleteOverload156c33298de7a691(ptr, arg1);

    /// <summary><c>RE::ContainerObject::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload25fa72384327747d(nint ptr, ulong arg1) =>
        Bindings.ContainerObject.OperatorDeleteOverload9ad647ae752a412b(ptr, arg1);

    /// <summary><c>RE::ContainerObject::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ContainerObject.OperatorDeleteOverload9a9851180bd1bbc8(ptr, arg1, arg2);

    /// <summary><c>RE::ContainerObject::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ContainerObject.OperatorDeleteOverload398a512e55755ad4(arg0, arg1);

    /// <summary><c>RE::ContainerObject::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ContainerObject.OperatorDeleteArrayOverloadf9c81a61faf3d94e(ptr);

    /// <summary><c>RE::ContainerObject::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload8fdac14924df7427(nint ptr, ulong arg1) =>
        Bindings.ContainerObject.OperatorDeleteArrayOverload97ce39f2850a359d(ptr, arg1);

    /// <summary><c>RE::ContainerObject::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadb22892fe77401f41(nint ptr, ulong arg1) =>
        Bindings.ContainerObject.OperatorDeleteArrayOverload791372550af86e7(ptr, arg1);

    /// <summary><c>RE::ContainerObject::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloade31ce9accd93eae(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ContainerObject.OperatorDeleteArrayOverload1861a7bce90ce24c(ptr, arg1, arg2);

    /// <summary><c>RE::ContainerObject::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ContainerObject.OperatorDeleteArrayOverload746e4fe51877ef80(arg0, arg1);

    /// <summary><c>RE::ContainerObject::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ContainerObject.OperatorNewOverloadbd843135d5d39b24(count);

    /// <summary><c>RE::ContainerObject::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ContainerObject.OperatorNewOverload3cdc05cfd484cebb(count, alignment);

    /// <summary><c>RE::ContainerObject::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ContainerObject.OperatorNewOverload6c2ceada3d43043f(arg0, arg1, ptr);

    /// <summary><c>RE::ContainerObject::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ContainerObject.OperatorNewOverload76dac451bef2cb06(arg0, ptr);

    /// <summary><c>RE::ContainerObject::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ContainerObject.OperatorNewArrayOverload1b0240082b52a7b4(count);

    /// <summary><c>RE::ContainerObject::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ContainerObject.OperatorNewArrayOverload8fcf01e40dbbbdcb(count, alignment);

    /// <summary><c>RE::ContainerObject::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ContainerObject.OperatorNewArrayOverload91310e29871c9d0f(arg0, arg1, ptr);

    /// <summary><c>RE::ContainerObject::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ContainerObject.OperatorNewArrayOverload5bae67a741f6f996(arg0, ptr);
}
