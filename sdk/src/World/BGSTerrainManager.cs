namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::BGSTerrainManager</c>.</summary>
public sealed class BGSTerrainManager : CommonLibObject
{
    internal BGSTerrainManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSTerrainManager? FromHandle(nint address) => address == 0 ? null : new BGSTerrainManager(address);

    /// <summary><c>RE::BGSTerrainManager::RecomputeQuickCullData(const RE::NiCamera*)</c></summary>
    public void RecomputeQuickCullData(NiCamera? camera) =>
        Bindings.BGSTerrainManager.RecomputeQuickCullData(Handle, camera?.Handle ?? 0);
}
