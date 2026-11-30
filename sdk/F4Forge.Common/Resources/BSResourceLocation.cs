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
        Bindings.BSResourceLocation.DoGetInfoOverloadc49a93c4767f8e22(Handle, path, result, location);

    /// <summary><c>RE::BSResource::Location::DoGetInfo(const char *, RE::BSResource::Info &amp;, RE::BSResource::LocationTraverser *)</c></summary>
    public uint DoGetInfoOverload6e0faef2d29ef476(nint path, nint result, nint traverser) =>
        Bindings.BSResourceLocation.DoGetInfoOverloadfc58370200997058(Handle, path, result, traverser);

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
        Bindings.BSResourceLocation.OperatorDeleteOverload6ae6cfa4247ebf92(ptr);

    /// <summary><c>RE::BSResource::Location::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload1c220de4dbd5be9b(nint ptr, ulong arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteOverload60c4f6f1d31e01e9(ptr, arg1);

    /// <summary><c>RE::BSResource::Location::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload33d819e40a5004b5(nint ptr, ulong arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteOverload65ec64f27bef83f3(ptr, arg1);

    /// <summary><c>RE::BSResource::Location::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSResourceLocation.OperatorDeleteOverload474c62ff77a18a80(ptr, arg1, arg2);

    /// <summary><c>RE::BSResource::Location::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteOverload9c080ffd245ccaac(arg0, arg1);

    /// <summary><c>RE::BSResource::Location::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BSResourceLocation.OperatorDeleteArrayOverloadc4de2f97ec1507f6(ptr);

    /// <summary><c>RE::BSResource::Location::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload11fecb611ce5054f(nint ptr, ulong arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteArrayOverload4ff006758fd499b5(ptr, arg1);

    /// <summary><c>RE::BSResource::Location::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloada3d183b326882f39(nint ptr, ulong arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteArrayOverload3ed0e9bb10a76a2f(ptr, arg1);

    /// <summary><c>RE::BSResource::Location::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSResourceLocation.OperatorDeleteArrayOverload52f6c14c8effe724(ptr, arg1, arg2);

    /// <summary><c>RE::BSResource::Location::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BSResourceLocation.OperatorDeleteArrayOverload8213d26b17ce9a18(arg0, arg1);

    /// <summary><c>RE::BSResource::Location::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BSResourceLocation.OperatorNewOverload440c00f2fef5af8c(count);

    /// <summary><c>RE::BSResource::Location::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BSResourceLocation.OperatorNewOverload449db83b95124793(count, alignment);

    /// <summary><c>RE::BSResource::Location::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSResourceLocation.OperatorNewOverload3af9f4fb012b7ac7(arg0, arg1, ptr);

    /// <summary><c>RE::BSResource::Location::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BSResourceLocation.OperatorNewOverload1a4356b97930515e(arg0, ptr);

    /// <summary><c>RE::BSResource::Location::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BSResourceLocation.OperatorNewArrayOverload47368a161ec2201c(count);

    /// <summary><c>RE::BSResource::Location::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BSResourceLocation.OperatorNewArrayOverloada33cbfaf9ee1ada3(count, alignment);

    /// <summary><c>RE::BSResource::Location::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSResourceLocation.OperatorNewArrayOverloadfa3e88b950974197(arg0, arg1, ptr);

    /// <summary><c>RE::BSResource::Location::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BSResourceLocation.OperatorNewArrayOverload375cea29bfcc7a2e(arg0, ptr);
}
