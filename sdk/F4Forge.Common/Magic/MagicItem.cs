namespace F4Forge.Magic;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::MagicItem</c>.</summary>
public sealed class MagicItem : CommonLibObject
{
    internal MagicItem(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static MagicItem? FromHandle(nint address) => address == 0 ? null : new MagicItem(address);

    /// <summary>Views the same native address as its primary TESBoundObject base subobject.</summary>
    public TESBoundObject AsTESBoundObject() => ShareLifetime(new TESBoundObject(Handle));

    /// <summary>Views the same native address as its primary TESObject base subobject.</summary>
    public TESObject AsTESObject() => ShareLifetime(new TESObject(Handle));

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::MagicItem::AdjustCost(float &amp;, RE::Actor*) const</c></summary>
    public unsafe void AdjustCost(ref float arg0, Actor? arg1)
    {
        fixed (float* arg0Pointer = &arg0)
        {
            Bindings.MagicItem.AdjustCost(Handle, (nint)arg0Pointer, arg1?.Handle ?? 0);
        }
    }

    /// <summary><c>RE::MagicItem::CopyMagicItemData(RE::MagicItem*)</c></summary>
    public void CopyMagicItemData(MagicItem? copy) =>
        Bindings.MagicItem.CopyMagicItemData(Handle, copy?.Handle ?? 0);

    /// <summary><c>RE::MagicItem::GetAssociatedSkill() const</c></summary>
    public ActorValueInfo? GetAssociatedSkill()
    {
        var result = Bindings.MagicItem.GetAssociatedSkill(Handle);
        return ShareLifetime(ActorValueInfo.FromHandle(result));
    }

    /// <summary><c>RE::MagicItem::GetCastingType() const</c></summary>
    public int GetCastingType() =>
        Bindings.MagicItem.GetCastingType(Handle);

    /// <summary><c>RE::MagicItem::GetChargeTime() const</c></summary>
    public float GetChargeTime() =>
        Bindings.MagicItem.GetChargeTime(Handle);

    /// <summary><c>RE::MagicItem::GetChunkID()</c></summary>
    public int GetChunkID() =>
        Bindings.MagicItem.GetChunkID(Handle);

    /// <summary><c>RE::MagicItem::GetData()</c></summary>
    public nint GetData() =>
        Bindings.MagicItem.GetDataOverload85721417d57c48d3(Handle);

    /// <summary><c>RE::MagicItem::GetData() const</c></summary>
    public nint GetDataOverload3a09919726fa2c8() =>
        Bindings.MagicItem.GetDataOverload3a09919726fa2c8(Handle);

    /// <summary><c>RE::MagicItem::GetDataSize() const</c></summary>
    public ulong GetDataSize() =>
        Bindings.MagicItem.GetDataSize(Handle);

    /// <summary><c>RE::MagicItem::GetDelivery() const</c></summary>
    public int GetDelivery() =>
        Bindings.MagicItem.GetDelivery(Handle);

    /// <summary><c>RE::MagicItem::GetFixedCastDuration() const</c></summary>
    public float GetFixedCastDuration() =>
        Bindings.MagicItem.GetFixedCastDuration(Handle);

    /// <summary><c>RE::MagicItem::GetMaxEffectCount() const</c></summary>
    public uint GetMaxEffectCount() =>
        Bindings.MagicItem.GetMaxEffectCount(Handle);

    /// <summary><c>RE::MagicItem::GetNoAbsorb() const</c></summary>
    public bool GetNoAbsorb() =>
        Bindings.MagicItem.GetNoAbsorb(Handle);

    /// <summary><c>RE::MagicItem::GetNoDualCastModifications() const</c></summary>
    public bool GetNoDualCastModifications() =>
        Bindings.MagicItem.GetNoDualCastModifications(Handle);

    /// <summary><c>RE::MagicItem::GetRange() const</c></summary>
    public float GetRange() =>
        Bindings.MagicItem.GetRange(Handle);

    /// <summary><c>RE::MagicItem::GetSkillUsageData(RE::MagicItem::SkillUsageData &amp;) const</c></summary>
    public bool GetSkillUsageData(nint data) =>
        Bindings.MagicItem.GetSkillUsageData(Handle, data);

    /// <summary><c>RE::MagicItem::GetSpellType() const</c></summary>
    public int GetSpellType() =>
        Bindings.MagicItem.GetSpellType(Handle);

    /// <summary><c>RE::MagicItem::IgnoreLOS() const</c></summary>
    public bool IgnoreLOS() =>
        Bindings.MagicItem.IgnoreLOS(Handle);

    /// <summary><c>RE::MagicItem::IgnoreResistance() const</c></summary>
    public bool IgnoreResistance() =>
        Bindings.MagicItem.IgnoreResistance(Handle);

    /// <summary><c>RE::MagicItem::InitFromChunk(RE::TESFile*)</c></summary>
    public void InitFromChunk(TESFile? file) =>
        Bindings.MagicItem.InitFromChunk(Handle, file?.Handle ?? 0);

    /// <summary><c>RE::MagicItem::IsFood() const</c></summary>
    public bool IsFood() =>
        Bindings.MagicItem.IsFood(Handle);

    /// <summary><c>RE::MagicItem::IsMedicine() const</c></summary>
    public bool IsMedicine() =>
        Bindings.MagicItem.IsMedicine(Handle);

    /// <summary><c>RE::MagicItem::IsPoison() const</c></summary>
    public bool IsPoison() =>
        Bindings.MagicItem.IsPoison(Handle);

    /// <summary><c>RE::MagicItem::IsTwoHanded() const</c></summary>
    public bool IsTwoHanded() =>
        Bindings.MagicItem.IsTwoHanded(Handle);

    /// <summary><c>RE::MagicItem::IsValidDelivery(RE::MagicSystem::Delivery)</c></summary>
    public bool IsValidDelivery(int arg0) =>
        Bindings.MagicItem.IsValidDelivery(Handle, arg0);

    /// <summary><c>RE::MagicItem::LoadChunkDataPostProcess(RE::TESFile*)</c></summary>
    public void LoadChunkDataPostProcess(TESFile? file) =>
        Bindings.MagicItem.LoadChunkDataPostProcess(Handle, file?.Handle ?? 0);

    /// <summary><c>RE::MagicItem::LoadMagicItemChunk(RE::TESFile*, RE::CHUNK_ID)</c></summary>
    public void LoadMagicItemChunk(TESFile? file, int chunkID) =>
        Bindings.MagicItem.LoadMagicItemChunk(Handle, file?.Handle ?? 0, chunkID);

    /// <summary><c>RE::MagicItem::SetCastingType(RE::MagicSystem::CastingType)</c></summary>
    public void SetCastingType(int castingType) =>
        Bindings.MagicItem.SetCastingType(Handle, castingType);

    /// <summary><c>RE::MagicItem::SetDelivery(RE::MagicSystem::Delivery)</c></summary>
    public void SetDelivery(int delivery) =>
        Bindings.MagicItem.SetDelivery(Handle, delivery);
}
