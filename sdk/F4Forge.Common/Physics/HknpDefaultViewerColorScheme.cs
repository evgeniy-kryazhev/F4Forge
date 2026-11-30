namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpDefaultViewerColorScheme</c>.</summary>
public sealed class HknpDefaultViewerColorScheme : CommonLibObject
{
    internal HknpDefaultViewerColorScheme(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpDefaultViewerColorScheme? FromHandle(nint address) => address == 0 ? null : new HknpDefaultViewerColorScheme(address);

    /// <summary><c>RE::hknpDefaultViewerColorScheme::GetBodyColor(const RE::hknpWorld*, RE::hknpBodyId, RE::hknpViewer*)</c></summary>
    public uint GetBodyColor(HknpWorld? arg0, nint arg1, HknpViewer? arg2) =>
        Bindings.HknpDefaultViewerColorScheme.GetBodyColor(Handle, arg0?.Handle ?? 0, arg1, arg2?.Handle ?? 0);

    /// <summary><c>RE::hknpDefaultViewerColorScheme::IsBodyVisible(const RE::hknpWorld*, RE::hknpBodyId, RE::hknpViewer*)</c></summary>
    public bool IsBodyVisible(HknpWorld? arg0, nint arg1, HknpViewer? arg2) =>
        Bindings.HknpDefaultViewerColorScheme.IsBodyVisible(Handle, arg0?.Handle ?? 0, arg1, arg2?.Handle ?? 0);

    /// <summary><c>RE::hknpDefaultViewerColorScheme::hknpDefaultViewerColorScheme()</c></summary>
    public static OwnedValue<HknpDefaultViewerColorScheme> Create()
    {
        var result = Bindings.HknpDefaultViewerColorScheme.Create();
        return OwnedValue<HknpDefaultViewerColorScheme>.Create(result, static address => new HknpDefaultViewerColorScheme(address));
    }
}
