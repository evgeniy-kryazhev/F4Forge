namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScaleformRenderer</c>.</summary>
public sealed class BSScaleformRenderer : CommonLibObject
{
    internal BSScaleformRenderer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScaleformRenderer? FromHandle(nint address) => address == 0 ? null : new BSScaleformRenderer(address);

    /// <summary><c>RE::BSScaleformRenderer::Initialize()</c></summary>
    public void Initialize() =>
        Bindings.BSScaleformRenderer.Initialize(Handle);

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveSFRendererInitializedEvent() =>
        Events.SFRendererInitializedEvent.ObserveBSScaleformRenderer(Handle);
}
