namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSExtraData</c>.</summary>
public sealed class BSExtraData : CommonLibObject
{
    internal BSExtraData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSExtraData? FromHandle(nint address) => address == 0 ? null : new BSExtraData(address);

    /// <summary><c>RE::BSExtraData::BSExtraData()</c></summary>
    public static OwnedValue<BSExtraData> Create()
    {
        var result = Bindings.BSExtraData.CreateOverload295c82bec7544b3d();
        return OwnedValue<BSExtraData>.Create(result, static address => new BSExtraData(address));
    }

    /// <summary><c>RE::BSExtraData::BSExtraData(RE::EXTRA_DATA_TYPE)</c></summary>
    public static OwnedValue<BSExtraData> Create(int type)
    {
        var result = Bindings.BSExtraData.CreateOverload94e42510b09938f4(type);
        return OwnedValue<BSExtraData>.Create(result, static address => new BSExtraData(address));
    }

    /// <summary><c>RE::BSExtraData::CompareForUI(const RE::BSExtraData*) const</c></summary>
    public bool CompareForUI(BSExtraData? compare) =>
        Bindings.BSExtraData.CompareForUI(Handle, compare?.Handle ?? 0);

    /// <summary><c>RE::BSExtraData::CompareImpl(const RE::BSExtraData&amp;) const</c></summary>
    public bool CompareImpl(BSExtraData compare)
    {
        ArgumentNullException.ThrowIfNull(compare);

        return Bindings.BSExtraData.CompareImpl(Handle, compare.Handle);
    }

    /// <summary><c>RE::BSExtraData::GetExtraType() const</c></summary>
    public int GetExtraType() =>
        Bindings.BSExtraData.GetExtraType(Handle);

    /// <summary><c>RE::BSExtraData::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BSExtraData.OperatorDeleteOverloada67643dae8748845(ptr);

    /// <summary><c>RE::BSExtraData::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload92abf8c43383aa(nint ptr, ulong arg1) =>
        Bindings.BSExtraData.OperatorDeleteOverload99c71db6a3052d2a(ptr, arg1);

    /// <summary><c>RE::BSExtraData::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1) =>
        Bindings.BSExtraData.OperatorDeleteOverloade8778a03bcaf7908(ptr, arg1);

    /// <summary><c>RE::BSExtraData::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSExtraData.OperatorDeleteOverload7bd05809e2b529b7(ptr, arg1, arg2);

    /// <summary><c>RE::BSExtraData::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BSExtraData.OperatorDeleteOverloadfab5abc43a26a5d1(arg0, arg1);

    /// <summary><c>RE::BSExtraData::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BSExtraData.OperatorDeleteArrayOverload44bc88807388f415(ptr);

    /// <summary><c>RE::BSExtraData::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadf61c6f5713a7641a(nint ptr, ulong arg1) =>
        Bindings.BSExtraData.OperatorDeleteArrayOverloaddae3fd778524b93a(ptr, arg1);

    /// <summary><c>RE::BSExtraData::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloada23a62ed5e99cdf8(nint ptr, ulong arg1) =>
        Bindings.BSExtraData.OperatorDeleteArrayOverload138f8ecc1b4bdd18(ptr, arg1);

    /// <summary><c>RE::BSExtraData::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BSExtraData.OperatorDeleteArrayOverload47135c273211e3c7(ptr, arg1, arg2);

    /// <summary><c>RE::BSExtraData::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArrayOverloadbbc67c545b0759(nint arg0, nint arg1) =>
        Bindings.BSExtraData.OperatorDeleteArrayOverload6c2bd55c249446e1(arg0, arg1);

    /// <summary><c>RE::BSExtraData::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BSExtraData.OperatorNewOverloade183c8c4f60be54b(count);

    /// <summary><c>RE::BSExtraData::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BSExtraData.OperatorNewOverload4ed33cd47fded7e8(count, alignment);

    /// <summary><c>RE::BSExtraData::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSExtraData.OperatorNewOverloada3c4087388803fd2(arg0, arg1, ptr);

    /// <summary><c>RE::BSExtraData::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BSExtraData.OperatorNewOverloadbc0c50b21295678f(arg0, ptr);

    /// <summary><c>RE::BSExtraData::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BSExtraData.OperatorNewArrayOverloadc1b918cfce65bfa3(count);

    /// <summary><c>RE::BSExtraData::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BSExtraData.OperatorNewArrayOverloadc35e983f1a695cf0(count, alignment);

    /// <summary><c>RE::BSExtraData::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BSExtraData.OperatorNewArrayOverload12e0ebcfb59148aa(arg0, arg1, ptr);

    /// <summary><c>RE::BSExtraData::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BSExtraData.OperatorNewArrayOverload8a22d5c92356a797(arg0, ptr);
}
