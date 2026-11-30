namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Inventory;
using F4Forge.Memory;
using F4Forge.World;

/// <summary>Typed view of <c>RE::ExtraDataList</c>.</summary>
public sealed class ExtraDataList : CommonLibObject
{
    internal ExtraDataList(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ExtraDataList? FromHandle(nint address) => address == 0 ? null : new ExtraDataList(address);

    /// <summary>Views the same native address as its primary BSIntrusiveRefCounted base subobject.</summary>
    public BSIntrusiveRefCounted AsBSIntrusiveRefCounted() => ShareLifetime(new BSIntrusiveRefCounted(Handle));

    /// <summary><c>RE::ExtraDataList::AddExtra(RE::BSExtraData*)</c></summary>
    public void AddExtra(BSExtraData? extra) =>
        Bindings.ExtraDataList.AddExtra(Handle, extra?.Handle ?? 0);

    /// <summary><c>RE::ExtraDataList::ClearFavorite()</c></summary>
    public bool ClearFavorite() =>
        Bindings.ExtraDataList.ClearFavorite(Handle);

    /// <summary><c>RE::ExtraDataList::CompareList(const RE::ExtraDataList*, bool (*)(const RE::BSExtraData *))</c></summary>
    public bool CompareList(ExtraDataList? compare, bool enableQualifier) =>
        Bindings.ExtraDataList.CompareList(Handle, compare?.Handle ?? 0, enableQualifier);

    /// <summary><c>RE::ExtraDataList::CopyList(const RE::ExtraDataList*)</c></summary>
    public void CopyList(ExtraDataList? copy) =>
        Bindings.ExtraDataList.CopyList(Handle, copy?.Handle ?? 0);

    /// <summary><c>RE::ExtraDataList::CreateInstanceData(RE::TESBoundObject*, bool)</c></summary>
    public TBOInstanceData? CreateInstanceData(TESBoundObject? @object, bool generateName)
    {
        var result = Bindings.ExtraDataList.CreateInstanceData(Handle, @object?.Handle ?? 0, generateName);
        return ShareLifetime(TBOInstanceData.FromHandle(result));
    }

    /// <summary><c>RE::ExtraDataList::ExtraDataList()</c></summary>
    public static OwnedValue<ExtraDataList> Create()
    {
        var result = Bindings.ExtraDataList.CreateOverloadb58be5fa84d12e8b();
        return OwnedValue<ExtraDataList>.Create(result, static address => new ExtraDataList(address));
    }

    /// <summary><c>RE::ExtraDataList::GetByType(RE::EXTRA_DATA_TYPE) const</c></summary>
    public BSExtraData? GetByType(int type)
    {
        var result = Bindings.ExtraDataList.GetByType(Handle, type);
        return ShareLifetime(BSExtraData.FromHandle(result));
    }

    /// <summary><c>RE::ExtraDataList::GetHealthPerc()</c></summary>
    public float GetHealthPerc() =>
        Bindings.ExtraDataList.GetHealthPerc(Handle);

    /// <summary><c>RE::ExtraDataList::GetLegendaryMod()</c></summary>
    public BGSModAttachmentMod? GetLegendaryMod()
    {
        var result = Bindings.ExtraDataList.GetLegendaryMod(Handle);
        return ShareLifetime(BGSModAttachmentMod.FromHandle(result));
    }

    /// <summary><c>RE::ExtraDataList::GetPrimitive()</c></summary>
    public BGSPrimitive? GetPrimitive()
    {
        var result = Bindings.ExtraDataList.GetPrimitive(Handle);
        return ShareLifetime(BGSPrimitive.FromHandle(result));
    }

    /// <summary><c>RE::ExtraDataList::HasType(RE::EXTRA_DATA_TYPE) const</c></summary>
    public bool HasType(int type) =>
        Bindings.ExtraDataList.HasType(Handle, type);

    /// <summary><c>RE::ExtraDataList::IsDamaged()</c></summary>
    public bool IsDamaged() =>
        Bindings.ExtraDataList.IsDamaged(Handle);

    /// <summary><c>RE::ExtraDataList::IsFavorite()</c></summary>
    public bool IsFavorite() =>
        Bindings.ExtraDataList.IsFavorite(Handle);

    /// <summary><c>RE::ExtraDataList::RemoveExtra(RE::EXTRA_DATA_TYPE)</c></summary>
    public NativeValue RemoveExtra(int type) =>
        Bindings.ExtraDataList.RemoveExtra(Handle, type);

    /// <summary><c>RE::ExtraDataList::SetBendableSplineInfo(float *, float *, RE::NiPoint3*, bool *)</c></summary>
    public bool SetBendableSplineInfo(nint thickness, nint slack, NiPoint3? halfExtents, nint detachedEnd) =>
        Bindings.ExtraDataList.SetBendableSplineInfo(Handle, thickness, slack, halfExtents?.Handle ?? 0, detachedEnd);

    /// <summary><c>RE::ExtraDataList::SetCount(short)</c></summary>
    public void SetCount(short count) =>
        Bindings.ExtraDataList.SetCount(Handle, count);

    /// <summary><c>RE::ExtraDataList::SetDisplayNameFromInstanceData(RE::BGSObjectInstanceExtra*, RE::TESBoundObject*, const RE::BSTSmartPointer&lt;RE::TBO_InstanceData, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void SetDisplayNameFromInstanceData(BGSObjectInstanceExtra? instExtra, TESBoundObject? @object, nint data) =>
        Bindings.ExtraDataList.SetDisplayNameFromInstanceData(Handle, instExtra?.Handle ?? 0, @object?.Handle ?? 0, data);

    /// <summary><c>RE::ExtraDataList::SetFavorite(char)</c></summary>
    public void SetFavorite(sbyte quickKeyIndex) =>
        Bindings.ExtraDataList.SetFavorite(Handle, quickKeyIndex);

    /// <summary><c>RE::ExtraDataList::SetHealthPerc(float)</c></summary>
    public void SetHealthPerc(float healthPerc) =>
        Bindings.ExtraDataList.SetHealthPerc(Handle, healthPerc);

    /// <summary><c>RE::ExtraDataList::SetOverrideName(const char *)</c></summary>
    public void SetOverrideName(nint name) =>
        Bindings.ExtraDataList.SetOverrideName(Handle, name);

    /// <summary><c>RE::ExtraDataList::SetStartingWorldOrCell(RE::TESForm*)</c></summary>
    public void SetStartingWorldOrCell(TESForm? form) =>
        Bindings.ExtraDataList.SetStartingWorldOrCell(Handle, form?.Handle ?? 0);

    /// <summary><c>RE::ExtraDataList::operator delete(void *)</c></summary>
    public static void OperatorDeleteOverloadf488bf586e9340a(nint ptr) =>
        Bindings.ExtraDataList.OperatorDeleteOverload29c5618e64e014e4(ptr);

    /// <summary><c>RE::ExtraDataList::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload2a15a8a8ee6f75f1(nint ptr, ulong arg1) =>
        Bindings.ExtraDataList.OperatorDeleteOverload2e89e7a67d58467b(ptr, arg1);

    /// <summary><c>RE::ExtraDataList::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloadf5c0b360fa2a230b(nint ptr, ulong arg1) =>
        Bindings.ExtraDataList.OperatorDeleteOverload29f4f22bd1528e15(ptr, arg1);

    /// <summary><c>RE::ExtraDataList::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExtraDataList.OperatorDeleteOverload37ab9c68e1d6e33a(ptr, arg1, arg2);

    /// <summary><c>RE::ExtraDataList::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.ExtraDataList.OperatorDeleteOverload508a4dd744488646(arg0, arg1);

    /// <summary><c>RE::ExtraDataList::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.ExtraDataList.OperatorDeleteArrayOverload22cfc34523c99ecc(ptr);

    /// <summary><c>RE::ExtraDataList::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverloadc938a5745eeb1cf9(nint ptr, ulong arg1) =>
        Bindings.ExtraDataList.OperatorDeleteArrayOverload801947933a09a1d3(ptr, arg1);

    /// <summary><c>RE::ExtraDataList::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverloadbddd9a8be863a483(nint ptr, ulong arg1) =>
        Bindings.ExtraDataList.OperatorDeleteArrayOverloadd6898e85369b0dd(ptr, arg1);

    /// <summary><c>RE::ExtraDataList::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.ExtraDataList.OperatorDeleteArrayOverloadf134a9ebdbee092(ptr, arg1, arg2);

    /// <summary><c>RE::ExtraDataList::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.ExtraDataList.OperatorDeleteArrayOverload5783170b8430301e(arg0, arg1);

    /// <summary><c>RE::ExtraDataList::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.ExtraDataList.OperatorNewOverload8ee1c1fed39a1402(count);

    /// <summary><c>RE::ExtraDataList::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.ExtraDataList.OperatorNewOverloadc295c5d423f39ad9(count, alignment);

    /// <summary><c>RE::ExtraDataList::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExtraDataList.OperatorNewOverloadaac17deda91b08dd(arg0, arg1, ptr);

    /// <summary><c>RE::ExtraDataList::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.ExtraDataList.OperatorNewOverload7d4b1f66868fc79c(arg0, ptr);

    /// <summary><c>RE::ExtraDataList::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.ExtraDataList.OperatorNewArrayOverload475b72ac79f5b2e6(count);

    /// <summary><c>RE::ExtraDataList::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.ExtraDataList.OperatorNewArrayOverload21e8bffabc100725(count, alignment);

    /// <summary><c>RE::ExtraDataList::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.ExtraDataList.OperatorNewArrayOverload26978e7a7aee4cb1(arg0, arg1, ptr);

    /// <summary><c>RE::ExtraDataList::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.ExtraDataList.OperatorNewArrayOverload7407fffa59447f88(arg0, ptr);
}
