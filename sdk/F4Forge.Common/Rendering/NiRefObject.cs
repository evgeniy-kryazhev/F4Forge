namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiRefObject</c>.</summary>
public sealed class NiRefObject : CommonLibObject
{
    internal NiRefObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiRefObject? FromHandle(nint address) => address == 0 ? null : new NiRefObject(address);

    /// <summary><c>RE::NiRefObject::DecRefCount()</c></summary>
    public uint DecRefCount() =>
        Bindings.NiRefObject.DecRefCount(Handle);

    /// <summary><c>RE::NiRefObject::DeleteThis()</c></summary>
    public void DeleteThis() =>
        Bindings.NiRefObject.DeleteThis(Handle);

    /// <summary><c>RE::NiRefObject::IncRefCount()</c></summary>
    public uint IncRefCount() =>
        Bindings.NiRefObject.IncRefCount(Handle);

    /// <summary><c>RE::NiRefObject::NiRefObject()</c></summary>
    public static OwnedValue<NiRefObject> Create()
    {
        var result = Bindings.NiRefObject.Create();
        return OwnedValue<NiRefObject>.Create(result, static address => new NiRefObject(address));
    }

    /// <summary><c>RE::NiRefObject::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.NiRefObject.OperatorDeleteOverloaddd4661447a5e490b(ptr);

    /// <summary><c>RE::NiRefObject::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload58b6761f5788fc04(nint ptr, ulong arg1) =>
        Bindings.NiRefObject.OperatorDeleteOverload9c8df40c43d89da8(ptr, arg1);

    /// <summary><c>RE::NiRefObject::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloade42a47b2c4c68f32(nint ptr, ulong arg1) =>
        Bindings.NiRefObject.OperatorDeleteOverloade293fd5435ce57f6(ptr, arg1);

    /// <summary><c>RE::NiRefObject::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadfe4f827f6c37a89(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiRefObject.OperatorDeleteOverloadcfb5ee50536669b5(ptr, arg1, arg2);

    /// <summary><c>RE::NiRefObject::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.NiRefObject.OperatorDeleteOverloadc8137eeada175ecf(arg0, arg1);

    /// <summary><c>RE::NiRefObject::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.NiRefObject.OperatorDeleteArrayOverload8ace5ea817e6ab0f(ptr);

    /// <summary><c>RE::NiRefObject::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1) =>
        Bindings.NiRefObject.OperatorDeleteArrayOverloada113bd80bd964e04(ptr, arg1);

    /// <summary><c>RE::NiRefObject::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload254a335081cd546(nint ptr, ulong arg1) =>
        Bindings.NiRefObject.OperatorDeleteArrayOverload4d4dfe4909eb132(ptr, arg1);

    /// <summary><c>RE::NiRefObject::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.NiRefObject.OperatorDeleteArrayOverload56094c2f24136c89(ptr, arg1, arg2);

    /// <summary><c>RE::NiRefObject::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArrayOverload9178ee0fab4ed0b(nint arg0, nint arg1) =>
        Bindings.NiRefObject.OperatorDeleteArrayOverload290f3ac01edc9f6b(arg0, arg1);

    /// <summary><c>RE::NiRefObject::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.NiRefObject.OperatorNewOverload7b2368733e9a069d(count);

    /// <summary><c>RE::NiRefObject::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.NiRefObject.OperatorNewOverload2ce1a5ef463b7352(count, alignment);

    /// <summary><c>RE::NiRefObject::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiRefObject.OperatorNewOverload483da476bb7131ec(arg0, arg1, ptr);

    /// <summary><c>RE::NiRefObject::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.NiRefObject.OperatorNewOverload103aeec6f93256f9(arg0, ptr);

    /// <summary><c>RE::NiRefObject::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.NiRefObject.OperatorNewArrayOverload794f0e24ceb1e699(count);

    /// <summary><c>RE::NiRefObject::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.NiRefObject.OperatorNewArrayOverload680ee2b011489d76(count, alignment);

    /// <summary><c>RE::NiRefObject::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.NiRefObject.OperatorNewArrayOverload89f5e968f4127e98(arg0, arg1, ptr);

    /// <summary><c>RE::NiRefObject::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.NiRefObject.OperatorNewArrayOverload8a48c03332bf421d(arg0, ptr);
}
