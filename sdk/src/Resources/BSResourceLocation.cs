namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::Location</c>.</summary>
public sealed class BSResourceLocation : CommonLibObject
{
    internal BSResourceLocation(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceLocation? FromHandle(nint address) => address == 0 ? null : new BSResourceLocation(address);

    /// <summary><c>RE::BSResource::Location::DoCreateAsyncStream(const char *, RE::BSTSmartPointer&lt;RE::BSResource::AsyncStream, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, RE::BSResource::Location *&amp;, bool, RE::BSResource::LocationTraverser *)</c></summary>
    public uint DoCreateAsyncStream(nint path, nint result, nint location, bool writable, nint traverser) =>
        Bindings.BSResourceLocation.DoCreateAsyncStream(Handle, path, result, location, writable, traverser);

    /// <summary><c>RE::BSResource::Location::DoCreateStream(const char *, RE::BSTSmartPointer&lt;RE::BSResource::Stream, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;, RE::BSResource::Location *&amp;, bool, RE::BSResource::LocationTraverser *)</c></summary>
    public uint DoCreateStream(nint path, nint result, nint location, bool writable, nint traverser) =>
        Bindings.BSResourceLocation.DoCreateStream(Handle, path, result, location, writable, traverser);

    /// <summary><c>RE::BSResource::Location::DoDelete(const char *)</c></summary>
    public uint DoDelete(nint path) =>
        Bindings.BSResourceLocation.DoDelete(Handle, path);

    /// <summary><c>RE::BSResource::Location::DoGetInfo(const char *, RE::BSResource::Info &amp;, RE::BSResource::Location *&amp;)</c></summary>
    public uint DoGetInfoOverloadc1762068822defa4(nint path, nint result, nint location) =>
        Bindings.BSResourceLocation.DoGetInfoOverloadc1762068822defa4(Handle, path, result, location);

    /// <summary><c>RE::BSResource::Location::DoGetInfo(const char *, RE::BSResource::Info &amp;, RE::BSResource::LocationTraverser *)</c></summary>
    public uint DoGetInfoOverload6e0faef2d29ef476(nint path, nint result, nint traverser) =>
        Bindings.BSResourceLocation.DoGetInfoOverload6e0faef2d29ef476(Handle, path, result, traverser);

    /// <summary><c>RE::BSResource::Location::DoGetMinimumAsyncPacketSize() const</c></summary>
    public uint DoGetMinimumAsyncPacketSize() =>
        Bindings.BSResourceLocation.DoGetMinimumAsyncPacketSize(Handle);

    /// <summary><c>RE::BSResource::Location::DoGetName() const</c></summary>
    public nint DoGetName() =>
        Bindings.BSResourceLocation.DoGetName(Handle);

    /// <summary><c>RE::BSResource::Location::DoMount()</c></summary>
    public uint DoMount() =>
        Bindings.BSResourceLocation.DoMount(Handle);

    /// <summary><c>RE::BSResource::Location::DoQBufferHint() const</c></summary>
    public uint DoQBufferHint() =>
        Bindings.BSResourceLocation.DoQBufferHint(Handle);

    /// <summary><c>RE::BSResource::Location::DoTraversePrefix(const char *, RE::BSResource::LocationTraverser &amp;)</c></summary>
    public uint DoTraversePrefix(nint prefix, nint traverser) =>
        Bindings.BSResourceLocation.DoTraversePrefix(Handle, prefix, traverser);

    /// <summary><c>RE::BSResource::Location::DoUnmount()</c></summary>
    public void DoUnmount() =>
        Bindings.BSResourceLocation.DoUnmount(Handle);

    /// <summary><c>RE::BSResource::Location::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BSResourceLocation.OperatorDeleteOverload7b9b8cea34786384(ptr);

    /// <summary><c>RE::BSResource::Location::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload1c220de4dbd5be9b(nint ptr, ulong arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteOverload1c220de4dbd5be9b(ptr, arg1);

    /// <summary><c>RE::BSResource::Location::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload33d819e40a5004b5(nint ptr, ulong arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteOverload33d819e40a5004b5(ptr, arg1);

    /// <summary><c>RE::BSResource::Location::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSResourceLocation.OperatorDeleteOverload45f95f99844ce95a(ptr, arg1, arg2);

    /// <summary><c>RE::BSResource::Location::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteOverload702dc2943b124b60(arg0, arg1);

    /// <summary><c>RE::BSResource::Location::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BSResourceLocation.OperatorDeleteArrayOverload65cabc26099c9550(ptr);

    /// <summary><c>RE::BSResource::Location::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload11fecb611ce5054f(nint ptr, ulong arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteArrayOverload11fecb611ce5054f(ptr, arg1);

    /// <summary><c>RE::BSResource::Location::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloada3d183b326882f39(nint ptr, ulong arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteArrayOverloada3d183b326882f39(ptr, arg1);

    /// <summary><c>RE::BSResource::Location::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSResourceLocation.OperatorDeleteArrayOverload1bb32c9516561096(ptr, arg1, arg2);

    /// <summary><c>RE::BSResource::Location::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteArrayOverload41ff8f8935c653cc(arg0, arg1);

    /// <summary><c>RE::BSResource::Location::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BSResourceLocation.OperatorNewOverload440c00f2fef5af8c(count);

    /// <summary><c>RE::BSResource::Location::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BSResourceLocation.OperatorNewOverload449db83b95124793(count, alignment);

    /// <summary><c>RE::BSResource::Location::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSResourceLocation.OperatorNewOverload2f0c5282e02186a3(arg0, arg1, ptr);

    /// <summary><c>RE::BSResource::Location::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BSResourceLocation.OperatorNewOverload2766e2291e332128(arg0, ptr);

    /// <summary><c>RE::BSResource::Location::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BSResourceLocation.OperatorNewArrayOverload47368a161ec2201c(count);

    /// <summary><c>RE::BSResource::Location::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BSResourceLocation.OperatorNewArrayOverloada33cbfaf9ee1ada3(count, alignment);

    /// <summary><c>RE::BSResource::Location::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSResourceLocation.OperatorNewArrayOverload9b80eee3d38bfc93(arg0, arg1, ptr);

    /// <summary><c>RE::BSResource::Location::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BSResourceLocation.OperatorNewArrayOverload3604f9f1198c0dd8(arg0, ptr);
}
