namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Rendering;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TBO_InstanceData</c>.</summary>
public sealed class TBOInstanceData : CommonLibObject
{
    internal TBOInstanceData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TBOInstanceData? FromHandle(nint address) => address == 0 ? null : new TBOInstanceData(address);

    /// <summary><c>RE::TBO_InstanceData::CreateBlockBashData()</c></summary>
    public void CreateBlockBashData() =>
        Bindings.TBOInstanceData.CreateBlockBashData(Handle);

    /// <summary><c>RE::TBO_InstanceData::CreateEnchantmentArray()</c></summary>
    public void CreateEnchantmentArray() =>
        Bindings.TBOInstanceData.CreateEnchantmentArray(Handle);

    /// <summary><c>RE::TBO_InstanceData::CreateKeywordData()</c></summary>
    public void CreateKeywordData() =>
        Bindings.TBOInstanceData.CreateKeywordData(Handle);

    /// <summary><c>RE::TBO_InstanceData::CreateMaterialSwapArray()</c></summary>
    public void CreateMaterialSwapArray() =>
        Bindings.TBOInstanceData.CreateMaterialSwapArray(Handle);

    /// <summary><c>RE::TBO_InstanceData::DeleteBlockBashData()</c></summary>
    public void DeleteBlockBashData() =>
        Bindings.TBOInstanceData.DeleteBlockBashData(Handle);

    /// <summary><c>RE::TBO_InstanceData::DeleteEnchantmentArray()</c></summary>
    public void DeleteEnchantmentArray() =>
        Bindings.TBOInstanceData.DeleteEnchantmentArray(Handle);

    /// <summary><c>RE::TBO_InstanceData::DeleteKeywordData()</c></summary>
    public void DeleteKeywordData() =>
        Bindings.TBOInstanceData.DeleteKeywordData(Handle);

    /// <summary><c>RE::TBO_InstanceData::DeleteMaterialSwapArray()</c></summary>
    public void DeleteMaterialSwapArray() =>
        Bindings.TBOInstanceData.DeleteMaterialSwapArray(Handle);

    /// <summary><c>RE::TBO_InstanceData::GetBlockBashData() const</c></summary>
    public nint GetBlockBashData() =>
        Bindings.TBOInstanceData.GetBlockBashData(Handle);

    /// <summary><c>RE::TBO_InstanceData::GetColorRemappingIndex() const</c></summary>
    public float GetColorRemappingIndex() =>
        Bindings.TBOInstanceData.GetColorRemappingIndex(Handle);

    /// <summary><c>RE::TBO_InstanceData::GetEnchantmentArray() const</c></summary>
    public nint GetEnchantmentArray() =>
        Bindings.TBOInstanceData.GetEnchantmentArray(Handle);

    /// <summary><c>RE::TBO_InstanceData::GetHealth() const</c></summary>
    public uint GetHealth() =>
        Bindings.TBOInstanceData.GetHealth(Handle);

    /// <summary><c>RE::TBO_InstanceData::GetKeywordData() const</c></summary>
    public BGSKeywordForm? GetKeywordData()
    {
        var result = Bindings.TBOInstanceData.GetKeywordData(Handle);
        return ShareLifetime(BGSKeywordForm.FromHandle(result));
    }

    /// <summary><c>RE::TBO_InstanceData::GetMaterialSwapArray() const</c></summary>
    public nint GetMaterialSwapArray() =>
        Bindings.TBOInstanceData.GetMaterialSwapArray(Handle);

    /// <summary><c>RE::TBO_InstanceData::GetValue() const</c></summary>
    public int GetValue() =>
        Bindings.TBOInstanceData.GetValue(Handle);

    /// <summary><c>RE::TBO_InstanceData::GetWeight() const</c></summary>
    public float GetWeight() =>
        Bindings.TBOInstanceData.GetWeight(Handle);

    /// <summary><c>RE::TBO_InstanceData::PostApplyMods(const RE::TESBoundObject*)</c></summary>
    public void PostApplyMods(TESBoundObject? arg0) =>
        Bindings.TBOInstanceData.PostApplyMods(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::TBO_InstanceData::PostAttach3D(RE::NiAVObject*, RE::TESObjectREFR*) const</c></summary>
    public void PostAttach3D(NiAVObject? obj3D, TESObjectREFR? @ref) =>
        Bindings.TBOInstanceData.PostAttach3D(Handle, obj3D?.Handle ?? 0, @ref?.Handle ?? 0);
}
