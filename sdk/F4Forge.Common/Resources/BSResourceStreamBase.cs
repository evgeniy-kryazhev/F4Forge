namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::StreamBase</c>.</summary>
public sealed class BSResourceStreamBase : CommonLibObject
{
    internal BSResourceStreamBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceStreamBase? FromHandle(nint address) => address == 0 ? null : new BSResourceStreamBase(address);

    /// <summary><c>RE::BSResource::StreamBase::DecRef()</c></summary>
    public uint DecRef() =>
        Bindings.BSResourceStreamBase.DecRef(Handle);

    /// <summary><c>RE::BSResource::StreamBase::DoClose()</c></summary>
    public void DoClose() =>
        Bindings.BSResourceStreamBase.DoClose(Handle);

    /// <summary><c>RE::BSResource::StreamBase::DoGetInfo(RE::BSResource::Info &amp;)</c></summary>
    public uint DoGetInfo(nint info) =>
        Bindings.BSResourceStreamBase.DoGetInfo(Handle, info);

    /// <summary><c>RE::BSResource::StreamBase::DoGetKey() const</c></summary>
    public ulong DoGetKey() =>
        Bindings.BSResourceStreamBase.DoGetKey(Handle);

    /// <summary><c>RE::BSResource::StreamBase::DoOpen()</c></summary>
    public uint DoOpen() =>
        Bindings.BSResourceStreamBase.DoOpen(Handle);

    /// <summary><c>RE::BSResource::StreamBase::IncRef()</c></summary>
    public uint IncRef() =>
        Bindings.BSResourceStreamBase.IncRef(Handle);

    /// <summary><c>RE::BSResource::StreamBase::IsWritable() const</c></summary>
    public bool IsWritable() =>
        Bindings.BSResourceStreamBase.IsWritable(Handle);

    /// <summary><c>RE::BSResource::StreamBase::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BSResourceStreamBase.OperatorDeleteOverloadcd473e752053b350(ptr);

    /// <summary><c>RE::BSResource::StreamBase::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1) =>
        Bindings.BSResourceStreamBase.OperatorDeleteOverloade277c5a04896534f(ptr, arg1);

    /// <summary><c>RE::BSResource::StreamBase::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload28e75bc426b0ba7(nint ptr, ulong arg1) =>
        Bindings.BSResourceStreamBase.OperatorDeleteOverloadd0a9f2f1fa17ad39(ptr, arg1);

    /// <summary><c>RE::BSResource::StreamBase::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadc1a294cb5d8c20c(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSResourceStreamBase.OperatorDeleteOverload24ac09eaa0a6be96(ptr, arg1, arg2);

    /// <summary><c>RE::BSResource::StreamBase::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BSResourceStreamBase.OperatorDeleteOverload9e0bde209e6bf70a(arg0, arg1);

    /// <summary><c>RE::BSResource::StreamBase::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BSResourceStreamBase.OperatorDeleteArrayOverload31ec661fdc565210(ptr);

    /// <summary><c>RE::BSResource::StreamBase::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload348e9da75c2d3c9d(nint ptr, ulong arg1) =>
        Bindings.BSResourceStreamBase.OperatorDeleteArrayOverloadc797bea74219450f(ptr, arg1);

    /// <summary><c>RE::BSResource::StreamBase::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload8bfe3825e280a5e7(nint ptr, ulong arg1) =>
        Bindings.BSResourceStreamBase.OperatorDeleteArrayOverloadb904dd577e1534f9(ptr, arg1);

    /// <summary><c>RE::BSResource::StreamBase::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSResourceStreamBase.OperatorDeleteArrayOverload9722158936c90856(ptr, arg1, arg2);

    /// <summary><c>RE::BSResource::StreamBase::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BSResourceStreamBase.OperatorDeleteArrayOverloadd31c793d88d44d4a(arg0, arg1);

    /// <summary><c>RE::BSResource::StreamBase::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BSResourceStreamBase.OperatorNewOverloadddeddfc4c502df4e(count);

    /// <summary><c>RE::BSResource::StreamBase::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BSResourceStreamBase.OperatorNewOverload14c873018b51ab9d(count, alignment);

    /// <summary><c>RE::BSResource::StreamBase::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSResourceStreamBase.OperatorNewOverloadde8fa033ea67df9(arg0, arg1, ptr);

    /// <summary><c>RE::BSResource::StreamBase::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BSResourceStreamBase.OperatorNewOverload9effbc70383e1180(arg0, ptr);

    /// <summary><c>RE::BSResource::StreamBase::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BSResourceStreamBase.OperatorNewArrayOverloadce8501f5189c50ea(count);

    /// <summary><c>RE::BSResource::StreamBase::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BSResourceStreamBase.OperatorNewArrayOverloaddfaca78698e4ee51(count, alignment);

    /// <summary><c>RE::BSResource::StreamBase::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSResourceStreamBase.OperatorNewArrayOverloade6924fc27acc4205(arg0, arg1, ptr);

    /// <summary><c>RE::BSResource::StreamBase::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BSResourceStreamBase.OperatorNewArrayOverload3122e3ab3b615e14(arg0, ptr);
}
