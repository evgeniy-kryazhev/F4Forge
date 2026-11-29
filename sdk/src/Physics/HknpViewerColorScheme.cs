namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpViewerColorScheme</c>.</summary>
public sealed class HknpViewerColorScheme : CommonLibObject
{
    internal HknpViewerColorScheme(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpViewerColorScheme? FromHandle(nint address) => address == 0 ? null : new HknpViewerColorScheme(address);

    /// <summary><c>RE::hknpViewerColorScheme::GetBodyColor(const RE::hknpWorld*, RE::hknpBodyId, RE::hknpViewer*)</c></summary>
    public uint GetBodyColor(HknpWorld? world, nint bodyId, HknpViewer? viewer) =>
        Bindings.HknpViewerColorScheme.GetBodyColor(Handle, world?.Handle ?? 0, bodyId, viewer?.Handle ?? 0);

    /// <summary><c>RE::hknpViewerColorScheme::IsBodyVisible(const RE::hknpWorld*, RE::hknpBodyId, RE::hknpViewer*)</c></summary>
    public bool IsBodyVisible(HknpWorld? world, nint bodyId, HknpViewer? viewer) =>
        Bindings.HknpViewerColorScheme.IsBodyVisible(Handle, world?.Handle ?? 0, bodyId, viewer?.Handle ?? 0);
}
