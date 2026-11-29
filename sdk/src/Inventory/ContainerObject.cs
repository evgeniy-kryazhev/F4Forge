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
        Bindings.ContainerObject.OperatorDeleteOverloadcb8085aaf87aedec(ptr);

    /// <summary><c>RE::ContainerObject::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadc5e497ef18643af3(nint ptr, ulong arg1) =>
        Bindings.ContainerObject.OperatorDeleteOverloadc5e497ef18643af3(ptr, arg1);

    /// <summary><c>RE::ContainerObject::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload25fa72384327747d(nint ptr, ulong arg1) =>
        Bindings.ContainerObject.OperatorDeleteOverload25fa72384327747d(ptr, arg1);

    /// <summary><c>RE::ContainerObject::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ContainerObject.OperatorDeleteOverload9b167447bf04b9b2(ptr, arg1, arg2);

    /// <summary><c>RE::ContainerObject::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ContainerObject.OperatorDeleteOverloadcbcf992a47feb908(arg0, arg1);

    /// <summary><c>RE::ContainerObject::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ContainerObject.OperatorDeleteArrayOverloadb987497d9d731df8(ptr);

    /// <summary><c>RE::ContainerObject::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload8fdac14924df7427(nint ptr, ulong arg1) =>
        Bindings.ContainerObject.OperatorDeleteArrayOverload8fdac14924df7427(ptr, arg1);

    /// <summary><c>RE::ContainerObject::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadb22892fe77401f41(nint ptr, ulong arg1) =>
        Bindings.ContainerObject.OperatorDeleteArrayOverloadb22892fe77401f41(ptr, arg1);

    /// <summary><c>RE::ContainerObject::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloade31ce9accd93eae(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ContainerObject.OperatorDeleteArrayOverloade31ce9accd93eae(ptr, arg1, arg2);

    /// <summary><c>RE::ContainerObject::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ContainerObject.OperatorDeleteArrayOverload2739a5c8b26b51f4(arg0, arg1);

    /// <summary><c>RE::ContainerObject::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ContainerObject.OperatorNewOverloadbd843135d5d39b24(count);

    /// <summary><c>RE::ContainerObject::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ContainerObject.OperatorNewOverload3cdc05cfd484cebb(count, alignment);

    /// <summary><c>RE::ContainerObject::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ContainerObject.OperatorNewOverload69ec14d649e7c5eb(arg0, arg1, ptr);

    /// <summary><c>RE::ContainerObject::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ContainerObject.OperatorNewOverloadb497c3e759276700(arg0, ptr);

    /// <summary><c>RE::ContainerObject::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ContainerObject.OperatorNewArrayOverload1b0240082b52a7b4(count);

    /// <summary><c>RE::ContainerObject::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ContainerObject.OperatorNewArrayOverload8fcf01e40dbbbdcb(count, alignment);

    /// <summary><c>RE::ContainerObject::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ContainerObject.OperatorNewArrayOverload298ce490c6a66f5b(arg0, arg1, ptr);

    /// <summary><c>RE::ContainerObject::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ContainerObject.OperatorNewArrayOverload8d3e5e34f9fb4ff0(arg0, ptr);
}
