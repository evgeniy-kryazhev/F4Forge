namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::bhkPickData</c>.</summary>
public sealed class BhkPickData : CommonLibObject
{
    internal BhkPickData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BhkPickData? FromHandle(nint address) => address == 0 ? null : new BhkPickData(address);

    /// <summary><c>RE::bhkPickData::GetAllCollectorRayHitAt(unsigned int, RE::hknpCollisionResult&amp;)</c></summary>
    public bool GetAllCollectorRayHitAt(uint i, nint res) =>
        Bindings.BhkPickData.GetAllCollectorRayHitAt(Handle, i, res);

    /// <summary><c>RE::bhkPickData::GetAllCollectorRayHitSize()</c></summary>
    public int GetAllCollectorRayHitSize() =>
        Bindings.BhkPickData.GetAllCollectorRayHitSize(Handle);

    /// <summary><c>RE::bhkPickData::GetBody()</c></summary>
    public nint GetBody() =>
        Bindings.BhkPickData.GetBody(Handle);

    /// <summary><c>RE::bhkPickData::GetHitFraction() const</c></summary>
    public float GetHitFraction() =>
        Bindings.BhkPickData.GetHitFraction(Handle);

    /// <summary><c>RE::bhkPickData::GetNiAVObject()</c></summary>
    public NiAVObject? GetNiAVObject()
    {
        var result = Bindings.BhkPickData.GetNiAVObject(Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::bhkPickData::HasHit() const</c></summary>
    public bool HasHit() =>
        Bindings.BhkPickData.HasHit(Handle);

    /// <summary><c>RE::bhkPickData::Reset()</c></summary>
    public void Reset() =>
        Bindings.BhkPickData.Reset(Handle);

    /// <summary><c>RE::bhkPickData::SetStartEnd(const RE::NiPoint3&amp;, const RE::NiPoint3&amp;)</c></summary>
    public void SetStartEnd(NiPoint3 start, NiPoint3 end)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(end);

        Bindings.BhkPickData.SetStartEnd(Handle, start.Handle, end.Handle);
    }

    /// <summary><c>RE::bhkPickData::SortAllCollectorHits()</c></summary>
    public void SortAllCollectorHits() =>
        Bindings.BhkPickData.SortAllCollectorHits(Handle);

    /// <summary><c>RE::bhkPickData::bhkPickData()</c></summary>
    public static OwnedValue<BhkPickData> Create()
    {
        var result = Bindings.BhkPickData.Create();
        return OwnedValue<BhkPickData>.Create(result, static address => new BhkPickData(address));
    }

    /// <summary><c>RE::bhkPickData::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.BhkPickData.OperatorDeleteOverload507cae8f2f3666be(ptr);

    /// <summary><c>RE::bhkPickData::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadb74134da93a62b0d(nint ptr, ulong arg1) =>
        Bindings.BhkPickData.OperatorDeleteOverloadb74134da93a62b0d(ptr, arg1);

    /// <summary><c>RE::bhkPickData::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverload872bcb6fb095fc17(nint ptr, ulong arg1) =>
        Bindings.BhkPickData.OperatorDeleteOverload872bcb6fb095fc17(ptr, arg1);

    /// <summary><c>RE::bhkPickData::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloade1b2a66e364dabc(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BhkPickData.OperatorDeleteOverloade1b2a66e364dabc(ptr, arg1, arg2);

    /// <summary><c>RE::bhkPickData::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.BhkPickData.OperatorDeleteOverload348080bff4aef56e(arg0, arg1);

    /// <summary><c>RE::bhkPickData::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.BhkPickData.OperatorDeleteArrayOverloadd584eec7320ebd3e(ptr);

    /// <summary><c>RE::bhkPickData::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload164ebeb6d52258d(nint ptr, ulong arg1) =>
        Bindings.BhkPickData.OperatorDeleteArrayOverload164ebeb6d52258d(ptr, arg1);

    /// <summary><c>RE::bhkPickData::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1) =>
        Bindings.BhkPickData.OperatorDeleteArrayOverloadf5a8c17e01409a97(ptr, arg1);

    /// <summary><c>RE::bhkPickData::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.BhkPickData.OperatorDeleteArrayOverload2183cd4807b85d3c(ptr, arg1, arg2);

    /// <summary><c>RE::bhkPickData::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.BhkPickData.OperatorDeleteArrayOverload9f609ea49d131bee(arg0, arg1);

    /// <summary><c>RE::bhkPickData::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.BhkPickData.OperatorNewOverload6b764405b0dc19be(count);

    /// <summary><c>RE::bhkPickData::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.BhkPickData.OperatorNewOverloadc38d6173c29b960d(count, alignment);

    /// <summary><c>RE::bhkPickData::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BhkPickData.OperatorNewOverloadc3ef9bf342706811(arg0, arg1, ptr);

    /// <summary><c>RE::bhkPickData::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.BhkPickData.OperatorNewOverload298cd430adc9086e(arg0, ptr);

    /// <summary><c>RE::bhkPickData::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.BhkPickData.OperatorNewArrayOverload6c54f518a8f93cda(count);

    /// <summary><c>RE::bhkPickData::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.BhkPickData.OperatorNewArrayOverload815df68e0ed58681(count, alignment);

    /// <summary><c>RE::bhkPickData::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.BhkPickData.OperatorNewArrayOverload718f63e972d06295(arg0, arg1, ptr);

    /// <summary><c>RE::bhkPickData::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.BhkPickData.OperatorNewArrayOverloaded89a344132846ea(arg0, ptr);
}
