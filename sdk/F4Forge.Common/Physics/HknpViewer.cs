namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hknpViewer</c>.</summary>
public sealed class HknpViewer : CommonLibObject
{
    internal HknpViewer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HknpViewer? FromHandle(nint address) => address == 0 ? null : new HknpViewer(address);

    /// <summary><c>RE::hknpViewer::OnSetViewerSpecificBody()</c></summary>
    public void OnSetViewerSpecificBody() =>
        Bindings.HknpViewer.OnSetViewerSpecificBody(Handle);
}
