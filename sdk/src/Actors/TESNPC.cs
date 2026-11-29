namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Magic;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::TESNPC</c>.</summary>
public sealed class TESNPC : CommonLibObject, IGameForm<TESNPC>
{
    internal TESNPC(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESNPC? FromHandle(nint address) => address == 0 ? null : new TESNPC(address);

    /// <summary>Views the same native address as its primary TESActorBase base subobject.</summary>
    public TESActorBase AsTESActorBase() => ShareLifetime(new TESActorBase(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x2D;

    /// <summary><c>RE::TESNPC::AddPerk(RE::BGSPerk*, signed char)</c></summary>
    public bool AddPerk(BGSPerk? perk, sbyte rank) =>
        Bindings.TESNPC.AddPerk(Handle, perk?.Handle ?? 0, rank);

    /// <summary><c>RE::TESNPC::AddPerks(const std::vector&lt;RE::BGSPerk *, std::allocator&lt;RE::BGSPerk *&gt;&gt; &amp;, signed char)</c></summary>
    public bool AddPerks(nint perks, sbyte rank) =>
        Bindings.TESNPC.AddPerks(Handle, perks, rank);

    /// <summary><c>RE::TESNPC::ContainsKeyword(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;) const</c></summary>
    public bool ContainsKeyword(nint editorID) =>
        Bindings.TESNPC.ContainsKeyword(Handle, editorID);

    /// <summary><c>RE::TESNPC::CopyPerkRankArray(const std::vector&lt;RE::PerkRankData, std::allocator&lt;RE::PerkRankData&gt;&gt; &amp;)</c></summary>
    public void CopyPerkRankArray(nint copiedData) =>
        Bindings.TESNPC.CopyPerkRankArray(Handle, copiedData);

    /// <summary><c>RE::TESNPC::GetAlternateHeadPartListMap()</c></summary>
    public static nint GetAlternateHeadPartListMap() =>
        Bindings.TESNPC.GetAlternateHeadPartListMap();

    /// <summary><c>RE::TESNPC::GetFacialBoneMorphIntensity()</c></summary>
    public float GetFacialBoneMorphIntensity() =>
        Bindings.TESNPC.GetFacialBoneMorphIntensity(Handle);

    /// <summary><c>RE::TESNPC::GetHeadParts(bool) const</c></summary>
    public NativeValue GetHeadParts(bool alternate) =>
        Bindings.TESNPC.GetHeadParts(Handle, alternate);

    /// <summary><c>RE::TESNPC::GetPerkIndex(RE::BGSPerk*) const</c></summary>
    public NativeValue GetPerkIndex(BGSPerk? perk) =>
        Bindings.TESNPC.GetPerkIndex(Handle, perk?.Handle ?? 0);

    /// <summary><c>RE::TESNPC::GetRootFaceNPC()</c></summary>
    public TESNPC? GetRootFaceNPC()
    {
        var result = Bindings.TESNPC.GetRootFaceNPCOverload52a79273ebd26f10(Handle);
        return ShareLifetime(TESNPC.FromHandle(result));
    }

    /// <summary><c>RE::TESNPC::GetRootFaceNPC() const</c></summary>
    public TESNPC? GetRootFaceNPCReadOnly()
    {
        var result = Bindings.TESNPC.GetRootFaceNPCOverload50970bd44c85d1c3(Handle);
        return ShareLifetime(TESNPC.FromHandle(result));
    }

    /// <summary><c>RE::TESNPC::GetSex()</c></summary>
    public uint GetSex() =>
        Bindings.TESNPC.GetSex(Handle);

    /// <summary><c>RE::TESNPC::GetShortName()</c></summary>
    public nint GetShortName() =>
        Bindings.TESNPC.GetShortName(Handle);

    /// <summary><c>RE::TESNPC::GetSpellList()</c></summary>
    public TESSpellListSpellData? GetSpellList()
    {
        var result = Bindings.TESNPC.GetSpellList(Handle);
        return ShareLifetime(TESSpellListSpellData.FromHandle(result));
    }

    /// <summary><c>RE::TESNPC::HasApplicableKeywordString(std::basic_string_view&lt;char, std::char_traits&lt;char&gt;&gt;) const</c></summary>
    public bool HasApplicableKeywordString(nint editorID) =>
        Bindings.TESNPC.HasApplicableKeywordString(Handle, editorID);

    /// <summary><c>RE::TESNPC::IsInFaction(const RE::TESFaction*)</c></summary>
    public bool IsInFaction(TESFaction? faction) =>
        Bindings.TESNPC.IsInFaction(Handle, faction?.Handle ?? 0);

    /// <summary><c>RE::TESNPC::RemovePerks(const std::vector&lt;RE::BGSPerk *, std::allocator&lt;RE::BGSPerk *&gt;&gt; &amp;)</c></summary>
    public bool RemovePerks(nint perks) =>
        Bindings.TESNPC.RemovePerks(Handle, perks);

    /// <summary><c>RE::TESNPC::SetHairColor(RE::BGSColorForm*)</c></summary>
    public void SetHairColor(BGSColorForm? col) =>
        Bindings.TESNPC.SetHairColor(Handle, col?.Handle ?? 0);

    /// <summary><c>RE::TESNPC::UsingAlternateHeadPartList() const</c></summary>
    public bool UsingAlternateHeadPartList() =>
        Bindings.TESNPC.UsingAlternateHeadPartList(Handle);
}
