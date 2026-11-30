namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::PerkRankData</c>.</summary>
public sealed class PerkRankData : CommonLibObject
{
    internal PerkRankData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PerkRankData? FromHandle(nint address) => address == 0 ? null : new PerkRankData(address);

    /// <summary><c>RE::PerkRankData::PerkRankData(RE::BGSPerk*, signed char)</c></summary>
    public static OwnedValue<PerkRankData> Create(BGSPerk? perk, sbyte rank)
    {
        var result = Bindings.PerkRankData.CreateOverload370b38279492ca58(perk?.Handle ?? 0, rank);
        return OwnedValue<PerkRankData>.Create(result, static address => new PerkRankData(address));
    }

    /// <summary><c>RE::PerkRankData::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.PerkRankData.OperatorDeleteOverloade5f1ddcfcf4cbd44(ptr);

    /// <summary><c>RE::PerkRankData::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverloadaefcd7ddf1f268d1(nint ptr, ulong arg1) =>
        Bindings.PerkRankData.OperatorDeleteOverload60140360b68ded5b(ptr, arg1);

    /// <summary><c>RE::PerkRankData::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloada61912e43085476b(nint ptr, ulong arg1) =>
        Bindings.PerkRankData.OperatorDeleteOverload59534c8cebd54a75(ptr, arg1);

    /// <summary><c>RE::PerkRankData::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.PerkRankData.OperatorDeleteOverload71008e2d85798f1a(ptr, arg1, arg2);

    /// <summary><c>RE::PerkRankData::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.PerkRankData.OperatorDeleteOverload6dec368cbbf9ed26(arg0, arg1);

    /// <summary><c>RE::PerkRankData::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.PerkRankData.OperatorDeleteArrayOverload871425a69d23d82c(ptr);

    /// <summary><c>RE::PerkRankData::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload1644c3b00531aad9(nint ptr, ulong arg1) =>
        Bindings.PerkRankData.OperatorDeleteArrayOverloadec2df63e85618133(ptr, arg1);

    /// <summary><c>RE::PerkRankData::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload1e660123ddb72e63(nint ptr, ulong arg1) =>
        Bindings.PerkRankData.OperatorDeleteArrayOverload853bef0f70c12cbd(ptr, arg1);

    /// <summary><c>RE::PerkRankData::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.PerkRankData.OperatorDeleteArrayOverloadf1a05e0d72ed6bf2(ptr, arg1, arg2);

    /// <summary><c>RE::PerkRankData::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.PerkRankData.OperatorDeleteArrayOverloada47e5e6ca060dbfe(arg0, arg1);

    /// <summary><c>RE::PerkRankData::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.PerkRankData.OperatorNewOverloadb4fdb978f3f94be2(count);

    /// <summary><c>RE::PerkRankData::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNew(ulong count, ulong alignment) =>
        Bindings.PerkRankData.OperatorNewOverload3ff4f4d90e8f6fb9(count, alignment);

    /// <summary><c>RE::PerkRankData::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.PerkRankData.OperatorNewOverload432892791a05a3d(arg0, arg1, ptr);

    /// <summary><c>RE::PerkRankData::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.PerkRankData.OperatorNewOverloadb2a312143def54fc(arg0, ptr);

    /// <summary><c>RE::PerkRankData::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.PerkRankData.OperatorNewArrayOverloadb53f97edf8936546(count);

    /// <summary><c>RE::PerkRankData::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.PerkRankData.OperatorNewArrayOverload747d0adc7a3eb785(count, alignment);

    /// <summary><c>RE::PerkRankData::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.PerkRankData.OperatorNewArrayOverload9b7972cf6ac6f91(arg0, arg1, ptr);

    /// <summary><c>RE::PerkRankData::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.PerkRankData.OperatorNewArrayOverload34363392299d5868(arg0, ptr);
}
